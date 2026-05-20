namespace Products.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Colour { get; private set; } = string.Empty;
    public int StockQuantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Product() { }

    public static Product Create(string name, string description, decimal price, string colour, int stockQuantity)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            Price = price,
            Colour = colour,
            StockQuantity = stockQuantity,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, string description, decimal price, string colour, int stockQuantity)
    {
        Name = name;
        Description = description;
        Price = price;
        Colour = colour;
        StockQuantity = stockQuantity;
        UpdatedAt = DateTime.UtcNow;
    }
}
