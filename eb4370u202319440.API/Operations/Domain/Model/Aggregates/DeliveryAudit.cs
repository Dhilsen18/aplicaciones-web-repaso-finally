using eb4370u202319440.API.Operations.Domain.Model.ValueObjects;
using eb4370u202319440.API.Shared.Domain.Model;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace eb4370u202319440.API.Operations.Domain.Model.Aggregates;

/// <summary>
/// Audit extension for the Delivery aggregate root.
/// </summary>
public partial class Delivery : IAuditableEntity, IEntityWithCreatedUpdatedDate
{
    /// <inheritdoc />
    public DateTimeOffset? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; set; }

    DateTimeOffset? IEntityWithCreatedUpdatedDate.CreatedDate
    {
        get => CreatedAt;
        set => CreatedAt = value;
    }

    DateTimeOffset? IEntityWithCreatedUpdatedDate.UpdatedDate
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }
}
