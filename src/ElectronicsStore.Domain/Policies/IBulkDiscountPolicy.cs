namespace ElectronicsStore.Domain.Policies;

public interface IBulkDiscountPolicy
{
    decimal GetDiscountPercent(int quantity);
    decimal CalculateLineTotal(decimal unitPrice, int quantity);
}
