namespace ElectronicsStore.Application.DTOs;

public record ProductDto(int Id, string Name, string? Description, string Sku, decimal UnitPrice);
