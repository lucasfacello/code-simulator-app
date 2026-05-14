using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.WebApi.Controllers.Method;
using Moq;

namespace CodeSimulator.WebApi.Test;

[TestClass]
public class MethodSignatureEntityControllerTest
{
    private MethodSignatureEntityController _methodSignatureEntityController = null!;
    private Mock<IMethodSignatureEntityLogic> _methodSignatureEntityLogicMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _methodSignatureEntityLogicMock = new Mock<IMethodSignatureEntityLogic>(MockBehavior.Strict);
        _methodSignatureEntityController = new MethodSignatureEntityController(
            _methodSignatureEntityLogicMock.Object);
    }

    #region Delete
    [TestMethod]
    public void DeleteShouldCallLogicAndAssume204()
    {
        var methodEntityId = Guid.NewGuid().ToString();

        _methodSignatureEntityLogicMock
            .Setup(m => m.Delete(methodEntityId));

        _methodSignatureEntityController.Delete(methodEntityId);

        _methodSignatureEntityLogicMock.Verify(m => m.Delete(methodEntityId), Times.Once);
    }
    #endregion
}
