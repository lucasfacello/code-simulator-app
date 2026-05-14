import { Component } from '@angular/core';
import { GetAllMethodsImplementationsResponseModel } from '../../../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ClassService } from '../../../../../backend/services/class/class.service';
import { ActivatedRoute } from '@angular/router';
import { CreateLocalVariableModel } from '../../../../../backend/services/method/models/CreateLocalVariableModel';
import { MethodService } from '../../../../../backend/services/method/method.service';
import DropdownOption from '../../../../components/dropdown/models/DropdownOption';

@Component({
  selector: 'app-add-local-variable-form',
  templateUrl: './add-local-variable-form.component.html',
  styles: ``
})
export class AddLocalVariableFormComponent {
  methodOptions: GetAllMethodsImplementationsResponseModel[] = [];
  isLoadingOptions = false;
  classId = '';
  successMessage = '';
  classOptions: DropdownOption[] = [];
  isLoadingClasses = true;

  readonly formField = {
    methodId: { 
      name: 'methodId',
      required: 'Select method' 
    },
    name: {
      name: 'name',
      required: 'Local variable name is required'
    },
    dataTypeName: {
      name: 'dataTypeName',
      required: 'Data type is required'
    },
    instanceDataTypeName: {
      name: 'instanceDataTypeName'
    }
  };

  readonly addLocalVariableForm = new FormGroup({
    [this.formField.methodId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.name.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.dataTypeName.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.instanceDataTypeName.name]: new FormControl<string>('', {
      validators: []
    })
  });

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _classService: ClassService,
    private readonly _methodService: MethodService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
      this.loadMethods(this.classId);
    });
    this.loadClassOptions();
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

  public loadMethods(classId: string) {
    this.isLoadingOptions = true;
    this._classService.getClassMethodsImplementations(classId).subscribe({
      next: sigs => {
        this.methodOptions = sigs;
        this.isLoadingOptions = false;
      },
      error: () => {
        this.methodOptions = [];
        this.isLoadingOptions = false;
      }
    });
  }

  public onSubmit(): void {
    if (this.addLocalVariableForm.invalid) {
      this.addLocalVariableForm.markAllAsTouched();
      return;
    }

    const methodId = this.addLocalVariableForm.controls['methodId'].value!;

    const values: CreateLocalVariableModel = {
      Name: this.addLocalVariableForm.controls['name'].value!,
      DataTypeName: this.addLocalVariableForm.controls['dataTypeName'].value!,
      InstanceDataTypeName: this.addLocalVariableForm.controls['instanceDataTypeName'].value || ''
    };

    this.addStatus = { loading: true };
    this.successMessage = '';

    this._methodService.addLocalVariableToMethod(methodId, values)
    .subscribe({
      next: () => {
        this.addStatus = null;
        this.successMessage = 'Local variable added correctly! ✅';
        this.loadMethods(this.classId);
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
