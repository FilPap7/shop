using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.Application.Common.Models;
using Shop.Domain.Abstractions;
using Shop.Domain.Products;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Shop.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
	private readonly IPublisher _publisher;

	public AppDbContext(DbContextOptions<AppDbContext> options, IPublisher publisher)
		: base(options) => _publisher = publisher;

	public DbSet<Product> Products => Set<Product>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
		base.OnModelCreating(modelBuilder);
	}

	public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
	{
		var result = await base.SaveChangesAsync(ct);

		// Dispatch domain events after commit
		var entitiesWithEvents = ChangeTracker
			.Entries<Entity>()
			.Select(e => e.Entity)
			.Where(e => e.DomainEvents.Any())
			.ToList();

		foreach (var entity in entitiesWithEvents)
		{
			foreach (var domainEvent in entity.DomainEvents.ToList())
			{
				var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
				var notification = (INotification)Activator.CreateInstance(notificationType, domainEvent)!;
				await _publisher.Publish(notification, ct);
			}
			entity.ClearDomainEvents();
		}

		return result;
	}
}
