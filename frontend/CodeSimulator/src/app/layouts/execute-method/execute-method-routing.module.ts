import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ExecuteMethodFormComponent } from './execute-method-form/execute-method-form.component';

const routes: Routes = [
  { path: '', component: ExecuteMethodFormComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ExecuteMethodRoutingModule { }
