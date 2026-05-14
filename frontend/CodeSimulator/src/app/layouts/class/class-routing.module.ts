import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CreateClassFormComponent } from './create-class-form/create-class-form.component';
import { ClassLayoutComponent } from './classes-layout/class-layout.component';
import { UpdateClassFormComponent } from './update-class-form/update-class-form.component';
import { ClassToUpdateSelectorComponent } from './class-to-update-selector/class-to-update-selector.component';
import { DeleteClassFormComponent } from './delete-class-form/delete-class-form.component';
import { ShowClassesComponent } from './show-classes/show-classes.component';
import { InheritInterfaceFormComponent } from './inherit-interface-form/inherit-interface-form.component';

const routes: Routes = [
  {
    path: '',
    component: ClassLayoutComponent,
    children: [
      { path: '', redirectTo: 'create', pathMatch: 'full' },
      { path: 'create', component: CreateClassFormComponent },
      {
        path: 'update',
        children: [
          { path: '', component: ClassToUpdateSelectorComponent },
          { path: ':id', component: UpdateClassFormComponent },
        ]
      },
      { path: 'delete', component: DeleteClassFormComponent },
      { path: 'inherit-interface', component: InheritInterfaceFormComponent },
      { path: 'table', component: ShowClassesComponent }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ClassRoutingModule { }
