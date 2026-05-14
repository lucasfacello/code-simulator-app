import { Component, Input } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { InputComponent } from '../../input/input.component';
import { NgIf, NgStyle } from '@angular/common';

@Component({
  selector: 'app-form-input',
  standalone: true,
  imports: [ReactiveFormsModule, InputComponent, NgIf, NgStyle],
  templateUrl: './form-input.component.html',
  styles: ``
})
export class FormInputComponent {
  @Input() type: "text" = "text";
  @Input() label: string | null = null;
  @Input() placeholder: string | null = null;
  @Input({ required: true }) name!: string;
  @Input({ required: true }) form!: FormGroup;
  @Input({ required: true }) formField!: any;

  get error() {
    const control = this.form.get(this.name)!;

    if (!control.errors || !control.touched) {
      return null;
    }

    const errorKey = Object.keys(control.errors)[0];

    return this.formField[this.name]?.[errorKey];
  }

  get value() {
    return this.form.get(this.name)!.value;
  }

  set value(value: string) {
    this.form.get(this.name)!.setValue(value);
  }

  onTouched() {
    this.form.get(this.name)?.markAsTouched();
  }
}
