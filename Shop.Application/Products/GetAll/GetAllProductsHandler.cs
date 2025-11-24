using MediatR;
using Shop.Application.Products.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Application.Products.GetAll
{
	public sealed class GetAllProductsHandler : IRequestHandler<GetAllProdcutsQuery, List<ProductDto>?>
	{
		private readonly IProductsReadRepository _repo;
		public GetAllProductsHandler(IProductsReadRepository repo) => _repo = repo;

		public Task<List<ProductDto>?> Handle(GetAllProdcutsQuery request, CancellationToken ct)
			=> _repo.GetAll(ct);
	}
}
