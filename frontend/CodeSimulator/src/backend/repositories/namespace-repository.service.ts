import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { Injectable } from "@angular/core";
import NamespaceNameResponseModel from "../services/namespace/models/NamespaceNameResponseModel";
import { CreateNamespaceModel } from "../services/namespace/models/CreateNamespaceModel";
import ApiRepository from "./api-repository";
import environments from "../../app/environments";

@Injectable({
  providedIn: 'root'
})
export class NamespaceRepositoryService extends ApiRepository {

  constructor( _http: HttpClient) {
    super(environments.codeSimulatorApi, _http)
   }

  public getAllNamespaces(
  ): Observable<NamespaceNameResponseModel[]> {
    return this.get('namespaces');
  }

  public createNamespace(
    credentials: CreateNamespaceModel
  ) {
    return this.post<NamespaceNameResponseModel>(credentials, 'namespaces');
  }
}