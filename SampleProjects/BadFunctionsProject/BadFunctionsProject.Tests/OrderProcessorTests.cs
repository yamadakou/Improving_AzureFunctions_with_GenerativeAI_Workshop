using BadFunctionsProject.Models;
using BadFunctionsProject.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BadFunctionsProject.Tests;

public class OrderProcessorTests
{
    private static readonly OrderRequest SampleOrder = new(
        "ORD-99",
        "CUST-77",
        10m,
        new List<OrderItem> { new("SKU", 1, 10m) },
        null);

    // 正常系: 固定時刻で処理したときに Accepted 応答とメッセージ・タイムスタンプが正しく返ることを保証。
    [Fact]
    public async Task ProcessAsync_ReturnsAcceptedResult()
    {
        var expectedTime = new DateTimeOffset(2024, 12, 1, 10, 0, 0, TimeSpan.Zero);
        var processor = new OrderProcessor(new FixedTimeProvider(expectedTime), NullLogger<OrderProcessor>.Instance);

        var result = await processor.ProcessAsync(SampleOrder, CancellationToken.None);

        Assert.Equal(System.Net.HttpStatusCode.Accepted, result.StatusCode);
        Assert.Equal("Accepted", result.Status);
        Assert.Contains("queued for fulfillment", result.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(expectedTime, result.ProcessedAt);
    }

    // 異常系: キャンセルされたトークンでは OperationCanceledException を即座に伝播することを確認。
    [Fact]
    public async Task ProcessAsync_CanceledToken_ThrowsOperationCanceled()
    {
        var processor = new OrderProcessor(new FixedTimeProvider(DateTimeOffset.UtcNow), NullLogger<OrderProcessor>.Instance);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => processor.ProcessAsync(SampleOrder, cts.Token));
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}
