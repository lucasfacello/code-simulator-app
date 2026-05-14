import { Component, OnInit } from '@angular/core';
import { FormGroup, FormControl, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { AttributeService } from '../../../../../backend/services/attribute/attribute.service';
import { CreateAttributeModel } from '../../../../../backend/services/attribute/models/CreateAttributeModel';
import DropdownOption from '../../../../components/dropdown/models/DropdownOption';
import { ClassService } from '../../../../../backend/services/class/class.service';

@Component({
  selector: 'app-update-attribute-form',
  templateUrl: './update-attribute-form.component.html',
  styles: []
})
export class UpdateAttributeFormComponent implements OnInit {
  private classId = '';

  attributes: DropdownOption[] = [];

  dropdownForm = new FormGroup({
    attributeId: new FormControl('', Validators.required)
  });
  dropdownFormField = {
    attributeId: { 
      required: 'You must select an attribute'
    }
  };

  form = new FormGroup({
    Name: new FormControl('', Validators.required),
    DataTypeName: new FormControl('', Validators.required),
    Access: new FormControl('', Validators.required),
    Scope: new FormControl<'instance'|'static'>('instance', Validators.required),
    InstanceDataTypeName: new FormControl('')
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
    InstanceDataTypeName: {}
  };

  submitLabel = 'Update';
  successMessage = '';

  updateStatus: { 
    loading?: true; 
    error?: string 
  } | null = null;

  constructor(
    private attributeService: AttributeService,
    private classService: ClassService,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
      this.loadAttributes();
    });

    this.dropdownForm.get('attributeId')!.valueChanges.subscribe(attrId => {
      if (attrId) {
        this.attributeService
          .getAttributeById(attrId)
          .subscribe(attr => {
            const normalizedScope: 'instance' | 'static' =
              attr.scope.toLowerCase() === 'static' ? 'static' : 'instance';

            this.form.patchValue({
              Name:         attr.name,
              DataTypeName: attr.dataTypeName,
              Access:       attr.access,
              Scope:        normalizedScope,
              InstanceDataTypeName: attr.instanceDataTypeName || ''
            });

            this.successMessage = '';
            this.updateStatus   = null;
          });
      } else {
        this.form.reset({ Scope: 'instance' });
      }
    });
  }

  private loadAttributes(): void {
    this.classService.getAllClassAttributes(this.classId)
    .subscribe(list => {
      this.attributes = list.map(a => ({
        value: a.id,
        label: a.name
      }));
    });
  }

  onSubmit(model: CreateAttributeModel): void {
    if (this.form.invalid || this.dropdownForm.invalid) {
      this.form.markAllAsTouched();
      this.dropdownForm.markAllAsTouched();
      return;
    }

    const attrId = this.dropdownForm.value.attributeId!;
    this.successMessage = '';
    this.updateStatus = { loading: true };

    this.attributeService
      .updateAttribute(attrId, model)
      .subscribe({
        next: () => {
          this.updateStatus = null;
          this.successMessage = 'Attribute updated successfully! ✅';
          this.loadAttributes();
        },
        error: err => {
          this.updateStatus = {
            error:
              typeof err === 'string'
                ? err
                : err.message ?? 'Unknown error'
          };
        }
      });
  }
}
