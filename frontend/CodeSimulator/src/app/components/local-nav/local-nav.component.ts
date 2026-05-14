import { Component, Input } from '@angular/core';
import { LocalNavButtonComponent } from './local-nav-button/local-nav-button.component';
import { NgFor } from '@angular/common';

@Component({
  selector: 'app-local-nav',
  standalone: true,
  imports: [LocalNavButtonComponent, NgFor],
  templateUrl: './local-nav.component.html',
})
export class LocalNavComponent {
  @Input() buttons: { title: string; action: () => void }[] = [];
}
