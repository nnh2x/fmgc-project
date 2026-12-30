namespace Authentication.Domain.Common;

public interface ISoftDeletable
{
    bool IsDeleted { get; }
    DateTime? DeletedAtUtc { get; }
    Guid? DeletedBy { get; }

    void SoftDelete(Guid? actorId = null);
    void Restore();
}
