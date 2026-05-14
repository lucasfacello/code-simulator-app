import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import DropdownOption from '../../../../components/dropdown/models/DropdownOption';
import { ActivatedRoute } from '@angular/router';
import { MethodService } from '../../../../../backend/services/method/method.service';
import { CreateMethodImplementationModel } from '../../../../../backend/services/method/models/CreateMethodImplementationModel';

@Component({
  selector: 'app-create-method-implementation',
  templateUrl: './create-method-implementation.component.html',
  styles: []
})
export class CreateMethodImplementationComponent implements OnInit {
  form!: FormGroup;
  classId = '';
  successMessage = '';

  readonly formField = {
    name: {
      name: 'name',
      required: 'Method name is required' 
    },
    inheritanceType: { 
      name: 'inheritanceType',
      required: 'Inheritance type is required'
    },
    returnTypeName: { 
      name: 'returnTypeName',
      required: 'Return type is required' 
    },
    access: { 
      name: 'access',
      required: 'Accessibility is required'
    },
    scope: {
      name: 'scope',
      required: 'Scope is required'
    }
  };

  inheritanceOptions: DropdownOption[] = [
    { value: 'Regular', label: 'Regular' },
    { value: 'Virtual', label: 'Virtual' },
    { value: 'Override', label: 'Override' },
    { value: 'Sealed', label: 'Sealed' },
    { value: 'Abstract', label: 'Abstract' }
  ];

  accessibilityOptions: DropdownOption[] = [
    { value: 'Public', label: 'Public' },
    { value: 'Private', label: 'Private' },
    { value: 'Protected', label: 'Protected' }
  ];

  readonly createMethodImplementationForm = new FormGroup({
    [this.formField.name.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.inheritanceType.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.returnTypeName.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.access.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.scope.name]: new FormControl<'instance' | 'static'>('instance', {
      validators: [Validators.required]
    })
  });

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  myScopeVariable: 'instance' | 'static' = 'instance';

  constructor(
    private route: ActivatedRoute,
    private methodImplementationService: MethodService
  ) {}

  ngOnInit(): void {
      this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
    });
  }

  public onSubmit(values : CreateMethodImplementationModel): void {
    if (this.createMethodImplementationForm.invalid) {
      this.createMethodImplementationForm.markAllAsTouched();
      return;
    }

    this.successMessage = '';
    this.addStatus = { loading: true };

    this.methodImplementationService.createMethodImplementation(this.classId, values)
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
