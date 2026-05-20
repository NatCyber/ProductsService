namespace Products.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Products.Application.DTOs;
using Products.Application.Features.Products.Commands.CreateProduct;
using Products.Application.Features.Products.Queries.GetAllProducts;
using Products.Application.Features.Products.Queries.GetProductsByColour;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Guid>> CreateProduct([FromBody] CreateProductDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateProductCommand(dto), ct);
        
        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return CreatedAtAction(nameof(GetAllProducts), new { id = result.Value }, result.Value);
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<ProductResponseDto>>> GetAllProducts(CancellationToken ct)
    {
        var products = await _mediator.Send(new GetAllProductsQuery(), ct);
        return Ok(products);
    }

    [HttpGet("colour/{colour}")]
    [Authorize]
    public async Task<ActionResult<List<ProductResponseDto>>> GetProductsByColour(string colour, CancellationToken ct)
    {
        var products = await _mediator.Send(new GetProductsByColourQuery(colour), ct);
        return Ok(products);
    }
}