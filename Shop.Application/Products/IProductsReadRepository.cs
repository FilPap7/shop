using Shop.Application.Products.Dtos;

namespace Shop.Application.Products;

public interface IProductsReadRepository
{
	Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct);

	Task<List<ProductDto>?> GetAll(CancellationToken ct);
}
