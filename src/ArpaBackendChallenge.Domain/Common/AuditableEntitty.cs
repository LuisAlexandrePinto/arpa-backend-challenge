namespace ArpaBackendChallenge.Domain.Common;

// Base class providing primary key and audit timestamps for domain entities.
public abstract class AuditableEntitty
{
    #region Properties
    public int Id { get; protected set; }
    public DateTimeOffset CreationDateTime { get; protected set; }
    public DateTimeOffset LastUpdateDateTime { get; protected set; }
    #endregion
    #region Methods
    // Initializes both timestamps when the entity is first created.
    public void SetAuditOnCreate(DateTimeOffset creationTime)
    {
        CreationDateTime = creationTime;
        LastUpdateDateTime = creationTime;
    }
    // Updates only the modification timestamp while keeping CreationDateTime intact.
    public void SetAuditOnUpdate(DateTimeOffset updateTime)
    {        
        LastUpdateDateTime = updateTime;
    }
    #endregion
}
