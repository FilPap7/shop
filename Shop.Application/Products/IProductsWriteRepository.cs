using Shop.Domain.Products;

namespace Shop.Application.Products;

public interface IProductsWriteRepository
{
	void Add(Product product);
	Task SaveAsync(CancellationToken ct = default);
}
