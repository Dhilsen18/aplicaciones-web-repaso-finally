using eb4370u202319440.API.Shared.Domain.Model;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace eb4370u202319440.API.Logistics.Domain.Model.Aggregates;

/// <summary>
/// Audit extension for the Rider aggregate root.
/// </summary>
public partial class Rider : IAuditableEntity, IEntityWithCreatedUpdatedDate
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
