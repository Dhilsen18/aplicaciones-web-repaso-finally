using eb4370u202319440.API.Operations.Domain.Model.ValueObjects;

namespace eb4370u202319440.API.Operations.Domain.Model.Entities;

/// <summary>
/// Customer entity for the operations bounded context.
/// </summary>
public class Customer
{
    /// <summary>
    /// Protected parameterless constructor for EF Core.
    /// </summary>
    protected Customer()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
    }

    /// <summary>
    /// Creates a customer with the required attributes.
    /// </summary>
    /// <param name="firstName">The customer first name.</param>
    /// <param name="lastName">The customer last name.</param>
    /// <param name="deliveryZone">The customer delivery zone.</param>
    public Customer(string firstName, string lastName, DeliveryZone deliveryZone)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null or empty.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null or empty.", nameof(lastName));

        FirstName = firstName;
        LastName = lastName;
        DeliveryZone = deliveryZone;
    }

    /// <summary>
    /// Gets the server-generated customer identifier.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Gets the customer first name.
    /// </summary>
    public string FirstName { get; private set; }

    /// <summary>
    /// Gets the customer last name.
    /// </summary>
    public string LastName { get; private set; }

    /// <summary>
    /// Gets the customer delivery zone.
    /// </summary>
    public DeliveryZone DeliveryZone { get; private set; }
}
