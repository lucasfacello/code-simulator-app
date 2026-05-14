import { Injectable } from "@angular/core";
import ApiRepository from "./api-repository";
import { HttpClient, HttpResponse } from "@angular/common/http";
import environments from "../../app/environments";
import { ExecuteMethodModel } from "../services/execute/models/ExecuteMethodModel";
import { Observable } from "rxjs";
import { PluginResponseModel } from "../services/execute/models/PluginResponseModel";

@Injectable({
  providedIn: 'root'
})
export class ExecuteMethodRepositoryService extends ApiRepository {

  constructor(_http: HttpClient) {
    super(environments.codeSimulatorApi, _http);
  }

  public executeMethod(
    credentials: ExecuteMethodModel
  ) : Observable<HttpResponse<Blob>> {
    return this.postBlob(credentials, `methods/executions`);
  }

  public getAvailablePlugins(
  ): Observable<PluginResponseModel[]> {
    return this.get(`methods/transformers`);
  }
}
