import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { CheckboxComponent } from '../../components/checkbox/checkbox.component';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-scope-checkbox',
  standalone: true,
  imports: [CheckboxComponent],
  templateUrl: './scope-checkbox.component.html',
  styles: [`
    :host {
      display: block;
      margin-top: 1.5rem;
    }
    .checkbox-group {
      display: inline-flex;
      flex-direction: row;
      align-items: center;
      gap: 7.50rem;
      margin-bottom: 0rem;
    }`
  ]
})
export class ScopeCheckboxComponent implements OnInit {
  @Input() selectedType: 'instance' | 'static' = 'instance';
  @Input({ required: true }) form!: FormGroup;
  @Input({ required: true }) name!: string;
  @Input({ required: true }) formField!: any;

  @Output() selectedTypeChange = new EventEmitter<'instance' | 'static'>();

  ngOnInit(): void {
    this.selectedTypeChange.emit(this.selectedType);
  }

  onTypeChange(type: 'instance' | 'static', checked: boolean): void {
    if (checked && this.selectedType !== type) {
      this.selectedType = type;
      this.selectedTypeChange.emit(this.selectedType);
    }
  }
}
