namespace ShopNet.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
