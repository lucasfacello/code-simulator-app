using CodeSimulator.BusinessLogic.MethodSignature.Entities;
using CodeSimulator.Repository.Abstractions;

namespace CodeSimulator.BusinessLogic.MethodSignature;

public interface IMethodSignatureEntityRepository
    : IRepository<MethodSignatureEntity>
{
    MethodSignatureEntity GetByIdWithParameters(Guid methodSignatureId);
    List<MethodSignatureEntity> GetAllWithParameters();
}
