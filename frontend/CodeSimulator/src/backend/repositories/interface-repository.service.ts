import { Injectable } from "@angular/core";
import ApiRepository from "./api-repository";
import { HttpClient } from "@angular/common/http";
import { CreateInterfaceModel } from "../services/interface/models/CreateInterfaceModel";
import { Observable } from "rxjs";
import { InterfaceResponseModel } from "../services/interface/models/InterfaceResponseModel";
import { DeleteInterfaceModel } from "../services/interface/models/DeleteInterfaceModel";
import { MethodSignatureModel } from "../services/interface/models/MethodSignatureModel";
import environments from "../../app/environments";

@Injectable({
  providedIn: 'root'
})
export class InterfaceRepositoryService extends ApiRepository {

  constructor(http: HttpClient) {
    super(environments.codeSimulatorApi, http)
   }

  public createInterface(
    credentials: CreateInterfaceModel
  ) {
    return this.post(credentials, 'interfaces');
  }

  public getAllInterfaces(
  ) : Observable<InterfaceResponseModel[]>{
    return this.get('interfaces');
  }

  public deleteInterface(
    credentials: DeleteInterfaceModel
  ){
    return this.delete(`interfaces/${credentials.interfaceId}`);
  }

  public getMethodsSignatures(
    interfaceId: string
  ): Observable<MethodSignatureModel[]> {
    return this.get(`interfaces/${interfaceId}/methodSignatures`);
  }
}
