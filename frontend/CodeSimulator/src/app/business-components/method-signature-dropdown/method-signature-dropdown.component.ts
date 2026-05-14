import { Component, Input, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { MethodSignatureModel } from '../../../backend/services/interface/models/MethodSignatureModel';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { FormDropdownComponent } from "../../components/form-elements/form-dropdown/form-dropdown.component";

@Component({
  selector: 'app-method-signature-dropdown',
  standalone: true,
  imports: [FormDropdownComponent],
  templateUrl: './method-signature-dropdown.component.html',
  styles: ``
})
export class MethodSignatureDropdownComponent {
  @Input() form!: FormGroup;
  @Input() name!: string;
  @Input() formField!: any;
  @Input() label: string = 'Method';
  @Input() placeholder: string = 'Select method';
  @Input() methods: MethodSignatureModel[] = [];
  @Input() valueKey: keyof MethodSignatureModel = 'id';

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

  private formatSignature(m: MethodSignatureModel): string {
    const args = m.parameters
      .map(p => `${p.dataTypeName} ${p.name}`)
      .join(', ');
    return `${m.name}(${args})`;
  }
}
