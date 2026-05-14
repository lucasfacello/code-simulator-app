using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.LocalVariable.Entities;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation.Entities;

public sealed record MethodImplementationEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid MethodSignatureId { get; set; }
    public MethodSignatureEntity MethodSignature { get; set; } = null!;
    public Guid ClassAssociatedId { get; set; }
    public ClassEntity ClassAssociated { get; set; } = null!;
    public MethodInheritanceType InheritanceType { get; set; }
    public Accessibility Access { get; set; }
    public MemberScope Scope { get; set; }
    public List<LocalVariableEntity> LocalVariables { get; set; } = [];
    public List<MethodAssociationEntity> ParentAssociations { get; set; } = [];
    public List<MethodAssociationEntity> ChildAssociations { get; set; } = [];
}
