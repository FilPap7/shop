using FluentValidation;

namespace Shop.Application.Products.Create;

public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
	public CreateProductValidator()
	{
		RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
		RuleFor(x => x.Price).GreaterThan(0);
	}
}
