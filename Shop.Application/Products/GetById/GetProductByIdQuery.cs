using MediatR;
using Shop.Application.Products.Dtos;

namespace Shop.Application.Products.GetById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
