using BadFunctionsProject.Models;

namespace BadFunctionsProject.Services;

/// <summary>
/// 注文データをキューや永続層へ橋渡しするバックエンド処理の契約を表すインターフェイス。
/// </summary>
public interface IOrderProcessor
{
    /// <summary>
    /// コマンド キューや他システムへ注文を送る非同期処理を実行し、呼び出し側へ要約結果を返す。
    /// </summary>
    /// <param name="request">検証済みの注文 DTO。</param>
    /// <param name="cancellationToken">呼び出し全体をキャンセルするためのトークン。</param>
    Task<OrderProcessingResult> ProcessAsync(OrderRequest request, CancellationToken cancellationToken = default);
}
