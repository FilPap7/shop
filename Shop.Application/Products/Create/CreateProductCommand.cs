using MediatR;

namespace Shop.Application.Products.Create;

public sealed record CreateProductCommand(string Name, decimal Price) : IRequest<Guid>;
