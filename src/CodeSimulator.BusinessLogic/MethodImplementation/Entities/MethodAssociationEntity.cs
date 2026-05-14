using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.Entities;

public sealed class MethodAssociationEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ParentMethodImplementationId { get; init; }
    public MethodImplementationEntity ParentMethodImplementation { get; init; } = null!;
    public Guid ChildMethodImplementationId { get; init; }
    public MethodImplementationEntity ChildMethodImplementation { get; init; } = null!;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public string? InvocationType { get; set; }
    public AttributeEntity? AttributeInvokes { get; set; }
    public Guid? AttributeInvokesId { get; set; }
    public ParameterEntity? ParameterInvokes { get; set; }
    public Guid? ParameterInvokesId { get; set; }
    public LocalVariableEntity? LocalVariableInvokes { get; set; }
    public Guid? LocalVariableInvokesId { get; set; }
}
