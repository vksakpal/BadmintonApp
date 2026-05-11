using BadmintonApp.Domain.Common;
using MediatR;

namespace BadmintonApp.Application.Common;

public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent)
    : INotification
    where TDomainEvent : IDomainEvent;
