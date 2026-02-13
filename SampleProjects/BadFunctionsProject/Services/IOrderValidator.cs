using BadFunctionsProject.Models;

namespace BadFunctionsProject.Services;

/// <summary>
/// 受信した注文データの整合性や必須項目を境界層でチェックするための契約。
/// </summary>
public interface IOrderValidator
{
    /// <summary>
    /// null も含む未検証の入力を受け取り、ビジネスルールに従って詳細なエラーを返却する。
    /// </summary>
    /// <param name="request">受信直後の注文 DTO。null のまま渡しても良い。</param>
    OrderValidationResult Validate(OrderRequest? request);
}
