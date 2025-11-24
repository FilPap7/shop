namespace Shop.Domain.Abstractions;

public interface IDomainEvent
{
	DateTime OccurredOnUtc { get; }
}
