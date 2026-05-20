namespace Products.Application.Features.Products.Queries.GetProductsByColour;

using global::Products.Application.DTOs;
using global::Products.Application.Repositories;
using global::Products.Domain.Entities;
using MediatR;

public sealed record GetProductsByColourQuery(string Colour) : IRequest<List<ProductResponseDto>>;

public sealed class GetProductsByColourQueryHandler : IRequestHandler<GetProductsByColourQuery, List<ProductResponseDto>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsByColourQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductResponseDto>> Handle(GetProductsByColourQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetByColourAsync(request.Colour, cancellationToken);
        return products.Select(p => new ProductResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Colour = p.Colour,
            StockQuantity = p.StockQuantity,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        }).ToList();
    }
}