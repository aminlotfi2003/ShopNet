using ShopNet.Domain.Events;
using ShopNet.Domain.ValueObjects;

namespace ShopNet.Domain.Products.Events;

public sealed class ProductPriceChanged(Guid productId, Money oldPrice, Money newPrice) : DomainEvent
{
    public Guid ProductId { get; } = productId;
    public Money OldPrice { get; } = oldPrice;
    public Money NewPrice { get; } = newPrice;
}
