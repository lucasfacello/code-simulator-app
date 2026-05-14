import { Component } from '@angular/core';
import { GetAllMethodsImplementationsResponseModel } from '../../../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';
import { MethodService } from '../../../../../backend/services/method/method.service';
import { ClassService } from '../../../../../backend/services/class/class.service';
import { ActivatedRoute } from '@angular/router';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import DropdownOption from '../../../../components/dropdown/models/DropdownOption';
import { AssociateMethodModel } from '../../../../../backend/services/method/models/AssociateMethodModel';

@Component({
  selector: 'app-associate-method-form',
  templateUrl: './associate-method-form.component.html',
  styles: ``
})
export class AssociateMethodFormComponent {
  methodImplementations: GetAllMethodsImplementationsResponseModel[] = [];
  childMethodImplementations: GetAllMethodsImplementationsResponseModel[] = [];
  classes: DropdownOption[] = [];
  isLoadingImplementations = false;
  isLoadingTargetImplementations = false;
  isLoadingClasses = false;
  classId = '';
  successMessage = '';

  readonly formField = {
    parentMethodId: { 
      name: 'parentMethodId',
      required: 'Select method' 
    },
    classId: { 
      name: 'classId',
      required: 'Select class' 
    },
    methodToInvokeId: { 
      name: 'methodToInvokeId',
      required: 'Select method to invoke'
    },
  };

  readonly associateMethodForm = new FormGroup({
    [this.formField.parentMethodId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.classId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    }),
    [this.formField.methodToInvokeId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    })
  });

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _methodService: MethodService,
    private readonly _classService: ClassService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
      this.loadMethodsImplementations(this.classId);
    });

    this.loadClasses();

    this.associateMethodForm
    .get('classId')!
    .valueChanges
    .subscribe(classId => {
      if (classId) {
        this.loadTargetMethods(classId);
      } else {
        this.childMethodImplementations = [];
        this.associateMethodForm.get('methodToInvokeId')!.reset();
      }
    });
  }

  private loadTargetMethods(classId: string) {
    this.isLoadingTargetImplementations = true;
    this._classService.getClassMethodsImplementations(classId).subscribe({
      next: sigs => {
        this.childMethodImplementations = sigs,
        this.isLoadingTargetImplementations = false;
      },
      error: () => {
        this.childMethodImplementations = [],
        this.isLoadingTargetImplementations = false;
      }
    });
  }

  private loadMethodsImplementations(classId: string) {
    this.isLoadingImplementations = true;
    this._classService.getClassMethodsImplementations(classId).subscribe({
      next: sigs => {
        this.methodImplementations = sigs;
        this.isLoadingImplementations = false;
      },
      error: () => {
        this.methodImplementations = [];
        this.isLoadingImplementations = false;
      }
    });
  }

  private loadClasses(){
    this._classService.getAllClasses().subscribe(
      models => {
        this.classes = models.map(m => ({
          value: m.id,
          label: m.name
        }));
      }
    );
  }

  public onSubmit(): void {
    if (this.associateMethodForm.invalid) {
      this.associateMethodForm.markAllAsTouched();
      return;
    }

    const parentMethodId = this.associateMethodForm.controls['parentMethodId'].value!;

    const credentials: AssociateMethodModel = {
      MethodToInvokeId: this.associateMethodForm.controls['methodToInvokeId'].value!
    };

    this.addStatus = { loading: true };
    this.successMessage = '';

    this._methodService.associateMethod(parentMethodId, credentials)
    .subscribe({
      next: () => {
        this.addStatus = null;
        this.successMessage = 'Method Associated correctly! ✅';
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
