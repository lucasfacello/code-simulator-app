import { Component, OnInit } from '@angular/core';
import DropdownOption from '../../../../components/dropdown/models/DropdownOption';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { AttributeService } from '../../../../../backend/services/attribute/attribute.service';
import { ClassService } from '../../../../../backend/services/class/class.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-delete-attribute-form',
  templateUrl: './delete-attribute-form.component.html',
  styles: ``
})
export class DeleteAttributeFormComponent implements OnInit {
  attributeOptions: DropdownOption[] = [];
  isLoadingInterfaces = true;
  private classId = '';
  successMessage = '';

  deleteAttributeForm = new FormGroup({
    attributeId: new FormControl('', [Validators.required])
  });

  dropdownFormField = {
    attributeId: { 
      required: 'You must select an attribute'
    }
  };

  deleteStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly attributeService: AttributeService,
    private readonly classService: ClassService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
    this.classId = params.get('id')!;
    this.loadAttributes();
    });
  }

  private loadAttributes(): void {
    this.classService.getAllClassAttributes(this.classId)
    .subscribe(list => {
      this.attributeOptions = list.map(a => ({
        value: a.id,
        label: a.name
      }));
    });
  }

  public onSubmit(): void {
    if (this.deleteAttributeForm.invalid) {
      this.deleteAttributeForm.markAllAsTouched();
      return;
    }

    const id = this.deleteAttributeForm.value.attributeId;
    
    if (!id || id.trim() === '') {
      this.deleteAttributeForm.controls.attributeId.markAsTouched();
      return;
    }

    this.deleteStatus = { loading: true };
    this.successMessage = '';

    this.attributeService.deleteAttribute(id).subscribe({
      next: () => {
        this.deleteStatus = null;
        this.successMessage = 'Attribute was deleted correctly! ✅';
        this.loadAttributes();
        this.deleteAttributeForm.reset();
        setTimeout(() => (this.successMessage = ''), 3000);
      },
      error: err => {
        this.deleteStatus = {
          error:
            typeof err === 'string'
              ? err
              : err.message ?? 'Error desconocido'
        };
      }
    });
  }
}
