using System.Net;
using System.Text.Json;
using BadFunctionsProject.Models;
using BadFunctionsProject.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace BadFunctionsProject;

/// <summary>
/// 注文受付の境界面として HTTP 要求を受け取り、検証・処理サービスへ橋渡しする Function クラス。
/// </summary>
public sealed class OrderFunction
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly IOrderProcessor _orderProcessor;
    private readonly IOrderValidator _orderValidator;
    private readonly ILogger<OrderFunction> _logger;

    /// <summary>
    /// 注文検証と処理サービスを DI から受け取り、Function が薄いオーケストレーション層となるようにするためのコンストラクタ。
    /// </summary>
    /// <param name="orderProcessor">永続化や後段システム連携を担当する処理サービス。</param>
    /// <param name="orderValidator">入力の妥当性を集中的にチェックするバリデータ。</param>
    /// <param name="logger">実行トレースを残すためのロガー。</param>
    public OrderFunction(
        IOrderProcessor orderProcessor,
        IOrderValidator orderValidator,
        ILogger<OrderFunction> logger)
    {
        _orderProcessor = orderProcessor;
        _orderValidator = orderValidator;
        _logger = logger;
    }

    /// <summary>
    /// HTTP POST を入口として注文 JSON を受信し、検証と処理を行った結果を構造化レスポンスで返却するトリガー メソッド。
    /// </summary>
    /// <param name="req">Azure Functions が生成する HTTP 要求ラッパー。</param>
    /// <param name="context">呼び出しごとの相関 ID やキャンセル トークンを保持するコンテキスト。</param>
    [Function("ProcessOrder")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req,
        FunctionContext context)
    {
        var cancellationToken = context.CancellationToken;
        OrderRequest? request;

        try
        {
            request = await req.ReadFromJsonAsync<OrderRequest>(cancellationToken);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Invalid JSON payload was received.");
            return await CreateProblemResponseAsync(
                req,
                HttpStatusCode.BadRequest,
                "Invalid JSON payload.",
                cancellationToken: cancellationToken);
        }

        var validationResult = _orderValidator.Validate(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning(
                "Validation failed for incoming order. Errors: {Errors}",
                string.Join("; ", validationResult.Errors));

            return await CreateProblemResponseAsync(
                req,
                HttpStatusCode.BadRequest,
                "Validation failed.",
                validationResult.Errors,
                cancellationToken);
        }

        var correlationId = context.InvocationId;
        _logger.LogInformation(
            "Processing order {OrderId} for customer {CustomerId} (CorrelationId: {CorrelationId}).",
            request!.OrderId,
            request.CustomerId,
            correlationId);

        try
        {
            var result = await _orderProcessor.ProcessAsync(request, cancellationToken);
            var response = req.CreateResponse(result.StatusCode);
            await WriteJsonAsync(
                response,
                new OrderResponse(request.OrderId!, result.Status, result.Message, correlationId, result.ProcessedAt),
                cancellationToken);

            return response;
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Request canceled while processing order {OrderId}", request!.OrderId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected failure while processing order {OrderId}", request!.OrderId);
            return await CreateProblemResponseAsync(
                req,
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.",
                cancellationToken: cancellationToken);
        }
    }

    /// <summary>
    /// RFC7807 風のペイロードを返すことで、クライアントが機械的にエラーを判別できるようにする補助メソッド。
    /// </summary>
    private static async Task<HttpResponseData> CreateProblemResponseAsync(
        HttpRequestData req,
        HttpStatusCode statusCode,
        string message,
        IEnumerable<string>? details = null,
        CancellationToken cancellationToken = default)
    {
        var response = req.CreateResponse(statusCode);
        await WriteJsonAsync(
            response,
            new ProblemDetails(message, details ?? Array.Empty<string>()),
            cancellationToken);
        return response;
    }

    /// <summary>
    /// Azure Functions の WriteStringAsync 制約に合わせつつ、共通のシリアライザ設定で JSON を返す。
    /// </summary>
    private static async Task WriteJsonAsync<T>(HttpResponseData response, T value, CancellationToken cancellationToken)
    {
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");
        var payload = JsonSerializer.Serialize(value, SerializerOptions);
        await response.WriteStringAsync(payload, cancellationToken);
    }

    /// <summary>
    /// エラー応答でメッセージと詳細を運ぶためだけの軽量 DTO。
    /// </summary>
    private sealed record ProblemDetails(string Message, IEnumerable<string> Details);
}
