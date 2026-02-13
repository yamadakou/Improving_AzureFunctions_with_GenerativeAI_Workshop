using System.Net;
using BadFunctionsProject.Models;
using Microsoft.Extensions.Logging;

namespace BadFunctionsProject.Services;

/// <summary>
/// 現時点ではログ出力と受領応答のみを担い、後でキュー連携等へ置き換えやすいよう抽象化した処理クラス。
/// </summary>
public sealed class OrderProcessor : IOrderProcessor
{
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<OrderProcessor> _logger;

    /// <summary>
    /// 時刻取得とロギングを外部から注入し、副作用をテスト可能に保つコンストラクタ。
    /// </summary>
    public OrderProcessor(TimeProvider timeProvider, ILogger<OrderProcessor> logger)
    {
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <summary>
    /// 注文内容を記録した上で、非同期実行基盤へ渡す代わりに受領レスポンスを合成する。
    /// </summary>
    /// <param name="request">検証済みの注文 DTO。</param>
    /// <param name="cancellationToken">呼び出し経路で共有されるキャンセル トークン。</param>
    public Task<OrderProcessingResult> ProcessAsync(OrderRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // 実システムではここでキュー投入やDB書き込みなどを行う
        _logger.LogInformation(
            "Order {OrderId} accepted for customer {CustomerId} with {ItemCount} items.",
            request.OrderId,
            request.CustomerId,
            request.Items?.Count ?? 0);

        var processedAt = _timeProvider.GetUtcNow();
        var message = $"Order has been queued for fulfillment at {processedAt:O}.";
        var result = new OrderProcessingResult(HttpStatusCode.Accepted, "Accepted", message, processedAt);
        return Task.FromResult(result);
    }
}
