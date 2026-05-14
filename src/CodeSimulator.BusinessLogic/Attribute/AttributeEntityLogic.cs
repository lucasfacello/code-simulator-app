using CodeSimulator.BusinessLogic.Attribute.Entities;
using CodeSimulator.BusinessLogic.Attribute.Validator;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.DataType;

namespace CodeSimulator.BusinessLogic.Attribute;

public sealed class AttributeEntityLogic(
    IAttributeEntityRepository attributeEntityRepository,
    IDataTypeEntityLogic dataTypeEntityLogic,
    IClassEntityLogic classEntityLogic,
    IAttributeEntityValidator attributeEntityValidator)
    : IAttributeEntityLogic
{
    public AttributeEntity Create(CreateAttributeEntityArgs args, string classEntityId)
    {
        attributeEntityValidator.CreateValidator(args, classEntityId);

        var classToAssociate = classEntityLogic.GetClassById(classEntityId);
        var datatypeToAssociate = dataTypeEntityLogic.GetDataTypeByName(args.DataTypeName);
        var instantiatedType = dataTypeEntityLogic.GetDataTypeByName(args.InstantiatedTypeName);

        var attribute = new AttributeEntity
        {
            Id = Guid.NewGuid(),
            Name = args.Name,
            DataTypeId = datatypeToAssociate.Id,
            DataType = datatypeToAssociate,
            ClassAssociatedId = classToAssociate.Id,
            ClassAssociated = classToAssociate,
            Access = args.Access,
            Scope = args.Scope,
            InstantiatedTypeId = instantiatedType.Id,
            InstantiatedType = instantiatedType
        };

        attributeEntityRepository.Create(attribute);
        SaveChanges();

        return attribute;
    }

    public AttributeEntity Update(CreateAttributeEntityArgs args, string idAttribute)
    {
        attributeEntityValidator.UpdateValidator(args, idAttribute);

        var attributeToUpdate = attributeEntityRepository.GetById(Guid.Parse(idAttribute));
        var datatypeToAssociate = dataTypeEntityLogic.GetDataTypeByName(args.DataTypeName);
        var instantiatedTypeToUpdate = dataTypeEntityLogic.GetDataTypeByName(args.InstantiatedTypeName);

        attributeToUpdate.Name = args.Name;
        attributeToUpdate.DataTypeId = datatypeToAssociate.Id;
        attributeToUpdate.DataType = datatypeToAssociate;
        attributeToUpdate.Access = args.Access;
        attributeToUpdate.Scope = args.Scope;
        attributeToUpdate.InstantiatedTypeId = instantiatedTypeToUpdate.Id;
        attributeToUpdate.InstantiatedType = instantiatedTypeToUpdate;

        attributeEntityRepository.Update(attributeToUpdate);
        SaveChanges();

        return attributeToUpdate;
    }

    public void Delete(string idAttribute)
    {
        attributeEntityValidator.DeleteValidator(idAttribute);

        var attributeToDelete = attributeEntityRepository.GetById(Guid.Parse(idAttribute));

        attributeEntityRepository.Delete(attributeToDelete);
        SaveChanges();
    }

    public AttributeEntity GetById(string idAttribute)
    {
        var attribute = attributeEntityRepository.GetAttributeByIdWithDataType(Guid.Parse(idAttribute));

        return attribute;
    }

    public List<AttributeEntity> GetAllAttributes(string classEntityId)
    {
        var attributes = classEntityLogic.GetAllAttributes(classEntityId);

        return attributes;
    }

    private void SaveChanges()
    {
        attributeEntityRepository.SaveChanges();
    }
}
