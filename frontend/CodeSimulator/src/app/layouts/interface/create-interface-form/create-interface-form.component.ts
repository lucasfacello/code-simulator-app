import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { Router } from '@angular/router';
import { NamespaceService } from '../../../../backend/services/namespace/namespace.service';
import { CreateInterfaceModel } from '../../../../backend/services/interface/models/CreateInterfaceModel';
import { InterfaceService } from '../../../../backend/services/interface/interface.service';

@Component({
  selector: 'app-create-interface-form',
  templateUrl: './create-interface-form.component.html',
  styles: ``
})
export class CreateInterfaceFormComponent {
  namespaceOptions: DropdownOption[] = [];
  successMessage = '';
  isLoadingNamespaces = true;
  selectedBaseNamespaceName: string | null = null;

  readonly formField = {
    name: {
      required: 'Interface name is required',
    },
    basenamespacename: {
      required: 'Base namespace is required',
    }
  };

  readonly createInterfaceForm = new FormGroup({
    Name: new FormControl('', Validators.required),
    BaseNamespaceName: new FormControl(null)
  });
  
  registerStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _interfaceService: InterfaceService,
    private readonly _namespaceService: NamespaceService
  ) {
    this.loadNamespaceOptions();
  }

  get model(): CreateInterfaceModel {
    return this.createInterfaceForm.value as CreateInterfaceModel;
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

  public onSubmit(values: CreateInterfaceModel) {
    if (this.createInterfaceForm.invalid) {
      this.createInterfaceForm.markAllAsTouched();
      return;
    }
    
    this.successMessage = '';
    this.registerStatus = { loading: true };

    this._interfaceService.createInterface(values)
      .subscribe({
        next: () => {
          this.registerStatus = null;
          this.successMessage = 'Namespace was created correctly! ✅';
          setTimeout(() => this.successMessage = '', 3000);
        },
        error: (error) => {
          this.registerStatus = {
            error: typeof error === 'string'
              ? error
              : error.message ?? error.mensaje ?? 'Error desconocido'
          };
        }
      });
  }
}
