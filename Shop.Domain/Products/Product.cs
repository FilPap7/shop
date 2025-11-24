using Shop.Domain.Abstractions;

namespace Shop.Domain.Products;

public sealed class Product : Entity, IAggregateRoot
{
	private Product() { }
	private Product(Guid id, string name, decimal price)
	{
		if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty", nameof(name));
		if (price <= 0) throw new ArgumentOutOfRangeException(nameof(price));

		Id = id;
		Name = name;
		Price = price;
		CreatedAtUtc = DateTime.UtcNow;

		Raise(new Events.ProductCreated(Id));
	}

	public Guid Id { get; private set; }
	public string Name { get; private set; } = null!;
	public decimal Price { get; private set; }
	public DateTime CreatedAtUtc { get; private set; }

	public static Product Create(string name, decimal price)
		=> new(Guid.NewGuid(), name, price);
}
