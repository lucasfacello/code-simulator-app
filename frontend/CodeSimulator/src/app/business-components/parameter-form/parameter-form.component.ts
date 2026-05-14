import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { FormComponent } from "../../components/form-elements/form/form.component";
import { FormInputComponent } from "../../components/form-elements/form-input/form-input.component";
import { MethodService } from '../../../backend/services/method/method.service';
import { CreateParameterModel } from '../../../backend/services/method/models/CreateParameterModel';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-parameter-form',
  standalone: true,
  imports: [FormComponent, FormInputComponent, CommonModule],
  templateUrl: './parameter-form.component.html',
  styles: ``
})
export class ParameterFormComponent {
  @Input() methodSignatureId!: string;
  @Input() submitLabel!: string;
  @Output() parameterAdded = new EventEmitter<void>();

  successMessage = '';

  readonly formField = {
    name: {
      name: 'name',
      required: 'Parameter name is required'
    },
    dataTypeName: {
      name: 'dataTypeName',
      required: 'Data type is required'
    }
  };

  readonly createParameterForm = new FormGroup({
    [this.formField.name.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.dataTypeName.name]: new FormControl<string>('', {
      validators: [Validators.required]
    })
  });

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _methodService: MethodService,
  ) {}

  public onSubmit(values: CreateParameterModel): void {
    if (this.createParameterForm.invalid) {
      this.createParameterForm.markAllAsTouched();
      return;
    }

    this.addStatus = { loading: true };
    this.successMessage = '';

    this._methodService.addParameterToMethod(this.methodSignatureId, values)
    .subscribe({
      next: () => {
        this.addStatus = null;
        this.successMessage = 'Parameter added correctly! ✅';
        this.parameterAdded.emit();
        setTimeout(() => (this.successMessage = ''), 3000);
      },
      error: err => {
        this.addStatus = {
          error:
            typeof err === 'string'
              ? err
              : err.message ?? 'Error desconocido'
        };
      }
    });
  }
}
