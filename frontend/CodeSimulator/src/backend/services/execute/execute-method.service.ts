import { Injectable } from "@angular/core";
import { ExecuteMethodRepositoryService } from "../../repositories/execute-method-repository.service";
import { Observable } from "rxjs";
import { ExecuteMethodModel } from "./models/ExecuteMethodModel";
import { PluginResponseModel } from "./models/PluginResponseModel";
import { HttpResponse } from "@angular/common/http";

@Injectable({
  providedIn: 'root'
})
export class ExecuteMethodService{

    constructor(private readonly _repository: ExecuteMethodRepositoryService) { }

    public executeMethod(
        credentials: ExecuteMethodModel
    ): Observable<HttpResponse<Blob>> {
        return this._repository.executeMethod(credentials);
    }

    public getAvailablePlugins(
    ): Observable<PluginResponseModel[]> {
        return this._repository.getAvailablePlugins();
    }
} 
