import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormDropdownComponent } from '../../components/form-elements/form-dropdown/form-dropdown.component';
import { FormGroup } from '@angular/forms';
import DropdownOption from '../../components/dropdown/models/DropdownOption';

@Component({
  selector: 'app-namespace-dropdown',
  standalone: true,
  imports: [FormDropdownComponent],
  templateUrl: './namespace-dropdown.component.html',
  styles: ``
})
export class NamespaceDropdownComponent {
  @Input({ required: true }) name!: string;
  @Input({ required: true }) form!: FormGroup;
  @Input({ required: true }) formField!: any;
  @Input({ required: true }) namespaceNames!: DropdownOption[];
}
