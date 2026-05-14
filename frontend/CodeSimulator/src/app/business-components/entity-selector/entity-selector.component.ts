import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { CommonModule } from '@angular/common';
import { FormGroup, FormControl, Validators } from '@angular/forms';
import { FormDropdownComponent } from '../../components/form-elements/form-dropdown/form-dropdown.component';

@Component({
  selector: 'app-entity-selector',
  standalone: true,
  imports: [
    CommonModule,
    FormDropdownComponent,
  ],
  templateUrl: './entity-selector.component.html',
  styles: [`
    :host {
      display: block;
      width: 100%;
    }

    .entity-wrapper {
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
    }
  `]
})
export class EntitySelectorComponent implements OnInit {
  @Input() title = '';
  @Input() options : DropdownOption[] = [];
  @Input() buttonLabel = 'Load';

  @Output() loadEntity = new EventEmitter<string>();
  @Output() selectionChange = new EventEmitter<string>();

  form = new FormGroup({
    selectedId: new FormControl<string|null>(null, {
      nonNullable: true,
      validators: [ Validators.required ]
    })
  });

  formField = {
    selectedId: {
      required: `${this.title || 'Selection'} is required`
    }
  };

  ngOnInit() {
    this.formField.selectedId.required = `${this.title || 'Selection'} is required`;

    this.form.get('selectedId')!.valueChanges.subscribe(id => {
      if (id) {
        this.selectionChange.emit(id);
      }
    });
  }

  get selectedIdValue(): string|null {
    return this.form.get('selectedId')!.value;
  }
  set selectedIdValue(v: string|null) {
    this.form.get('selectedId')!.setValue(v);
  }

  onSelect() {
    if (this.form.valid) {
      this.loadEntity.emit(this.selectedIdValue!);
    } else {
      this.form.get('selectedId')!.markAsTouched();
    }
  }
}
