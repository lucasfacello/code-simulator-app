import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { NamespaceRepositoryService } from "../../repositories/namespace-repository.service";
import NamespaceNameResponseModel from "./models/NamespaceNameResponseModel";
import { CreateNamespaceModel } from "./models/CreateNamespaceModel";

@Injectable({
  providedIn: 'root'
})
export class NamespaceService {

  constructor(private readonly _repository: NamespaceRepositoryService) { }

  public getAllNamespaces(
  ): Observable<NamespaceNameResponseModel[]> {
    return this._repository.getAllNamespaces();
  } 

  public createNamespace(
    credentials: CreateNamespaceModel
  ) {
    return this._repository.createNamespace(credentials);
  }
}
