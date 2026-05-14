import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { NamespaceService } from '../../../../backend/services/namespace/namespace.service';
import { CreateClassModel } from '../../../../backend/services/class/models/CreateClassModel';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { ClassService } from '../../../../backend/services/class/class.service';

@Component({
  selector: 'app-create-class-form',
  templateUrl: './create-class-form.component.html',
  styles: ``
})
export class CreateClassFormComponent {

  readonly formField = {
    name: {
      required: 'Class name is required',
    },
    inheritance: {
      required: 'Inheritance type is required',
    },
    baseclassname: {
      required: 'Base class is required',
    },
    basenamespacename: {
      required: 'Base namespace is required',
    }
  };

  readonly createClassForm = new FormGroup({
    Name: new FormControl('', Validators.required),
    Inheritance: new FormControl('CONCRETE', Validators.required),
    BaseClassName: new FormControl(null),
    BaseNamespaceName: new FormControl(null)
  });

  classOptions: DropdownOption[] = [];
  namespaceOptions: DropdownOption[] = [];

  isLoadingClasses = true;
  isLoadingNamespaces = true;

  successMessage = '';

  registerStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _classService: ClassService,
    private readonly _namespaceService: NamespaceService
  ) {
    this.loadClassOptions();
    this.loadNamespaceOptions();
  }

  get model(): CreateClassModel {
    return this.createClassForm.value as CreateClassModel;
  }

  private loadClassOptions(): void {
    this.isLoadingClasses = true;

    this._classService.getAllClasses().subscribe({
      next: (classes) => {
        this.classOptions = classes.map(c => ({
          label: c.name,
          value: c.name
        }));
        this.isLoadingClasses = false;
      },
      error: (error) => {
        console.error('Error loading classes:', error);
        this.classOptions = [];
        this.isLoadingClasses = false;
      }
    });
  }

  private loadNamespaceOptions(): void {
    this.isLoadingNamespaces = true;

    this._namespaceService.getAllNamespaces().subscribe({
      next: (namespaces) => {
        this.namespaceOptions = namespaces.map(ns => ({
          label: ns.name,
          value: ns.name
        }));
        this.isLoadingNamespaces = false;
      },
      error: (error) => {
        console.error('Error loading namespaces:', error);
        this.namespaceOptions = [];
        this.isLoadingNamespaces = false;
      }
    });
  }

  public onSubmit(values: CreateClassModel): void {
    if (this.createClassForm.invalid) {
      this.createClassForm.markAllAsTouched();
      return;
    }

    this.registerStatus = { loading: true };

    this._classService.createClass(values).subscribe({
      next: () => {
        this.registerStatus = null;
        this.successMessage = 'Class was created successfully ✅';
        setTimeout(() => this.successMessage = '', 3000);
      },
      error: (error) => {
        const message = error.error?.message || 'Unexpected error';
        this.registerStatus = { error: message };
        console.error('Backend error:', error);
      }
    });
  }
}