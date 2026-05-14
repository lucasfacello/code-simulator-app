import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MethodLayoutComponent } from './method-layout/method-layout.component';
import { MethodInterfaceLayoutComponent } from './method-interface/method-interface-layout/method-interface-layout.component';
import { CreateMethodSignatureFormComponent } from './method-interface/create-method-signature-form/create-method-signature-form.component';
import { MethodClassLayoutComponent } from './method-class/method-class-layout/method-class-layout.component';
import { CreateMethodImplementationComponent } from './method-class/create-method-implementation/create-method-implementation.component';
import { DeleteInterfaceMethodFormComponent } from './method-interface/delete-method-interface-form/delete-method-interface-form.component';
import { DeleteMethodClassFormComponent } from './method-class/delete-method-class-form/delete-method-class-form.component';
import { ShowMethodsSignaturesComponent } from './method-interface/show-methods-signatures/show-methods-signatures.component';
import { ShowMethodsImplementationsComponent } from './method-class/show-methods-implementations/show-methods-implementations.component';
import { AssociateMethodFormComponent } from './method-class/associate-method-form/associate-method-form.component';
import { AddParameterToMethodImpFormComponent } from './method-class/add-parameter-to-method-imp-form/add-parameter-to-method-imp-form.component';
import { AddParameterToMethodSigFormComponent } from './method-interface/add-parameter-to-method-sig-form/add-parameter-to-method-sig-form.component';
import { AddLocalVariableFormComponent } from './method-class/add-local-variable-form/add-local-variable-form.component';

const routes: Routes = [
  { 
    path: '',
    component: MethodLayoutComponent,
    children: [
      { 
        path: 'interfaces/:id', component: MethodInterfaceLayoutComponent,
        children: [
           { path: 'create', component: CreateMethodSignatureFormComponent },
           { path: 'delete', component: DeleteInterfaceMethodFormComponent },
           { path: 'parameter', component: AddParameterToMethodSigFormComponent },
           { path: 'view', component: ShowMethodsSignaturesComponent }
        ]
      },
      { 
        path: 'classes/:id', component: MethodClassLayoutComponent,
        children: [
          { path: 'create', component: CreateMethodImplementationComponent },
          { path: 'delete', component: DeleteMethodClassFormComponent },
          { path: 'associate', component: AssociateMethodFormComponent },
          { path: 'parameter', component: AddParameterToMethodImpFormComponent },
          { path: 'local-variable', component: AddLocalVariableFormComponent },
          { path: 'view', component: ShowMethodsImplementationsComponent },
        ]
      },
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class MethodRoutingModule { }
