using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Products.Application.DTOs;
using Products.IntegrationTests.Infrastructure;
using Xunit;

namespace Products.IntegrationTests;

public sealed class ProductsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_Check_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_Product_WithoutAuth_ReturnsUnauthorized()
    {
        var createDto = new CreateProductDto
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 19.99m,
            Colour = "Red",
            StockQuantity = 10
        };

        var response = await _client.PostAsJsonAsync("/api/products", createDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Get_All_Products_WithoutAuth_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Get_Products_By_Colour_WithoutAuth_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/products/colour/Red");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_With_Valid_Credentials_ReturnsToken()
    {
        var loginRequest = new { Email = "admin@products.com", Password = "Admin123!" };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadFromJsonAsync<LoginResponse>();
        content!.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_With_Invalid_Credentials_ReturnsUnauthorized()
    {
        var loginRequest = new { Email = "invalid@email.com", Password = "wrongpassword" };

        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Full_Flow_Create_Get_Filter_Products()
    {
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Create a product
        var createDto = new CreateProductDto
        {
            Name = "Blue Widget",
            Description = "A blue widget",
            Price = 29.99m,
            Colour = "Blue",
            StockQuantity = 5
        };
        var createResponse = await _client.PostAsJsonAsync("/api/products", createDto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Get all products
        var allResponse = await _client.GetAsync("/api/products");
        allResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var allProducts = await allResponse.Content.ReadFromJsonAsync<List<ProductResponseDto>>();
        allProducts.Should().NotBeNull();
        allProducts!.Count.Should().BeGreaterThanOrEqualTo(1);

        // Filter by colour
        var filterResponse = await _client.GetAsync("/api/products/colour/Blue");
        filterResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var filteredProducts = await filterResponse.Content.ReadFromJsonAsync<List<ProductResponseDto>>();
        filteredProducts.Should().NotBeNull();
        filteredProducts!.Should().OnlyContain(p => p.Colour.Equals("Blue", StringComparison.OrdinalIgnoreCase));
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var loginRequest = new { Email = "admin@products.com", Password = "Admin123!" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return loginResponse!.Token;
    }
}

public sealed class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
