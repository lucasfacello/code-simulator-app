import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MethodRoutingModule } from './method-routing.module';
import { MethodLayoutComponent } from './method-layout/method-layout.component';
import { ClassOrInterfaceSelectorComponent } from "../../business-components/class-or-interface-selector/class-or-interface-selector.component";
import { MethodInterfaceLayoutComponent } from './method-interface/method-interface-layout/method-interface-layout.component';
import { MethodInterfaceLocalNavComponent } from "../../business-components/method-interface-local-nav/method-interface-local-nav.component";
import { FormComponent } from "../../components/form-elements/form/form.component";
import { FormInputComponent } from "../../components/form-elements/form-input/form-input.component";
import { CreateMethodSignatureFormComponent } from './method-interface/create-method-signature-form/create-method-signature-form.component';
import { MethodClassLayoutComponent } from './method-class/method-class-layout/method-class-layout.component';
import { MethodClassLocalNavComponent } from "../../business-components/method-class-local-nav/method-class-local-nav.component";
import { CreateMethodImplementationComponent } from './method-class/create-method-implementation/create-method-implementation.component';
import { ScopeCheckboxComponent } from "../../business-components/scope-checkbox/scope-checkbox.component";
import { FormDropdownComponent } from '../../components/form-elements/form-dropdown/form-dropdown.component';
import { DeleteMethodFormComponent } from '../../business-components/delete-method-form/delete-method-form.component';
import { DeleteInterfaceMethodFormComponent } from './method-interface/delete-method-interface-form/delete-method-interface-form.component';
import { DeleteMethodClassFormComponent } from './method-class/delete-method-class-form/delete-method-class-form.component';
import { ShowMethodsSignaturesComponent } from './method-interface/show-methods-signatures/show-methods-signatures.component';
import { MethodSignatureListComponent } from "../../business-components/method-signature-list/method-signature-list.component";
import { ShowMethodsImplementationsComponent } from './method-class/show-methods-implementations/show-methods-implementations.component';
import { MethodImplementationListComponent } from "../../business-components/method-implementation-list/method-implementation-list.component";
import { AssociateMethodFormComponent } from './method-class/associate-method-form/associate-method-form.component';
import { MethodImplementationDropdownComponent } from "../../business-components/method-implementation-dropdown/method-implementation-dropdown.component";
import { ClassDropdownComponent } from "../../business-components/class-dropdown/class-dropdown.component";
import { AddParameterToMethodImpFormComponent } from './method-class/add-parameter-to-method-imp-form/add-parameter-to-method-imp-form.component';
import { ParameterFormComponent } from "../../business-components/parameter-form/parameter-form.component";
import { AddParameterToMethodSigFormComponent } from './method-interface/add-parameter-to-method-sig-form/add-parameter-to-method-sig-form.component';
import { MethodSignatureDropdownComponent } from "../../business-components/method-signature-dropdown/method-signature-dropdown.component";
import { AddLocalVariableFormComponent } from './method-class/add-local-variable-form/add-local-variable-form.component';


@NgModule({
  declarations: [
    MethodLayoutComponent,
    MethodInterfaceLayoutComponent,
    CreateMethodSignatureFormComponent,
    MethodClassLayoutComponent,
    DeleteInterfaceMethodFormComponent,
    DeleteMethodClassFormComponent,
    CreateMethodImplementationComponent,
    ShowMethodsSignaturesComponent,
    ShowMethodsImplementationsComponent,
    AssociateMethodFormComponent,
    AddParameterToMethodImpFormComponent,
    AddParameterToMethodSigFormComponent,
    AddLocalVariableFormComponent
  ],
  imports: [
    CommonModule,
    MethodRoutingModule,
    ClassOrInterfaceSelectorComponent,
    MethodInterfaceLocalNavComponent,
    FormComponent,
    FormInputComponent,
    MethodClassLocalNavComponent,
    FormDropdownComponent,
    ScopeCheckboxComponent,
    DeleteMethodFormComponent,
    MethodSignatureListComponent,
    MethodImplementationListComponent,
    MethodImplementationDropdownComponent,
    ClassDropdownComponent,
    ParameterFormComponent,
    MethodSignatureDropdownComponent
]
})
export class MethodModule { }
