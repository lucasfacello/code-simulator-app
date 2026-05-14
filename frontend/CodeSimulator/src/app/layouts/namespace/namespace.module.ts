import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NamespaceRoutingModule } from './namespace-routing.module';
import { CreateNamespaceFormComponent } from './create-namespace-form/create-namespace-form.component';
import { ReactiveFormsModule } from '@angular/forms';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormInputComponent } from '../../components/form-elements/form-input/form-input.component';
import { NamespaceDropdownComponent } from '../../business-components/namespace-dropdown/namespace-dropdown.component';
import { ShowNamespacesComponent } from './show-namespaces/show-namespaces.component';
import { NamespaceLayoutComponent } from './namespace-layout/namespace-layout.component';
import { NamespaceLocalNavComponent } from "../../business-components/namespace-local-nav/namespace-local-nav.component";
import { TableComponent } from "../../components/table/table.component";


@NgModule({
  declarations: [
    CreateNamespaceFormComponent,
    ShowNamespacesComponent,
    NamespaceLayoutComponent
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NamespaceRoutingModule,
    FormComponent,
    FormInputComponent,
    NamespaceDropdownComponent,
    NamespaceLocalNavComponent,
    TableComponent
  ]
})
export class NamespaceModule { }
