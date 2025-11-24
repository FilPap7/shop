using Shop.Application.Products;
using Shop.Domain.Products;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class ProductsWriteRepository : IProductsWriteRepository
{
	private readonly AppDbContext _db;
	public ProductsWriteRepository(AppDbContext db) => _db = db;

	public void Add(Product product) => _db.Products.Add(product);
	public Task SaveAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
