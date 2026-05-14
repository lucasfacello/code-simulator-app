import { Component, ContentChild, Input, TemplateRef } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-list',
  standalone: true,
  imports: [ CommonModule ],
  templateUrl: './list.component.html',
  styles: ``
})
export class ListComponent<T> {
  @Input() items: T[] = [];
  @ContentChild(TemplateRef) itemTpl!: TemplateRef<any>;
}
