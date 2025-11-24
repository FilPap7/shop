using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Products.Create;
using Shop.Application.Products.Dtos;
using Shop.Application.Products.GetAll;
using Shop.Application.Products.GetById;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
	private readonly ISender _sender;

	public ProductsController(ISender sender)
	{
		_sender = sender;
	}

	[HttpPost]
	[Route("Create")]
	public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken ct)
	{
		var id = await _sender.Send(command, ct);

		return CreatedAtAction(
			nameof(GetById),
			new { id },
			new { id });
	}

	[HttpGet("{id:guid}")]
	public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken ct)
	{
		var product = await _sender.Send(new GetProductByIdQuery(id), ct);

		if (product is null)
			return NotFound();

		return Ok(product);
	}


	[HttpGet("")]
	public async Task<ActionResult<ProductDto>> GetAll(CancellationToken ct)
	{
		var product = await _sender.Send(new GetAllProdcutsQuery(), ct);

		if (product is null)
			return NotFound();

		return Ok(product);
	}
}
