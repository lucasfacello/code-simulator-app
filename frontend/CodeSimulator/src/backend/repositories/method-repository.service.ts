import { Injectable } from "@angular/core";
import ApiRepository from "./api-repository";
import { HttpClient } from "@angular/common/http";
import { CreateMethodImplementationModel } from "../services/method/models/CreateMethodImplementationModel";
import { CreateMethodSignatureModel } from "../services/method/models/CreateMethodSignatureModel";
import { AssociateMethodModel } from "../services/method/models/AssociateMethodModel";
import { CreateParameterModel } from "../services/method/models/CreateParameterModel";
import { CreateLocalVariableModel } from "../services/method/models/CreateLocalVariableModel";
import environments from "../../app/environments";

@Injectable({
  providedIn: 'root'
})
export class MethodRepositoryService extends ApiRepository {

  constructor(http: HttpClient) {
    super(environments.codeSimulatorApi, http)
  }

  public createMethodImplementation(
    classId: string,
    credentials: CreateMethodImplementationModel
  ) {
    return this.post(credentials, `classes/${classId}/methods`);
  }

  public createMethodSignature(
    interfaceId: string,
    credentials: CreateMethodSignatureModel
  ) {
    return this.post(credentials, `interfaces/${interfaceId}/methodSignatures`);
  }
  
  public associateMethod(
    methodImpId: string,
    credentials: AssociateMethodModel
  ) {
    return this.patch(credentials, `methods/${methodImpId}/associations`);
  }

  public deleteMethod(
    methodId: string
  ) {
    return this.delete(`methods/${methodId}`);
  }

  public addParameterToMethod(
    methodSigId: string,
    credentials: CreateParameterModel
  ) {
    return this.post(credentials, `methods/${methodSigId}/parameters`);
  }

  public addLocalVariableToMethod(
    methodImpId: string,
    credentials: CreateLocalVariableModel
  ) {
    return this.post(credentials, `methods/${methodImpId}/localVariables`);
  }
}