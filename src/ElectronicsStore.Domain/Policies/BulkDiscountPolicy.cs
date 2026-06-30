namespace ElectronicsStore.Domain.Policies;

public sealed class BulkDiscountPolicy : IBulkDiscountPolicy
{
    public decimal GetDiscountPercent(int quantity)
    {
        if (quantity < 1)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");

        return quantity switch
        {
            >= 20 => 15m,
            >= 10 => 10m,
            >= 5 => 5m,
            _ => 0m
        };
    }

    public decimal CalculateLineTotal(decimal unitPrice, int quantity)
    {
        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");

        var discountPercent = GetDiscountPercent(quantity);
        var gross = unitPrice * quantity;
        return Math.Round(gross * (1 - discountPercent / 100m), 2, MidpointRounding.AwayFromZero);
    }
}
