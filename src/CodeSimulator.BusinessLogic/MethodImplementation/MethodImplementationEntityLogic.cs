using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Entities;
using CodeSimulator.BusinessLogic.Enums;
using CodeSimulator.BusinessLogic.Exceptions;
using CodeSimulator.BusinessLogic.MethodImplementation.Entities;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Entities;

namespace CodeSimulator.BusinessLogic.MethodImplementation;

public sealed class MethodImplementationEntityLogic(
    IClassEntityLogic classEntityLogic,
    IMethodSignatureEntityLogic methodSignatureEntityLogic,
    IMethodImplementationEntityRepository methodImplementationEntityRepository,
    IMethodImplementationEntityValidator methodImplementationEntityValidator)
    : IMethodImplementationEntityLogic
{
    public MethodImplementationEntity Create(CreateMethodImplementationEntityArgs args, string classId)
    {
        methodImplementationEntityValidator.CreateMethodValidations(args, classId);

        var methodSignature = CreateMethodSignature(args);

        var classToAssociate = classEntityLogic.GetClassByIdWithBaseClassAndBaseNamespace(classId);
        EnsureClassBecomesAbstractIfNeeded(args, classToAssociate);

        var methodImplementation = new MethodImplementationEntity
        {
            MethodSignatureId = methodSignature.Id,
            MethodSignature = methodSignature,
            ClassAssociatedId = classToAssociate.Id,
            ClassAssociated = classToAssociate,
            InheritanceType = args.InheritanceType,
            Access = args.Access,
            Scope = args.Scope,
        };

        methodSignature.MethodImplementation = methodImplementation;
        methodSignature.MethodImplementationId = methodImplementation.Id;

        methodImplementationEntityRepository.Create(methodImplementation);
        SaveChanges();

        return methodImplementation;
    }

    public void AssociateMethod(string parentMethodEntityId, string sonMethodEntityId)
    {
        var parent = GetMethodById(parentMethodEntityId);
        var child = GetMethodById(sonMethodEntityId);

        methodImplementationEntityValidator.AssociateMethodsValidator(parent, child);

        var association = new MethodAssociationEntity
        {
            ParentMethodImplementationId = parent.Id,
            ParentMethodImplementation = parent,
            ChildMethodImplementationId = child.Id,
            ChildMethodImplementation = child,
            CreatedAt = DateTime.UtcNow
        };

        SetFormOfInvocation(association);

        methodImplementationEntityValidator.ValidateFormOfInvokation(association);

        methodImplementationEntityRepository.CreateAssociation(association);
        methodImplementationEntityRepository.SaveChanges();
    }

    public MethodImplementationEntity GetMethodById(string methodEntityId)
    {
        if(!Exists(x => x.Id.ToString().Equals(methodEntityId, StringComparison.OrdinalIgnoreCase)))
        {
            throw new EntityNotFoundException($"Method with id {methodEntityId} does not exist.");
        }

        return methodImplementationEntityRepository.GetMethodById(Guid.Parse(methodEntityId));
    }

    public List<MethodImplementationEntity> GetAllMethods(string classEntityId)
    {
        var methods = classEntityLogic.GetAllMethods(classEntityId);

        return methods;
    }

    private void SetFormOfInvocation(MethodAssociationEntity association)
    {
        var parent = association.ParentMethodImplementation;
        var child = association.ChildMethodImplementation;

        if(parent.ClassAssociated.Id == child.ClassAssociated.Id)
        {
            association.InvocationType = "this";
        }
        else if(methodImplementationEntityValidator.InheritsFrom(parent.ClassAssociated, child.ClassAssociated))
        {
            association.InvocationType = "base";
        }
        else
        {
            var matchingAttribute = parent.ClassAssociated.Attributes
                .FirstOrDefault(a => a.DataType.Id == child.ClassAssociated.Id);

            if(matchingAttribute is not null)
            {
                association.InvocationType = "attribute";
                association.AttributeInvokes = matchingAttribute;
                association.AttributeInvokesId = matchingAttribute.Id;
            }
            else
            {
                var matchingParameter = parent.MethodSignature.Parameters
                    .FirstOrDefault(p => p.DataType.Id == child.ClassAssociated.Id);

                if(matchingParameter is not null)
                {
                    association.InvocationType = "parameter";
                    association.ParameterInvokes = matchingParameter;
                    association.ParameterInvokesId = matchingParameter.Id;
                }
                else
                {
                    var matchingLocal = parent.LocalVariables
                        .FirstOrDefault(lv => lv.DataType.Id == child.ClassAssociated.Id);

                    if(matchingLocal is null)
                    {
                        return;
                    }

                    association.InvocationType = "localVariable";
                    association.LocalVariableInvokes = matchingLocal;
                    association.LocalVariableInvokesId = matchingLocal.Id;
                }
            }
        }
    }

    private bool Exists(Func<MethodImplementationEntity, bool> predicate)
    {
        return methodImplementationEntityRepository.Exists(predicate);
    }

    private void EnsureClassBecomesAbstractIfNeeded(CreateMethodImplementationEntityArgs args, ClassEntity classEntity)
    {
        var mustBecomeAbstract = args.InheritanceType == MethodInheritanceType.Abstract && classEntity.Inheritance != ClassInheritanceType.Abstract;

        if(!mustBecomeAbstract)
        {
            return;
        }

        classEntity.Inheritance = ClassInheritanceType.Abstract;
        classEntityLogic.ValidateUpdate(classEntity);
        classEntityLogic.SaveChanges();
    }

    private void SaveChanges()
    {
        methodImplementationEntityRepository.SaveChanges();
    }

    private MethodSignatureEntity CreateMethodSignature(CreateMethodImplementationEntityArgs args)
    {
        var methodSignatureArgs = new CreateMethodSignatureEntityArgs(
            args.Name,
            args.ReturnTypeName);

        var methodSignatureId = methodSignatureEntityLogic.Create(methodSignatureArgs);

        return methodSignatureEntityLogic.GetMethodSignatureById(methodSignatureId);
    }
}
