import { MethodRepositoryService } from "../../repositories/method-repository.service";
import { CreateMethodImplementationModel } from "./models/CreateMethodImplementationModel";
import { Injectable } from "@angular/core";
import { CreateMethodSignatureModel } from "./models/CreateMethodSignatureModel";
import { AssociateMethodModel } from "./models/AssociateMethodModel";
import { CreateParameterModel } from "./models/CreateParameterModel";
import { CreateLocalVariableModel } from "./models/CreateLocalVariableModel";

@Injectable({
  providedIn: 'root'
})
export class MethodService {

    constructor(private readonly _repository: MethodRepositoryService) { }

    public createMethodImplementation(
        classId: string,
        credentials: CreateMethodImplementationModel
    ) {
        return this._repository.createMethodImplementation(classId, credentials);
    }

    public createMethodSignature(
        interfaceId: string,
        credentials: CreateMethodSignatureModel
    ) {
        return this._repository.createMethodSignature(interfaceId, credentials);
    }

    public associateMethod(
        methodImpId: string,
        credentials: AssociateMethodModel
    ) {
        return this._repository.associateMethod(methodImpId, credentials);
    }

    public deleteMethod(
        methodId: string
    ) {
        return this._repository.deleteMethod(methodId);
    }

    public addParameterToMethod(
        methodSigId: string,
        credentials: CreateParameterModel
    ) {
        return this._repository.addParameterToMethod(methodSigId, credentials);
    }

    public addLocalVariableToMethod(
        methodImpId: string,
        credentials: CreateLocalVariableModel
    ) {
        return this._repository.addLocalVariableToMethod(methodImpId, credentials);
    }
}
