using ShopNet.Domain.Abstractions;
using ShopNet.Domain.Products.Events;
using ShopNet.Domain.ValueObjects;

namespace ShopNet.Domain.Products;

public sealed class Product : AggregateRoot
{
    public string Name { get; private set; } = default!;
    public Money Price { get; private set; } = default!;
    public int StockQuantity { get; private set; }

    private Product() { } // EF
    public Product(string name, Money price, int stockQuantity)
    {
        Rename(name);
        ChangePrice(price);
        IncreaseStock(stockQuantity);
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
        Name = name.Trim();
    }

    public void ChangePrice(Money newPrice)
    {
        var oldPrice = Price;
        Price = newPrice ?? throw new ArgumentNullException(nameof(newPrice));
        Raise(new ProductPriceChanged(Id, oldPrice, newPrice));
    }

    public void IncreaseStock(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        StockQuantity += amount;
    }

    public void DecreaseStock(int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (StockQuantity - amount < 0) throw new InvalidOperationException("Insufficient stock.");
        StockQuantity -= amount;
        Raise(new StockDecreased(Id, amount));
    }
}
