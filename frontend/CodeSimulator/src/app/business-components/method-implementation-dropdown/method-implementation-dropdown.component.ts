import { Component, Input, OnInit, SimpleChanges } from '@angular/core';
import { FormDropdownComponent } from "../../components/form-elements/form-dropdown/form-dropdown.component";
import { FormGroup } from '@angular/forms';
import { MethodSignatureModel } from '../../../backend/services/interface/models/MethodSignatureModel';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { GetAllMethodsImplementationsResponseModel } from '../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';

@Component({
  selector: 'app-method-implementation-dropdown',
  standalone: true,
  imports: [FormDropdownComponent],
  templateUrl: './method-implementation-dropdown.component.html',
  styles: ``
})
export class MethodImplementationDropdownComponent implements OnInit {
  @Input() form!: FormGroup;
  @Input() name!: string;
  @Input() formField!: any;
  @Input() label: string = 'Method';
  @Input() placeholder: string = 'Select method';
  @Input() methods: GetAllMethodsImplementationsResponseModel[] = [];
  @Input() valueKey: keyof GetAllMethodsImplementationsResponseModel = 'methodImplementationId';

  options: DropdownOption[] = [];

  ngOnInit() {
    this.updateOptions();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['methods'] || changes['valueKey']) {
      this.updateOptions();
    }
  }

  private updateOptions() {
    this.options = this.methods.map(m => ({
      value: String(m[this.valueKey]),
      label: this.formatSignature(m)
    }));
  }

  private formatSignature(m: GetAllMethodsImplementationsResponseModel): string {
    const args = m.parameters
      .map(p => `${p.dataTypeName} ${p.name}`)
      .join(', ');
    return `${m.name}(${args})`;
  }
}
