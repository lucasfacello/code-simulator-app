import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { Router } from '@angular/router';
import { InterfaceService } from '../../../../backend/services/interface/interface.service';
import { DeleteInterfaceModel } from '../../../../backend/services/interface/models/DeleteInterfaceModel';

@Component({
  selector: 'app-delete-interface-form',
  templateUrl: './delete-interface-form.component.html',
  styles: ``
})
export class DeleteInterfaceFormComponent implements OnInit {
  interfaceOptions: DropdownOption[] = [];
  isLoadingInterfaces = true;
  successMessage = '';

  readonly formField = {
    interface: {
       required: 'Interface is required' 
    }
  };

  readonly deleteInterfaceForm = new FormGroup({
    interface: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    })
  });

  deleteStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _interfaceService: InterfaceService
  ) {}

  ngOnInit() {
    this.loadInterfaceOptions();
  }

  private loadInterfaceOptions(): void {
    this.isLoadingInterfaces = true;
    this._interfaceService.getAllInterfaces().subscribe({
      next: interfaces => {
        this.interfaceOptions = interfaces.map(i => ({
          label: i.name,
          value: i.id
        }));
        this.isLoadingInterfaces = false;
      },
      error: err => {
        console.error(err);
        this.interfaceOptions = [];
        this.isLoadingInterfaces = false;
      }
    });
  }

  public onSubmit() {
    if (this.deleteInterfaceForm.invalid) {
      this.deleteInterfaceForm.markAllAsTouched();
      return;
    }

    const id = this.deleteInterfaceForm.controls.interface.value;
    
    if (!id || id.trim() === '') {
      this.deleteInterfaceForm.controls.interface.markAsTouched();
      return;
    }

    const dto: DeleteInterfaceModel = { interfaceId: id };
    this.deleteStatus = { loading: true };
    this.successMessage = '';

    this._interfaceService.deleteInterface(dto).subscribe({
      next: () => {
        this.deleteStatus = null;
        this.successMessage = 'Interface was deleted correctly! ✅';
        this.loadInterfaceOptions();
        this.deleteInterfaceForm.reset();
        setTimeout(() => (this.successMessage = ''), 3000);
      },
      error: err => {
        this.deleteStatus = {
          error:
            typeof err === 'string'
              ? err
              : err.message ?? 'Error desconocido'
        };
      }
    });
  }
}
