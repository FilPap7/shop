using MediatR;
using Shop.Domain.Products;

namespace Shop.Application.Products.Create;

public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
{
	private readonly IProductsWriteRepository _repo;
	public CreateProductHandler(IProductsWriteRepository repo) => _repo = repo;

	public async Task<Guid> Handle(CreateProductCommand request, CancellationToken ct)
	{
		var product = Product.Create(request.Name, request.Price);
		_repo.Add(product);
		await _repo.SaveAsync(ct);
		return product.Id;
	}
}
