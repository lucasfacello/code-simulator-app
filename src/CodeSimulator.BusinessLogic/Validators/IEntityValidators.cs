using CodeSimulator.BusinessLogic.Attribute.Validator;
using CodeSimulator.BusinessLogic.Class.Validator;
using CodeSimulator.BusinessLogic.Interface.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodSignature.Validator;

namespace CodeSimulator.BusinessLogic.Validators;

public interface IEntityValidators
{
    IAttributeEntityValidator Attribute { get; }
    IMethodImplementationEntityValidator MethodImplementation { get; }
    IClassEntityValidator Class { get; }
    IMethodSignatureEntityValidator MethodSignature { get; }
    IInterfaceEntityValidator Interface { get; }
}
