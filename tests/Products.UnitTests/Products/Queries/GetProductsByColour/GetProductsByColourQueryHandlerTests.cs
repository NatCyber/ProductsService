namespace Products.UnitTests.Products.Queries.GetProductsByColour;

using FluentAssertions;
using Moq;
using global::Products.Application.Features.Products.Queries.GetProductsByColour;
using global::Products.Application.Repositories;
using global::Products.Domain.Entities;
using Xunit;

public sealed class GetProductsByColourQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsProductsOfSpecificColour()
    {
        var products = new List<Product>
        {
            Product.Create("Red Product 1", "Desc 1", 10m, "Red", 5),
            Product.Create("Red Product 2", "Desc 2", 20m, "Red", 10)
        };

        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetByColourAsync("Red", It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var handler = new GetProductsByColourQueryHandler(productRepository.Object);

        var result = await handler.Handle(new GetProductsByColourQuery("Red"), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().OnlyContain(p => p.Colour.Equals("Red", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Handle_NoMatchingColour_ReturnsEmptyList()
    {
        var productRepository = new Mock<IProductRepository>();
        productRepository.Setup(r => r.GetByColourAsync("Yellow", It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var handler = new GetProductsByColourQueryHandler(productRepository.Object);

        var result = await handler.Handle(new GetProductsByColourQuery("Yellow"), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
