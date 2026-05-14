import { Component } from '@angular/core';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { InterfaceService } from '../../../../backend/services/interface/interface.service';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { MethodSignatureModel } from '../../../../backend/services/interface/models/MethodSignatureModel';
import { CreateMethodSignatureModel } from '../../../../backend/services/method/models/CreateMethodSignatureModel';
import { MethodService } from '../../../../backend/services/method/method.service';

@Component({
  selector: 'app-add-method-interface-form',
  templateUrl: './add-method-interface-form.component.html',
  styles: ``,
})
export class AddMethodInterfaceFormComponent {
  interfaceOptions: DropdownOption[] = [];
  isLoadingInterfaces = true;
  methodSignatures: MethodSignatureModel[] = [];
  isLoadingSignatures = false;
  successMessage = '';

  readonly formField = {
    interfaceId: {
       required: 'Interface is required' 
    },
    MethodName: {
      required: 'Method name is required'
    },
    ReturnType: {
      required: 'Return type is required'
    }
  };

  readonly addMethodInterfaceForm = new FormGroup({
    interfaceId: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    }),
    MethodName: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    }),
    ReturnType: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    })
  });

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _interfaceService: InterfaceService,
    private readonly _methodService: MethodService
  ) {}

  ngOnInit() {
    this.loadInterfaceOptions();

    this.addMethodInterfaceForm.controls.interfaceId.valueChanges
      .subscribe(id => {
        if (id) {
          this.refreshSignatures(id);
        } else {
          this.methodSignatures = [];
        }
      });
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

  private refreshSignatures(interfaceId: string) {
    this.isLoadingSignatures = true;
    this._interfaceService.getMethodsSignatures(interfaceId).subscribe({
      next: sigs => {
        this.methodSignatures = sigs;
        this.isLoadingSignatures = false;
      },
      error: () => {
        this.methodSignatures = [];
        this.isLoadingSignatures = false;
      }
    });
  }

  public onSubmit(): void {
    if (this.addMethodInterfaceForm.invalid) {
      this.addMethodInterfaceForm.markAllAsTouched();
      return;
    }

    const id = this.addMethodInterfaceForm.controls.interfaceId.value;
    
    if (!id || id.trim() === '') {
      this.addMethodInterfaceForm.controls.interfaceId.markAsTouched();
      return;
    }

    const { MethodName, ReturnType } =
      this.addMethodInterfaceForm.getRawValue();

    const values: CreateMethodSignatureModel = {
      Name: MethodName,
      ReturnTypeName: ReturnType
    };

    this.addStatus = { loading: true };
    this.successMessage = '';

    this._methodService.createMethodSignature(id, values).subscribe({
      next: () => {
        this.addStatus = null;
        this.successMessage = 'Method added correctly! ✅';
        this.refreshSignatures(id);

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
