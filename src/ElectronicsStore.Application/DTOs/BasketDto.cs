namespace ElectronicsStore.Application.DTOs;

public record BasketItemDto(
    int ProductId,
    string ProductName,
    string Sku,
    int Quantity,
    decimal UnitPrice,
    decimal DiscountPercent,
    decimal LineTotal);

public record BasketDto(
    int CustomerId,
    IReadOnlyList<BasketItemDto> Items,
    decimal BasketTotal);
