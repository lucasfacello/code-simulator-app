import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { AttributeService } from '../../../../../backend/services/attribute/attribute.service';
import { CreateAttributeModel } from '../../../../../backend/services/attribute/models/CreateAttributeModel';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-create-attribute-form',
  templateUrl: './create-attribute-form.component.html',
  styles: ``
})
export class CreateAttributeComponent {
  classId = '';
  successMessage = '';

  form = new FormGroup({
    Name: new FormControl('', Validators.required),
    DataTypeName: new FormControl('', Validators.required),
    Access: new FormControl('', Validators.required),
    Scope: new FormControl<'instance'|'static'>('instance', Validators.required),
    InstanceDataTypeName: new FormControl(''),
  });

  formField = {
    Name: { 
      required: 'Name is required' 
    },
    DataTypeName: { 
      required: 'Data type is required' 
    },
    Access: { 
      required: 'Access is required' 
    },
    Scope: { 
      required: 'Scope is required' 
    },
    InstanceDataTypeName: { }
  };

  addStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private _attributeService: AttributeService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
      this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
    });
  }

  public onSubmit(values : CreateAttributeModel): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.successMessage = '';
    this.addStatus = { loading: true };

    this._attributeService.createAttribute(this.classId, values)
    .subscribe({
      next: () => {
        this.addStatus = null;
        this.successMessage = 'Attribute added correctly! ✅';

        setTimeout(() => (this.successMessage = ''), 3000);
        this.form.reset();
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