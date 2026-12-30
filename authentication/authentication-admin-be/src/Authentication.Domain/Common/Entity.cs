namespace Authentication.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; protected set; }
    public Guid? CreatedBy { get; protected set; }
    public Guid? UpdatedBy { get; protected set; }

    public void SetCreated(Guid? actorId = null)
    {
        CreatedAtUtc = DateTime.UtcNow;
        CreatedBy = actorId;
    }

    public void SetUpdated(Guid? actorId = null)
    {
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = actorId;
    }
}
