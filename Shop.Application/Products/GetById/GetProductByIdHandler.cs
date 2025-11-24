using MediatR;
using Shop.Application.Products.Dtos;

namespace Shop.Application.Products.GetById;

public sealed class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
	private readonly IProductsReadRepository _repo;
	public GetProductByIdHandler(IProductsReadRepository repo) => _repo = repo;

	public Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken ct)
		=> _repo.GetByIdAsync(request.Id, ct);
}
