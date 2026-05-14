using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.WebApi.Controllers.Method;
using CodeSimulator.WebApi.Controllers.Method.Models;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public sealed class MethodImplementationEntityControllerTest
{
    private MethodImplementationEntityController _methodEntityController = null!;
    private Mock<IMethodImplementationEntityLogic> _methodEntityLogicMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _methodEntityLogicMock = new Mock<IMethodImplementationEntityLogic>(MockBehavior.Strict);
        _methodEntityController = new MethodImplementationEntityController(
            _methodEntityLogicMock.Object);
    }

    #region AssociateMethod
    [TestMethod]
    public void AssociateMethodShouldReturnOkWhenMethodIsAssociated()
    {
        var parentMethodId = Guid.NewGuid().ToString();
        var childMethodId = Guid.NewGuid().ToString();

        var requestDto = new AssociateMethodEntityRequestDto
        {
            MethodToInvokeId = childMethodId
        };

        _methodEntityLogicMock
            .Setup(logic => logic.AssociateMethod(parentMethodId, childMethodId))
            .Verifiable();

        _methodEntityController.AssociateMethod(parentMethodId, requestDto);

        _methodEntityLogicMock.Verify(
            logic => logic.AssociateMethod(parentMethodId, childMethodId),
            Times.Once);
    }
    #endregion
}
