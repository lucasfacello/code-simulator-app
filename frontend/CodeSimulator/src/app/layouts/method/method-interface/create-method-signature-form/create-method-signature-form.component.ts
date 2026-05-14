import { Component, model } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { MethodService } from '../../../../../backend/services/method/method.service';
import { CreateMethodSignatureModel } from '../../../../../backend/services/method/models/CreateMethodSignatureModel';

@Component({
  selector: 'app-add-method-to-interface-form',
  templateUrl: './create-method-signature-form.component.html',
  styles: ` `
})
export class CreateMethodSignatureFormComponent {
  successMessage = '';
  interfaceId = '';

  readonly formField = {
    name: {
      name: 'name',
      required: 'Method name is required'
    },
    returnTypeName: {
      name: 'returnTypeName',
      required: 'Return type is required'
    }
  };

  readonly createMethodSignatureForm = new FormGroup({
    [this.formField.name.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.returnTypeName.name]: new FormControl<string>('', {
      validators: [Validators.required]
    })
  });

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _methodService: MethodService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.route.parent!.paramMap.subscribe(params => {
       this.interfaceId = params.get('id')!;
    });
  }

  public onSubmit(values: CreateMethodSignatureModel): void {
    if (this.createMethodSignatureForm.invalid) {
      this.createMethodSignatureForm.markAllAsTouched();
      return;
    }

    this.addStatus = { loading: true };
    this.successMessage = '';

    this._methodService.createMethodSignature(this.interfaceId, values)
    .subscribe({
      next: () => {
        this.addStatus = null;
        this.successMessage = 'Method added correctly! ✅';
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
