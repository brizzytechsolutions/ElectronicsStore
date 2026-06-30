namespace ElectronicsStore.Domain.Entities;

public class Basket
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
    public ICollection<BasketItem> Items { get; set; } = [];
}
