import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CreateInterfaceFormComponent } from './create-interface-form/create-interface-form.component';
import { InterfaceLayoutComponent } from './interface-layout/interface-layout.component';
import { DeleteInterfaceFormComponent } from './delete-interface-form/delete-interface-form.component';
import { AddMethodInterfaceFormComponent } from './add-method-interface-form/add-method-interface-form.component';
import { ShowInterfacesComponent } from './show-interfaces/show-interfaces.component';

const routes: Routes = [
  { 
    path: '',
    component: InterfaceLayoutComponent,
    children: [
      { path: '', redirectTo: 'create', pathMatch: 'full' },
      { path: 'create', component: CreateInterfaceFormComponent },
      { path: 'delete', component: DeleteInterfaceFormComponent },
      { path: 'add-method', component: AddMethodInterfaceFormComponent },
      { path: 'table', component: ShowInterfacesComponent }
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class InterfaceRoutingModule { }
