using CodeSimulator.BusinessLogic.Attribute.Validator;
using CodeSimulator.BusinessLogic.Class.Validator;
using CodeSimulator.BusinessLogic.Interface.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodSignature.Validator;
using CodeSimulator.BusinessLogic.Validators;
using Moq;

namespace CodeSimulator.BusinessLogic.Test;

[TestClass]
public class EntityValidatorsTest
{
    [TestMethod]
    public void ConstructorShouldAssignAllValidatorsCorrectly()
    {
        var attributeValidatorMock = new Mock<IAttributeEntityValidator>().Object;
        var methodImplementationValidatorMock = new Mock<IMethodImplementationEntityValidator>().Object;
        var classValidatorMock = new Mock<IClassEntityValidator>().Object;
        var methodSignatureValidatorMock = new Mock<IMethodSignatureEntityValidator>().Object;
        var interfaceValidatorMock = new Mock<IInterfaceEntityValidator>().Object;

        var entityValidators = new EntityValidators(
            attributeValidatorMock,
            methodImplementationValidatorMock,
            classValidatorMock,
            methodSignatureValidatorMock,
            interfaceValidatorMock);

        Assert.AreSame(attributeValidatorMock, entityValidators.Attribute);
        Assert.AreSame(methodImplementationValidatorMock, entityValidators.MethodImplementation);
        Assert.AreSame(classValidatorMock, entityValidators.Class);
        Assert.AreSame(methodSignatureValidatorMock, entityValidators.MethodSignature);
        Assert.AreSame(interfaceValidatorMock, entityValidators.Interface);
    }
}
