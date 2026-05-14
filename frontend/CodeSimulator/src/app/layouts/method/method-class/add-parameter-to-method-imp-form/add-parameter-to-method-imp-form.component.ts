import { Component } from '@angular/core';
import { GetAllMethodsImplementationsResponseModel } from '../../../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ClassService } from '../../../../../backend/services/class/class.service';

@Component({
  selector: 'app-add-parameter-form',
  templateUrl: './add-parameter-to-method-imp-form.component.html',
  styles: ``,
})
export class AddParameterToMethodImpFormComponent {
  methodOptions: GetAllMethodsImplementationsResponseModel[] = [];
  isLoadingOptions = false;
  classId = '';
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
    private readonly _classService: ClassService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
      this.loadMethods(this.classId);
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
}