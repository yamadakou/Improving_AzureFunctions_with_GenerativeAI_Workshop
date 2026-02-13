using BadFunctionsProject.Models;
using BadFunctionsProject.Services;
using Xunit;

namespace BadFunctionsProject.Tests;

public class OrderValidatorTests
{
    private readonly OrderValidator _validator = new();

    // 正常系: バリデーションが成功する注文ではエラー無しで true を返すことを確認する。
    [Fact]
    public void Validate_WithValidOrder_ReturnsSuccess()
    {
        var request = CreateOrder();

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    // 異常系: orderId 欠如時には isValid=false と適切なメッセージになることを検証。
    [Fact]
    public void Validate_MissingOrderId_ReturnsError()
    {
        var request = CreateOrder(orderId: null);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains("orderId is required.", result.Errors);
    }

    // 異常系: 申告合計と計算合計がズレた場合に差分エラーを返すことを担保。
    [Fact]
    public void Validate_MismatchedTotals_ReturnsError()
    {
        var request = CreateOrder(declaredTotal: 1.23m);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains("declaredTotal (1.23) does not match calculated total (40).", result.Errors);
    }

    // 境界値: items が null または空集合の場合に「最低1件必要」エラーを返すことを確認。
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ItemsMissingOrEmpty_ReturnsError(bool useNull)
    {
        var items = useNull ? null : new List<OrderItem>();
        var request = new OrderRequest("ORD-1", "CUST-1", 10m, items, null);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains("At least one order item is required.", result.Errors);
    }

    // 組み合わせ: 数量<=0 と単価<=0 の明細を混在させ、各 index ごとのエラーメッセージが出ることを確認。
    [Fact]
    public void Validate_ItemFieldBoundaries_ReturnsSpecificErrors()
    {
        var items = new List<OrderItem>
        {
            new("SKU-1", 0, 10m),
            new("SKU-2", 2, 0m),
            new("", -1, -5m)
        };

        var request = new OrderRequest("ORD-1", "CUST-1", 10m, items, null);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains("items[0].quantity must be greater than zero.", result.Errors);
        Assert.Contains("items[1].unitPrice must be greater than zero.", result.Errors);
        Assert.Contains("items[2].sku is required.", result.Errors);
        Assert.Contains("items[2].quantity must be greater than zero.", result.Errors);
        Assert.Contains("items[2].unitPrice must be greater than zero.", result.Errors);
    }

    // 境界値: declaredTotal が 0 以下のケースを網羅し、金額必須エラーになることを確認。
    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Validate_DeclaredTotalMustBePositive(decimal declaredTotal)
    {
        var request = CreateOrder(declaredTotal: declaredTotal);

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains("declaredTotal must be greater than zero.", result.Errors);
    }

    private static OrderRequest CreateOrder(
        string? orderId = "ORD-1",
        string? customerId = "CUST-1",
        decimal declaredTotal = 40m)
    {
        var items = new List<OrderItem>
        {
            new("SKU-1", 2, 10m),
            new("SKU-2", 1, 20m)
        };

        return new OrderRequest(orderId, customerId, declaredTotal, items, "rush");
    }
}
