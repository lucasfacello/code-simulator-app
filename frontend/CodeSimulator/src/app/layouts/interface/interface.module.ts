import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InterfaceRoutingModule } from './interface-routing.module';
import { CreateInterfaceFormComponent } from './create-interface-form/create-interface-form.component';
import { FormComponent } from "../../components/form-elements/form/form.component";
import { FormInputComponent } from '../../components/form-elements/form-input/form-input.component';
import { NamespaceDropdownComponent } from '../../business-components/namespace-dropdown/namespace-dropdown.component';
import { ReactiveFormsModule } from '@angular/forms';
import { InterfaceLayoutComponent } from './interface-layout/interface-layout.component';
import { InterfaceLocalNavComponent } from "../../business-components/interface-local-nav/interface-local-nav.component";
import { DeleteInterfaceFormComponent } from './delete-interface-form/delete-interface-form.component';
import { InterfaceDropdownComponent } from "../../business-components/interface-dropdown/interface-dropdown.component";
import { AddMethodInterfaceFormComponent } from './add-method-interface-form/add-method-interface-form.component';
import { ShowInterfacesComponent } from './show-interfaces/show-interfaces.component';
import { InterfacesTableComponent } from "../../business-components/interfaces-table/interfaces-table.component";
import { MethodSignatureListComponent } from "../../business-components/method-signature-list/method-signature-list.component";

@NgModule({
  declarations: [
    CreateInterfaceFormComponent,
    InterfaceLayoutComponent,
    DeleteInterfaceFormComponent,
    AddMethodInterfaceFormComponent,
    ShowInterfacesComponent
  ],
  imports: [
    CommonModule,
    InterfaceRoutingModule,
    FormComponent,
    FormInputComponent,
    NamespaceDropdownComponent,
    ReactiveFormsModule,
    InterfaceLocalNavComponent,
    InterfaceDropdownComponent,
    InterfacesTableComponent,
    MethodSignatureListComponent
  ]
})
export class InterfaceModule { }
