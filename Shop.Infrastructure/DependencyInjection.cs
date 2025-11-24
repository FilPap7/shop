using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Products;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Persistence.Repositories;

namespace Shop.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
	{
		var connectionString = config.GetConnectionString("DefaultConnection");

		services.AddDbContext<AppDbContext>(options =>
			options.UseSqlServer(connectionString));

		services.AddScoped<IProductsReadRepository, ProductsReadRepository>();
		services.AddScoped<IProductsWriteRepository, ProductsWriteRepository>();

		return services;
	}
}
