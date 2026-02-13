using System.Text.Json.Serialization;

namespace BadFunctionsProject.Models;

/// <summary>
/// Function からクライアントへ返却する標準レスポンスで、相関管理や表示に必要な情報を集約。
/// </summary>
/// <param name="OrderId">呼び出し元が自分の注文を識別するためのキー。</param>
/// <param name="Status">業務的な処理状態を表す短いステータス文字列。</param>
/// <param name="Message">ユーザー向けの補足説明メッセージ。</param>
/// <param name="CorrelationId">サーバー側トレースと結び付ける GUID。</param>
/// <param name="ProcessedAt">処理受付のタイムスタンプ。</param>
public sealed record OrderResponse(
    [property: JsonPropertyName("orderId")] string OrderId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("correlationId")] string CorrelationId,
    [property: JsonPropertyName("processedAt")] DateTimeOffset ProcessedAt);
