import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PageNotFoundComponent } from './layouts/generic-pages/page-not-found/page-not-found.component';

const routes: Routes = [
  {
    path: '',
    loadChildren: () =>
      import('./layouts/generic-pages/generic-pages.module').then(m => m.GenericPagesModule)
  },
  {
    path: 'namespaces',
    loadChildren: () =>
      import('./layouts/namespace/namespace.module').then(m => m.NamespaceModule)
  },
  {
    path: 'interfaces',
    loadChildren: () =>
      import('./layouts/interface/interface.module').then(m => m.InterfaceModule)
  },
  {
    path: 'classes',
    loadChildren: () =>
      import('./layouts/class/class.module').then(m => m.ClassModule)
  },
  {
    path: 'attributes',
    loadChildren: () =>
      import('./layouts/attribute/attribute.module').then(m => m.AttributeModule)
  },
  {
    path: 'methods',
    loadChildren: () =>
      import('./layouts/method/method.module').then(m => m.MethodModule)
  },
  {
    path: 'execute',
    loadChildren: () =>
      import('./layouts/execute-method/execute-method.module').then(m => m.ExecuteMethodModule)
  },
  {
    path: '**',
    component: PageNotFoundComponent,
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
