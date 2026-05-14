import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AttributeRoutingModule } from './attribute-routing.module';
import { AttributeLayoutComponent } from './attribute-layout/attribute-layout.component';
import { EntitySelectorComponent } from '../../business-components/entity-selector/entity-selector.component';
import { ManageAttributeLayoutComponent } from './manage-attribute/manage-attribute-layout/manage-attribute-layout.component';
import { AttributeLocalNavComponent } from '../../business-components/attribute-local-nav/attribute-local-nav.component';
import { AttributeFormComponent } from '../../business-components/attribute-form/attribute-form.component';
import { CreateAttributeComponent } from './manage-attribute/create-attribute-form/create-attribute-form.component';
import { UpdateAttributeFormComponent } from './manage-attribute/update-attribute-form/update-attribute-form.component';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormDropdownComponent } from '../../components/form-elements/form-dropdown/form-dropdown.component';
import { DeleteAttributeFormComponent } from './manage-attribute/delete-attribute-form/delete-attribute-form.component';
import { ShowAttributesComponent } from './manage-attribute/show-attributes/show-attributes.component';
import { AttributeTableComponent } from "../../business-components/attribute-table/attribute-table.component";

@NgModule({
  declarations: [
    AttributeLayoutComponent,
    ManageAttributeLayoutComponent,
    CreateAttributeComponent,
    UpdateAttributeFormComponent,
    DeleteAttributeFormComponent,
    ShowAttributesComponent
  ],
  imports: [
    CommonModule,
    AttributeRoutingModule,
    EntitySelectorComponent,
    AttributeLocalNavComponent,
    AttributeFormComponent,
    FormComponent,
    FormDropdownComponent,
    AttributeTableComponent
  ]
})
export class AttributeModule { }
