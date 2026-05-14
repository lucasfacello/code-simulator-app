import { Component } from '@angular/core';
import { MethodSignatureModel } from '../../../../../backend/services/interface/models/MethodSignatureModel';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { InterfaceService } from '../../../../../backend/services/interface/interface.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-add-parameter-to-method-sig',
  templateUrl: './add-parameter-to-method-sig-form.component.html',
  styles: ``
})
export class AddParameterToMethodSigFormComponent {
  methodOptions: MethodSignatureModel[] = [];
  isLoadingOptions = false;
  interfaceId = '';
  successMessage = '';

  readonly formField = {
    methodId: { 
      name: 'methodId',
      required: 'Select method' 
    },
  };

  readonly methodIdForm = new FormGroup({
    [this.formField.methodId.name]: new FormControl<string>('', {
      validators: [Validators.required]
    })
  });

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _interfaceService: InterfaceService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.interfaceId = params.get('id')!;
      this.loadMethods(this.interfaceId);
    });
  }

  public loadMethods(interfaceId: string) {
    this.isLoadingOptions = true;
    this._interfaceService.getMethodsSignatures(interfaceId).subscribe({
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
}
