import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormInputComponent } from '../../components/form-elements/form-input/form-input.component';
import { FormDropdownComponent } from '../../components/form-elements/form-dropdown/form-dropdown.component';
import { ScopeCheckboxComponent } from '../scope-checkbox/scope-checkbox.component';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { FormGroup } from '@angular/forms';
import { CreateAttributeModel } from '../../../backend/services/attribute/models/CreateAttributeModel';
import { ClassDropdownComponent } from "../class-dropdown/class-dropdown.component";
import { ClassService } from '../../../backend/services/class/class.service';
import { GetClassesResponseModel } from '../../../backend/services/class/models/GetClassesResponseModel';

@Component({
  selector: 'app-attribute-form',
  standalone: true,
  imports: [
    CommonModule,
    FormComponent,
    FormInputComponent,
    FormDropdownComponent,
    ScopeCheckboxComponent,
    ClassDropdownComponent
  ],
  templateUrl: './attribute-form.component.html'
})
export class AttributeFormComponent {
  @Input() form!: FormGroup;
  @Input() formField!: any;
  @Input() submitLabel: string = 'Save';
  @Input() successMessage: string = '';

  @Output() formSubmit = new EventEmitter<CreateAttributeModel>();

  constructor(
    private readonly classService: ClassService
  ) {}

  classOptions: DropdownOption[] = []
  classes: GetClassesResponseModel[] = [];
  isLoadingClasses = true;

  readonly accessOptions: DropdownOption[] = [
    { label: 'Public', value: 'Public'    },
    { label: 'Private', value: 'Private'   },
    { label: 'Protected', value: 'Protected' }
  ];

  onScopeChange(type: 'instance' | 'static') {
    this.form.get('Scope')!.setValue(type);
  }

  ngOnInit(){
    this.loadClassOptions();
  }

  private loadClassOptions(): void {
    this.isLoadingClasses = true;

    this.classService.getAllClasses().subscribe({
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
}
