import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ExecuteMethodRoutingModule } from './execute-method-routing.module';
import { ExecuteMethodFormComponent } from './execute-method-form/execute-method-form.component';
import { FormComponent } from "../../components/form-elements/form/form.component";
import { ClassDropdownComponent } from "../../business-components/class-dropdown/class-dropdown.component";
import { MethodImplementationDropdownComponent } from "../../business-components/method-implementation-dropdown/method-implementation-dropdown.component";
import { FormDropdownComponent } from "../../components/form-elements/form-dropdown/form-dropdown.component";
import { DropdownReflectionComponent } from "../../components/dropdown-reflection/dropdown-reflection.component";
import { FormDropdownReflectionComponent } from "../../components/form-elements/form-dropdown-reflection/form-dropdown-reflection.component";
import { ParameterStepperComponent } from "../../business-components/parameter-stepper/parameter-stepper.component";


@NgModule({
  declarations: [
    ExecuteMethodFormComponent
  ],
  imports: [
    CommonModule,
    ExecuteMethodRoutingModule,
    FormComponent,
    ClassDropdownComponent,
    MethodImplementationDropdownComponent,
    FormDropdownComponent,
    DropdownReflectionComponent,
    FormDropdownReflectionComponent,
    ParameterStepperComponent
]
})
export class ExecuteMethodModule { }
