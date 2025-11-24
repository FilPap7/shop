using MediatR;
using Microsoft.Extensions.Logging;
using Shop.Application.Common.Models;
using Shop.Domain.Products.Events;

namespace Shop.Application.Products.Events;

public sealed class ProductCreatedLogHandler : INotificationHandler<DomainEventNotification<ProductCreated>>
{
	private readonly ILogger<ProductCreatedLogHandler> _log;
	public ProductCreatedLogHandler(ILogger<ProductCreatedLogHandler> log) => _log = log;

	public Task Handle(DomainEventNotification<ProductCreated> notification, CancellationToken ct)
	{
		_log.LogInformation("Domain event: Product {Id} created at {At}.",
			notification.DomainEvent.ProductId, notification.DomainEvent.OccurredOnUtc);
		return Task.CompletedTask;
	}
}
