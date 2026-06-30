using ElectronicsStore.Application.DTOs;
using FluentValidation;

namespace ElectronicsStore.Application.Validators;

public sealed class AddBasketItemRequestValidator : AbstractValidator<AddBasketItemRequest>
{
    public AddBasketItemRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("ProductId must be a positive integer.");

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Quantity must be zero or greater. Use zero to remove an item.");
    }
}
