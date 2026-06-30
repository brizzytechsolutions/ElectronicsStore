namespace ElectronicsStore.Domain.Entities;

public class BasketItem
{
    public int Id { get; set; }
    public int BasketId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal LineTotal { get; set; }

    public Basket Basket { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
