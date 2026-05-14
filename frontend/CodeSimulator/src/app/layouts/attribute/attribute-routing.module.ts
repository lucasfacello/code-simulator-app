import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AttributeLayoutComponent } from './attribute-layout/attribute-layout.component';
import { ManageAttributeLayoutComponent } from './manage-attribute/manage-attribute-layout/manage-attribute-layout.component';
import { CreateAttributeComponent } from './manage-attribute/create-attribute-form/create-attribute-form.component';
import { UpdateAttributeFormComponent } from './manage-attribute/update-attribute-form/update-attribute-form.component';
import { DeleteAttributeFormComponent } from './manage-attribute/delete-attribute-form/delete-attribute-form.component';
import { ShowAttributesComponent } from './manage-attribute/show-attributes/show-attributes.component';

const routes: Routes = [
  {
    path: '',
    component: AttributeLayoutComponent,
    children: [
      {
        path: ':id', component: ManageAttributeLayoutComponent,
        children: [
          { 
            path: 'create',
            component: CreateAttributeComponent
          },
          { 
            path: 'update',
            component: UpdateAttributeFormComponent
          },
          { 
            path: 'delete',
            component: DeleteAttributeFormComponent
          },
          { 
            path: 'table',
            component: ShowAttributesComponent
          }
        ]
      },
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AttributeRoutingModule { }
