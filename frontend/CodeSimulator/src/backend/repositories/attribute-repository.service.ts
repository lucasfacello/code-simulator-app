import { Injectable } from "@angular/core";
import ApiRepository from "./api-repository";
import { HttpClient } from "@angular/common/http";
import { CreateAttributeModel } from "../services/attribute/models/CreateAttributeModel";
import environments from "../../app/environments";

@Injectable({
  providedIn: 'root'
})
export class AttributeRepositoryService extends ApiRepository {
    
    constructor(_http: HttpClient) {
      super(environments.codeSimulatorApi, _http);
    }

    public createAttribute(
        classEntityId: string,
        credentials: CreateAttributeModel
    ) {
        return this.post(credentials, `classes/${classEntityId}/attributes`);
    }

    public updateAttribute(
        attributeId: string,
        credentials: CreateAttributeModel,
    ) {
        return this.patch(credentials, `attributes/${attributeId}`);
    }

    public getAttributeById(
        attributeId: string
      ) {
        return this.get<CreateAttributeModel>(`attributes/${attributeId}`);
    }

    public deleteAttribute(
        attributeId: string
      ) {
        return this.delete(`attributes/${attributeId}`);
      }
}