using System.Linq;
using System.Text.Json.Serialization;

namespace BadFunctionsProject.Models;

/// <summary>
/// クライアントから受信した注文全体を保持し、境界層からドメイン層へ受け渡す DTO。
/// </summary>
/// <param name="OrderId">冪等性と追跡のキーとなる注文 ID。</param>
/// <param name="CustomerId">請求や SLA 判定に利用する顧客 ID。</param>
/// <param name="DeclaredTotal">クライアント申告の合計金額で、後続検証に用いる。</param>
/// <param name="Items">注文明細集合。null を許容してバリデーション層で検知。</param>
/// <param name="Notes">オペレーション向け備考。</param>
public sealed record OrderRequest(
    [property: JsonPropertyName("orderId")] string? OrderId,
    [property: JsonPropertyName("customerId")] string? CustomerId,
    [property: JsonPropertyName("declaredTotal")] decimal DeclaredTotal,
    [property: JsonPropertyName("items")] IReadOnlyCollection<OrderItem>? Items,
    [property: JsonPropertyName("notes")] string? Notes)
{
    /// <summary>
    /// サーバー側で再計算した合計値。申告値との差分で不整合を検知する。
    /// </summary>
    public decimal CalculatedTotal => (Items ?? Array.Empty<OrderItem>()).Sum(item => item.LineTotal);
}
