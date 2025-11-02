using ShopNet.Domain.Abstractions;

namespace ShopNet.Domain.Customers;

public sealed class Customer : AggregateRoot
{
    public string FullName { get; private set; } = default!;
    public string Email { get; private set; } = default!;

    private Customer() { }

    public Customer(string fullName, string email)
    {
        ChangeName(fullName);
        ChangeEmail(email);
    }

    public void ChangeName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentNullException(nameof(fullName));
        FullName = fullName.Trim();
    }

    public void ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentNullException(nameof(email));
        if (!email.Contains("@")) throw new ArgumentException("Invalid email.");
        Email = email.Trim();
    }
}
