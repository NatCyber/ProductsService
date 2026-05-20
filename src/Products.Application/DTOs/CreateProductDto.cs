namespace Products.Application.DTOs;

public sealed record CreateProductDto
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Colour { get; init; } = string.Empty;
    public int StockQuantity { get; init; }
}