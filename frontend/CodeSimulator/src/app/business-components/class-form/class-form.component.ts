import { Component, EventEmitter, Input, Output } from "@angular/core";
import { FormComponent } from "../../components/form-elements/form/form.component";
import { CommonModule } from "@angular/common";
import { FormDropdownComponent } from "../../components/form-elements/form-dropdown/form-dropdown.component";
import { FormInputComponent } from "../../components/form-elements/form-input/form-input.component";
import { ClassDropdownComponent } from "../class-dropdown/class-dropdown.component";
import { NamespaceDropdownComponent } from "../namespace-dropdown/namespace-dropdown.component";
import DropdownOption from "../../components/dropdown/models/DropdownOption";
import { FormGroup } from "@angular/forms";
import { CreateClassModel } from "../../../backend/services/class/models/CreateClassModel";

@Component({
  selector: 'app-class-form',
  standalone: true,
  imports: [
    CommonModule,
    FormComponent,
    FormInputComponent,
    FormDropdownComponent,
    ClassDropdownComponent,
    NamespaceDropdownComponent
  ],
  templateUrl: './class-form.component.html',
})
export class ClassFormComponent {
  @Input() form!: FormGroup;
  @Input() formField!: any;
  @Input() classOptions: DropdownOption[] = [];
  @Input() namespaceOptions: DropdownOption[] = [];
  @Input() isLoadingClasses = false;
  @Input() isLoadingNamespaces = false;
  @Input() submitLabel: string = 'Save';
  @Input() successMessage: string = '';

  private _selInheritance: string | null = null;
  private _selBaseClass: string | null = null;
  private _selBaseNs: string | null = null;

  @Input()
  set selectedInheritanceType(v: string | null) {
    this._selInheritance = v;
    this.form?.get('Inheritance')?.setValue(v, { emitEvent: false });
  }
  get selectedInheritanceType() {
    return this._selInheritance;
  }

  @Input()
  set selectedBaseClassName(v: string | null) {
    this._selBaseClass = v;
    this.form?.get('BaseClassName')?.setValue(v, { emitEvent: false });
  }
  get selectedBaseClassName() {
    return this._selBaseClass;
  }

  @Input()
  set selectedBaseNamespaceName(v: string | null) {
    this._selBaseNs = v;
    this.form?.get('BaseNamespaceName')?.setValue(v, { emitEvent: false });
  }
  get selectedBaseNamespaceName() {
    return this._selBaseNs;
  }

  @Output() formSubmit = new EventEmitter<CreateClassModel>();

  readonly inheritanceOptions: DropdownOption[] = [
    { label: 'Concrete', value: 'Concrete' },
    { label: 'Abstract', value: 'Abstract' },
    { label: 'Sealed', value: 'Sealed' }
  ];
}
