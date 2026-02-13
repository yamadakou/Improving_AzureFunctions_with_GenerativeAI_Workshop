using System.Text.Json.Serialization;

namespace BadFunctionsProject.Models;

/// <summary>
/// 単一の注文明細を表し、料金計算の最小単位として扱うレコード。
/// </summary>
/// <param name="Sku">在庫・倉庫システムと連携できるよう SKU を明示。</param>
/// <param name="Quantity">物理数量を保持し、バリデーションで 0 超を保証。</param>
/// <param name="UnitPrice">単価を保持し、外部計算ロジックとの齟齬を避ける。</param>
public sealed record OrderItem(
    [property: JsonPropertyName("sku")] string Sku,
    [property: JsonPropertyName("quantity")] int Quantity,
    [property: JsonPropertyName("unitPrice")] decimal UnitPrice)
{
    /// <summary>
    /// クライアント申告値との差分検知に使う行単位の計算結果。
    /// </summary>
    public decimal LineTotal => Quantity * UnitPrice;
}
