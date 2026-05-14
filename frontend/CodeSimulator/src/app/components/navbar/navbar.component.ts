import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { NavbarButtonComponent } from './navbar-button/navbar-button.component';
import { NgFor } from '@angular/common';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [NavbarButtonComponent, NgFor],
  templateUrl: './navbar.component.html',
  styleUrls: []
})
export class NavbarComponent {
  title = 'CodeSimulator';

  buttons = [
    {title: 'Namespaces', action: () => this._router.navigate(['/namespaces']) },
    { title: 'Classes', action: () => this._router.navigate(['/classes']) },
    {title: 'Attributes', action: () => this._router.navigate(['/attributes']) },
    { title: 'Interfaces', action: () => this._router.navigate(['/interfaces']) },
    { title: 'Methods', action: () => this._router.navigate(['/methods']) },
    { title: 'Execute', action: () => this._router.navigate(['/execute']) },
  ];

  constructor(private readonly _router: Router) {}
}
