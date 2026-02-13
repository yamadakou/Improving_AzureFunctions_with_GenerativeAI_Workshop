using System.Linq;
using BadFunctionsProject.Models;

namespace BadFunctionsProject.Services;

/// <summary>
/// 入力 DTO に対する業務ルールを一元化し、Function から分離することでテスト容易性を高めたバリデータ実装。
/// </summary>
public sealed class OrderValidator : IOrderValidator
{
    /// <summary>
    /// null チェックから明細単位の整合性までを段階的に検証し、複数エラーをまとめて返却する。
    /// </summary>
    public OrderValidationResult Validate(OrderRequest? request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("Order payload is required.");
            return OrderValidationResult.Failure(errors);
        }

        if (string.IsNullOrWhiteSpace(request.OrderId))
        {
            errors.Add("orderId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerId))
        {
            errors.Add("customerId is required.");
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            errors.Add("At least one order item is required.");
        }
        else
        {
            foreach (var (item, index) in request.Items.Select((item, index) => (item, index)))
            {
                if (string.IsNullOrWhiteSpace(item.Sku))
                {
                    errors.Add($"items[{index}].sku is required.");
                }

                if (item.Quantity <= 0)
                {
                    errors.Add($"items[{index}].quantity must be greater than zero.");
                }

                if (item.UnitPrice <= 0)
                {
                    errors.Add($"items[{index}].unitPrice must be greater than zero.");
                }
            }
        }

        if (request.DeclaredTotal <= 0)
        {
            errors.Add("declaredTotal must be greater than zero.");
        }

        var calculatedTotal = request.CalculatedTotal;
        if (calculatedTotal > 0 && Math.Abs(calculatedTotal - request.DeclaredTotal) > 0.01m)
        {
            errors.Add($"declaredTotal ({request.DeclaredTotal}) does not match calculated total ({calculatedTotal}).");
        }

        return errors.Count == 0 ? OrderValidationResult.Success() : OrderValidationResult.Failure(errors);
    }
}
