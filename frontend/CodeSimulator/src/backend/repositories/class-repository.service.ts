import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import ApiRepository from './api-repository';
import { CreateClassModel } from '../services/class/models/CreateClassModel';
import { GetClassesResponseModel } from '../services/class/models/GetClassesResponseModel';
import { GetAllMethodsImplementationsResponseModel } from '../services/class/models/GetAllMethodsImplementationsResponseModel';
import { InheritInterfaceModel } from '../services/class/models/InheritInterfaceModel';
import { GetAllAttributesResponseModel } from '../services/class/models/GetAllAttributesResponseModel';
import environments from '../../app/environments';

@Injectable({
  providedIn: 'root'
})
export class ClassRepositoryService extends ApiRepository {

  constructor(_http: HttpClient) {
    super(environments.codeSimulatorApi, _http);
  }

  public getAllClasses(
  ): Observable<GetClassesResponseModel[]> {
    return this.get('classes');
 }

  public getClassById(
    classEntityId: string
  ): Observable<CreateClassModel> {
    return this.get(`classes/${classEntityId}`);
  }

  public createClass(
    credentials: CreateClassModel
  ){
    return this.post(credentials, 'classes');
  }

  public updateClass(
    classEntityId: string,
    credentials: CreateClassModel
  ) {
    return this.patch(credentials, `classes/${classEntityId}`);
  }

  public deleteClass(
    classEntityId: string
  ) {
    return this.delete(`classes/${classEntityId}`);
  }

  public getClassMethodsImplementations(
    classEntityId: string
  ): Observable<GetAllMethodsImplementationsResponseModel[]> {
    return this.get(`classes/${classEntityId}/methods`);
  }

  public getAllClassAttributes(
    classEntityId: string
  ): Observable<GetAllAttributesResponseModel[]> {
    return this.get(`classes/${classEntityId}/attributes`);
  }

  public inheritInterface(
    classEntityId: string,
    credentials: InheritInterfaceModel
  ) {
    return this.patch<void>(credentials, `classes/${classEntityId}/interfaces`);
  }
}
