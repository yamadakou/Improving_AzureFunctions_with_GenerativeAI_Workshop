namespace BadFunctionsProject.Services;

/// <summary>
/// バリデーションの成否と詳細メッセージをまとめ、呼び出し元が UI/ログへ容易に展開できるようにした結果型。
/// </summary>
public sealed record OrderValidationResult(bool IsValid, IReadOnlyCollection<string> Errors)
{
    /// <summary>
    /// 成功を表す共有インスタンスを返し、割り当てを最小限にするユーティリティ。
    /// </summary>
    public static OrderValidationResult Success() => new(true, Array.Empty<string>());

    /// <summary>
    /// 失敗時にエラー集合を固定化して戻すためのファクトリ メソッド。
    /// </summary>
    public static OrderValidationResult Failure(IEnumerable<string> errors) => new(false, errors.ToArray());
}
