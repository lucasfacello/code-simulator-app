import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormGroup } from '@angular/forms';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { FormDropdownComponent } from "../../components/form-elements/form-dropdown/form-dropdown.component";

@Component({
  selector: 'app-interface-dropdown',
  standalone: true,
  imports: [FormDropdownComponent],
  templateUrl: './interface-dropdown.component.html',
  styles: ``
})
export class InterfaceDropdownComponent {
    @Input({ required: true }) name!: string;
    @Input({ required: true }) form!: FormGroup;
    @Input({ required: true }) formField!: any;
    @Input({ required: true }) value: string | null = null;
    @Input({ required: true }) interfaceNames!: DropdownOption[];
  
    @Output() valueChange = new EventEmitter<string | null>();
  
     public onChange(event: any): void {
      const newValue = event.target.value === 'null' ? null : event.target.value;
      this.valueChange.emit(newValue);
    
      this.form.get(this.name)?.setValue(newValue);
    }
    
    public onValueChange(newValue: string | null) {
      this.valueChange.emit(newValue);
      this.form.get(this.name)?.setValue(newValue);
    }
}
