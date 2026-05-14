using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.MethodImplementation;

public interface IMethodImplementationEntityRepository
    : IRepository<MethodImplementationEntity>
{
    MethodImplementationEntity GetMethodById(Guid methodEntityId);
    List<MethodImplementationEntity> GetAllMethodsWithParameters();
    List<MethodImplementationEntity> GetAllMethodsWithLocalVariables();
    void CreateAssociation(MethodAssociationEntity associationEntity);
}
