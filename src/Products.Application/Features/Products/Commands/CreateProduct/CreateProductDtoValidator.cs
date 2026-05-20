namespace Products.Application.Features.Products.Commands.CreateProduct;

using FluentValidation;

using global::Products.Application.DTOs;



public sealed class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(1000);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Colour)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0);
    }
}