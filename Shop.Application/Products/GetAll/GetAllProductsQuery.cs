using MediatR;
using Shop.Application.Products.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Application.Products.GetAll
{
	public sealed record GetAllProdcutsQuery() : IRequest<List<ProductDto>?>;
}
