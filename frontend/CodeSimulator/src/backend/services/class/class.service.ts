import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ClassRepositoryService } from '../../repositories/class-repository.service';
import { CreateClassModel } from './models/CreateClassModel';
import { GetClassesResponseModel } from './models/GetClassesResponseModel';
import { GetAllMethodsImplementationsResponseModel } from './models/GetAllMethodsImplementationsResponseModel';
import { InheritInterfaceModel } from './models/InheritInterfaceModel';
import { GetAllAttributesResponseModel } from './models/GetAllAttributesResponseModel';

@Injectable({
  providedIn: 'root'
})
export class ClassService {

  constructor(private readonly _repository: ClassRepositoryService) {}

  public getAllClasses(
  ): Observable<GetClassesResponseModel[]> {
    return this._repository.getAllClasses();
  }

  public getClassById(
    classEntityId: string
  ): Observable<CreateClassModel> {
    return this._repository.getClassById(classEntityId);
  }

  public createClass(
    credentials: CreateClassModel
  ) {
    return this._repository.createClass(credentials);
  } 

  public updateClass(
    classEntityId: string,
    credentials: CreateClassModel
  ) {
    return this._repository.updateClass(classEntityId, credentials);
  }

  public deleteClass(
    classEntityId: string
  ) {
    return this._repository.deleteClass(classEntityId);
  }

  public getClassMethodsImplementations(
    classEntityId: string
  ): Observable<GetAllMethodsImplementationsResponseModel[]> {
    return this._repository.getClassMethodsImplementations(classEntityId);
  }

  public getAllClassAttributes(
    classEntityId: string
  ): Observable<GetAllAttributesResponseModel[]> {
    return this._repository.getAllClassAttributes(classEntityId);
  }

  public inheritInterface(
    classEntityId: string,
    credentials: InheritInterfaceModel
  )
    {
    return this._repository.inheritInterface(classEntityId, credentials);
    }
}
