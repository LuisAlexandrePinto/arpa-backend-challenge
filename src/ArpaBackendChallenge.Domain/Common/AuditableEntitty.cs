namespace ArpaBackendChallenge.Domain.Common;
public abstract class AuditableEntitty
{
    public int Id { get; protected set; }
    public DateTimeOffset CreationDateTime { get; protected set; }
    public DateTimeOffset LastUpdateDateTime { get; protected set; }

    public void SetAuditOnCreate(DateTimeOffset creationTime)
    {
        CreationDateTime = creationTime;
        LastUpdateDateTime = creationTime;
    }
    public void SetAuditOnUpdate(DateTimeOffset updateTime)
    {        
        LastUpdateDateTime = updateTime;
    }
}
