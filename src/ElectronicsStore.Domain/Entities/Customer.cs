namespace ElectronicsStore.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public DateTime CreatedAt { get; set; }

    public Basket? Basket { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
}
