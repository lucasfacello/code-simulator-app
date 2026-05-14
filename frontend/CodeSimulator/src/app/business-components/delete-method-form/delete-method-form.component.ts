import { Component, Input, Output, EventEmitter } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { NgIf } from '@angular/common';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormDropdownComponent } from '../../components/form-elements/form-dropdown/form-dropdown.component';

@Component({
  selector: 'app-delete-method-form',
  standalone: true,
  templateUrl: './delete-method-form.component.html',
  styles: [``],
  imports: [NgIf, FormComponent, FormDropdownComponent],
})
export class DeleteMethodFormComponent {
  @Input() methodOptions: DropdownOption[] = [];
  @Input() isLoadingOptions = false;
  @Input() deleteStatus: { loading?: boolean; error?: string } | null = null;
  @Output() delete = new EventEmitter<string>();

  readonly formField = {
    method: { required: 'Method is required' }
  };
  readonly deleteMethodForm = new FormGroup({
    method: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    })
  });

  onSubmit(): void {
    if (this.deleteMethodForm.invalid) {
      this.deleteMethodForm.markAllAsTouched();
      return;
    }

    const id = this.deleteMethodForm.controls.method.value;
    this.delete.emit(id);
  }
}
