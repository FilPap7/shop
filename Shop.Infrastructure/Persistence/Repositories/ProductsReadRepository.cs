using Microsoft.EntityFrameworkCore;
using Shop.Application.Products;
using Shop.Application.Products.Dtos;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class ProductsReadRepository : IProductsReadRepository
{
	private readonly AppDbContext _db;
	public ProductsReadRepository(AppDbContext db) => _db = db;

	public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct)
	{
		return await _db.Products
			.AsNoTracking()
			.Where(p => p.Id == id)
			.Select(p => new ProductDto(p.Id, p.Name, p.Price, p.CreatedAtUtc))
			.SingleOrDefaultAsync(ct);
	}

	public async Task<List<ProductDto>?> GetAll(CancellationToken ct)
	{
		return await _db.Products
		.AsNoTracking()
		.Select(p => new ProductDto(p.Id, p.Name, p.Price, p.CreatedAtUtc))
		.ToListAsync(ct);
	}


}
