import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CreateNamespaceFormComponent } from './create-namespace-form/create-namespace-form.component';
import { NamespaceLayoutComponent } from './namespace-layout/namespace-layout.component';
import { ShowNamespacesComponent } from './show-namespaces/show-namespaces.component';

const routes: Routes = [
  { 
    path: '',
      component: NamespaceLayoutComponent,
      children: [
        { path: '', redirectTo: 'create', pathMatch: 'full' },
        { path: 'create', component: CreateNamespaceFormComponent },
        { path: 'table', component: ShowNamespacesComponent },
      ]
    }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class NamespaceRoutingModule {}