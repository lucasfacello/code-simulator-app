import { Component, Input } from '@angular/core';
import { FormGroup, FormControl } from '@angular/forms';
import DropdownOption from '../../dropdown/models/DropdownOption';
import { NgIf, NgStyle } from '@angular/common';
import { DropdownReflectionComponent } from "../../dropdown-reflection/dropdown-reflection.component";

@Component({
  selector: 'app-form-dropdown-reflection',
  standalone: true,
  imports: [NgIf, NgStyle, DropdownReflectionComponent],
  templateUrl: './form-dropdown-reflection.component.html',
  styles: ``
})
export class FormDropdownReflectionComponent {
  @Input() label = '';
  @Input() placeholder = 'Select option';
  @Input() emptyMessage = 'No options available';
  @Input() options: DropdownOption[] = [];

  @Input({ required: true }) form!: FormGroup;
  @Input({ required: true }) name!: string;
  @Input({ required: true }) formField!: any;

  get control(): FormControl {
    return this.form.get(this.name) as FormControl;
  }

  get error(): string | null {
    const c = this.control;

    if (!c.touched || !c.errors){
      return null;
    } 

    const key = Object.keys(c.errors!)[0];

    return this.formField[this.name][key];
  }

  onValueChange(v: string | null) {
    this.control.setValue(v);
  }
}
