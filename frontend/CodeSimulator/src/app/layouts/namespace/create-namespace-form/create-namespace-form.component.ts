import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { NamespaceService } from '../../../../backend/services/namespace/namespace.service';
import { CreateNamespaceModel } from '../../../../backend/services/namespace/models/CreateNamespaceModel';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';

@Component({
  selector: 'app-create-namespace-form',
  templateUrl: './create-namespace-form.component.html',
  styles: ``
})
export class CreateNamespaceFormComponent {
  namespaceOptions: DropdownOption[] = [];
  successMessage = '';
  isLoadingNamespaces = true;
  selectedBaseNamespaceName: string | null = null;

  readonly formField = {
    name: {
      required: 'Namespace name is required',
    },
    basenamespacename: {
      required: 'Base namespace is required',
    }
  };

  readonly createNamespaceForm = new FormGroup({
    Name: new FormControl('', Validators.required),
    BaseNamespaceName: new FormControl(null)
  });

  registerStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _namespaceService: NamespaceService
  ) {
    this.loadNamespaceOptions();
  }

  get model(): CreateNamespaceModel {
    return this.createNamespaceForm.value as CreateNamespaceModel;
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

  public onSubmit(values: CreateNamespaceModel) {
    this.successMessage = '';
    if (this.createNamespaceForm.invalid) {
      this.createNamespaceForm.markAllAsTouched();
      return;
    }

    this.registerStatus = { loading: true };

    this._namespaceService.createNamespace(values)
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
