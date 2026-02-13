using System.Net;

namespace BadFunctionsProject.Services;

/// <summary>
/// バックエンド処理の結果を Function へ返す際に使う伝達オブジェクトで、HTTP 応答と業務状態を緩く結合させる。
/// </summary>
/// <param name="StatusCode">Function が採用すべき HTTP ステータス。</param>
/// <param name="Status">呼び出し元へ伝える業務ステータス。</param>
/// <param name="Message">ユーザーやオペレーター向け補足。</param>
/// <param name="ProcessedAt">受領タイムスタンプ。</param>
public sealed record OrderProcessingResult(HttpStatusCode StatusCode, string Status, string Message, DateTimeOffset ProcessedAt);
