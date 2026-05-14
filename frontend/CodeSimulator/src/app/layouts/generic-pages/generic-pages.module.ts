import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GenericPagesRoutingModule } from './generic-pages-routing.module';
import { WelcomeComponent } from './welcome/welcome.component';
import { PageNotFoundComponent } from './page-not-found/page-not-found.component';


@NgModule({
  declarations: [WelcomeComponent, PageNotFoundComponent,],
  imports: [CommonModule, GenericPagesRoutingModule]
})

export class GenericPagesModule { }
