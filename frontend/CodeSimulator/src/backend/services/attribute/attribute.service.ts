import { Injectable } from "@angular/core";
import { AttributeRepositoryService } from "../../repositories/attribute-repository.service";
import { CreateAttributeModel } from "./models/CreateAttributeModel";

@Injectable({
  providedIn: 'root'
})
export class AttributeService {

  constructor(private readonly _repository: AttributeRepositoryService) {}

    public createAttribute(
        classEntityId: string,
        credentials: CreateAttributeModel
    ) {
        return this._repository.createAttribute(classEntityId, credentials);
    }

    public updateAttribute(
        attributeId: string,
        credentials: CreateAttributeModel,
    ) {
        return this._repository.updateAttribute(attributeId, credentials);
    }

    public getAttributeById(
        attributeId: string
      ) {
        return this._repository.getAttributeById(attributeId);
      }

      public deleteAttribute(
        attributeId: string
      ) {
        return this._repository.deleteAttribute(attributeId);
      }
}