using ShopNet.Domain.Events;

namespace ShopNet.Domain.Products.Events;

public sealed class StockDecreased(Guid productId, int amount) : DomainEvent
{
    public Guid ProductId { get; } = productId;
    public int Amount { get; } = amount;
}
