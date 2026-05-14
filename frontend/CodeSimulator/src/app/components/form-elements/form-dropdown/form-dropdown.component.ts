import { Component, EventEmitter, Input, Output } from '@angular/core';
import DropdownOption from '../../dropdown/models/DropdownOption';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { DropdownComponent } from '../../dropdown/dropdown.component';
import { NgIf, NgStyle } from '@angular/common';

@Component({
  selector: 'app-form-dropdown',
  standalone: true,
  imports: [DropdownComponent, NgIf, NgStyle],
  templateUrl: './form-dropdown.component.html',
  styles: ``
})
export class FormDropdownComponent {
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
