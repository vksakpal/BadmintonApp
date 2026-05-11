using BadmintonApp.Application.Common;
using BadmintonApp.Application.Common.Interfaces;
using BadmintonApp.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BadmintonApp.Infrastructure.Persistence;

public sealed class UnitOfWork(AppDbContext context, IPublisher publisher) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = context.ChangeTracker
            .Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var result = await context.SaveChangesAsync(cancellationToken);

        foreach (var aggregate in aggregates)
        {
            foreach (var domainEvent in aggregate.DomainEvents)
            {
                var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
                var notification = (INotification)Activator.CreateInstance(notificationType, domainEvent)!;
                await publisher.Publish(notification, cancellationToken);
            }
            aggregate.ClearDomainEvents();
        }

        return result;
    }
}
