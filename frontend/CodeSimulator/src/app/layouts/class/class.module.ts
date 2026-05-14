import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';

import { CreateClassFormComponent } from './create-class-form/create-class-form.component';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormInputComponent } from '../../components/form-elements/form-input/form-input.component';
import { FormDropdownComponent } from '../../components/form-elements/form-dropdown/form-dropdown.component';
import { ClassDropdownComponent } from '../../business-components/class-dropdown/class-dropdown.component';
import { NamespaceDropdownComponent } from '../../business-components/namespace-dropdown/namespace-dropdown.component';
import { ClassRoutingModule } from './class-routing.module';
import { ClassLayoutComponent } from './classes-layout/class-layout.component';
import { ClassFormComponent } from '../../business-components/class-form/class-form.component';
import { UpdateClassFormComponent } from './update-class-form/update-class-form.component';
import { ClassToUpdateSelectorComponent } from './class-to-update-selector/class-to-update-selector.component';
import { EntitySelectorComponent } from '../../business-components/entity-selector/entity-selector.component';
import { ClassLocalNavComponent } from '../../business-components/class-local-nav/class-local-nav.component';
import { DeleteClassFormComponent } from './delete-class-form/delete-class-form.component';
import { ShowClassesComponent } from './show-classes/show-classes.component';
import { ClassesTableComponent } from "../../business-components/classes-table/classes-table.component";
import { InheritInterfaceFormComponent } from './inherit-interface-form/inherit-interface-form.component';
import { InterfaceDropdownComponent } from '../../business-components/interface-dropdown/interface-dropdown.component';


@NgModule({
  declarations: [    
    CreateClassFormComponent,
    UpdateClassFormComponent,
    ClassLayoutComponent,
    ClassToUpdateSelectorComponent,
    DeleteClassFormComponent,
    ShowClassesComponent,
    InheritInterfaceFormComponent,
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ClassRoutingModule,
    FormComponent,
    FormInputComponent,
    FormDropdownComponent,
    NamespaceDropdownComponent,
    EntitySelectorComponent,
    ClassDropdownComponent,
    ClassFormComponent,
    ClassLocalNavComponent,
    ClassesTableComponent,
    InterfaceDropdownComponent
]
})
export class ClassModule { }
