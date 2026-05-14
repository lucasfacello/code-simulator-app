using CodeSimulator.BusinessLogic.DataType.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.BusinessLogic.Parameter.Entities;
using CodeSimulator.BusinessLogic.Parameter.Validator;
using Moq;

namespace CodeSimulator.BusinessLogic.Test.Parameter;

[TestClass]
public class ParameterEntityValidatorTest
{
    private Mock<IMethodImplementationEntityValidator> _methodValidatorMock = null!;
    private ParameterEntityValidator _validator = null!;

    [TestInitialize]
    public void Setup()
    {
        _methodValidatorMock = new Mock<IMethodImplementationEntityValidator>();
        _validator = new ParameterEntityValidator(_methodValidatorMock.Object);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateParameterValidationsShouldThrowWhenParameterWithSameNameAlreadyExists()
    {
        var parameter = new ParameterEntity { Name = "x", DataType = PredefinedPrimitiveTypeEntities.Int };

        var methodSignature = new MethodSignatureEntity
        {
            Name = "TestMethod",
            ReturnTypeId = PredefinedPrimitiveTypeEntities.Void.Id,
            Parameters = [parameter]
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodSignature
        };

        methodSignature.MethodImplementationId = method.Id;

        var newParameter = new ParameterEntity
        {
            Name = "x",
            DataType = PredefinedPrimitiveTypeEntities.Int,
            MethodSignatureAssociated = methodSignature
        };

        _validator.CreateParameterValidations(newParameter, methodSignature);
    }

    [TestMethod]
    public void CreateParameterValidationsShouldPassWhenParameterNameIsUnique()
    {
        var methodSignature = new MethodSignatureEntity
        {
            Name = "TestMethod",
            Parameters = [new ParameterEntity { Name = "a", DataType = PredefinedPrimitiveTypeEntities.Int }]
        };

        var newParameter = new ParameterEntity
        {
            Name = "b",
            DataType = PredefinedPrimitiveTypeEntities.Int,
            MethodSignatureAssociated = methodSignature
        };

        _validator.CreateParameterValidations(newParameter, methodSignature);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CreateParameterValidationsShouldThrowWhenMethodWouldOverrideSealedMethod()
    {
        var methodSignature = new MethodSignatureEntity
        {
            Name = "method",
            Parameters = []
        };

        var method = new MethodImplementationEntity
        {
            Id = Guid.NewGuid(),
            MethodSignature = methodSignature
        };

        methodSignature.MethodImplementationId = method.Id;

        var parameterToAdd = new ParameterEntity
        {
            Name = "x",
            DataType = PredefinedPrimitiveTypeEntities.Int,
            MethodSignatureAssociated = methodSignature
        };

        _methodValidatorMock
            .Setup(v => v.CreateParameterValidations(parameterToAdd, method.Id))
            .Throws(new InvalidOperationException("Cannot override sealed method"));

        _validator.CreateParameterValidations(parameterToAdd, methodSignature);
    }
}
