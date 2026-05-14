using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Interface.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;

namespace CodeSimulator.BusinessLogic.Class.Entities;

public sealed class ClassEntity
    : DataTypeEntity
{
    public ClassInheritanceType Inheritance { get; set; }
    public Guid? BaseClassId { get; set; }
    public ClassEntity? BaseClass { get; set; }
    public List<AttributeEntity> Attributes { get; init; } = [];
    public List<MethodImplementationEntity> MethodImplementations { get; set; } = [];
    public List<InterfaceEntity> InheritedInterfaces { get; set; } = [];
}
