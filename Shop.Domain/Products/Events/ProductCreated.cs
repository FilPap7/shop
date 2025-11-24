using Shop.Domain.Abstractions;

namespace Shop.Domain.Products.Events;

public sealed record ProductCreated(Guid ProductId) : IDomainEvent
{
	public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
