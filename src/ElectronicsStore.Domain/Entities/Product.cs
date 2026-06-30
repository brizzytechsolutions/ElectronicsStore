namespace ElectronicsStore.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Sku { get; set; }
    public decimal UnitPrice { get; set; }

    public ICollection<BasketItem> BasketItems { get; set; } = [];
    public ICollection<OrderLine> OrderLines { get; set; } = [];
}
