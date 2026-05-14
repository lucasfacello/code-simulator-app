import { Injectable } from "@angular/core";
import { CreateInterfaceModel } from "./models/CreateInterfaceModel";
import { Observable } from "rxjs";
import { InterfaceRepositoryService } from "../../repositories/interface-repository.service";
import { InterfaceResponseModel } from "./models/InterfaceResponseModel";
import { DeleteInterfaceModel } from "./models/DeleteInterfaceModel";
import { MethodSignatureModel } from "./models/MethodSignatureModel";

@Injectable({
  providedIn: 'root'
})
export class InterfaceService {

    constructor(private readonly _repository: InterfaceRepositoryService) { }

    public createInterface(
        credentials: CreateInterfaceModel
    ) {
        return this._repository.createInterface(credentials);
    }

    public getAllInterfaces(
    ): Observable<InterfaceResponseModel[]>{
        return this._repository.getAllInterfaces();
    }

    public deleteInterface(
        credentials: DeleteInterfaceModel
    ) {
        return this._repository.deleteInterface(credentials);
    }

    public getMethodsSignatures(
        interfaceId: string
    ): Observable<MethodSignatureModel[]> {
        return this._repository.getMethodsSignatures(interfaceId);
    }
}
