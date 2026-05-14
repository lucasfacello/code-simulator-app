import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { ReactiveFormsModule, FormArray, FormControl } from '@angular/forms';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { GetAllMethodsImplementationsResponseModel } from '../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';

@Component({
  selector: 'app-parameter-stepper',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './parameter-stepper.component.html',
  styles: ``
})
export class ParameterStepperComponent {
  @Input() parameters: GetAllMethodsImplementationsResponseModel['parameters'] = [];
  @Input() classOptions: DropdownOption[] = [];
  @Input() formArray!: FormArray;    

  currentIndex = 0;

  get currentParameter() {
    return this.parameters[this.currentIndex];
  }

  get currentControl(): FormControl<string|null> {
    return this.formArray.at(this.currentIndex) as FormControl<string|null>;
  }

  prev() { 
    if (this.currentIndex > 0) this.currentIndex--; 
  }

  next() { 
    if (this.currentIndex < this.parameters.length - 1) this.currentIndex++; 
  }
}
