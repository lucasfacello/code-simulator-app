import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { LocalNavComponent } from '../../components/local-nav/local-nav.component';

@Component({
  selector: 'app-method-class-local-nav',
  standalone: true,
  imports: [LocalNavComponent],
  templateUrl: './method-class-local-nav.component.html',
  styles: ``
})
export class MethodClassLocalNavComponent {
  constructor(
    private readonly _router: Router,
    private readonly _route: ActivatedRoute
  ) {}  
    readonly buttons = [
    { 
      title: 'Create', 
      action: () => this._router.navigate(
        ['create'],
        { relativeTo: this._route }
      )
    },
    {
      title: 'Delete',
      action: () => this._router.navigate(
        ['delete'],
        { relativeTo: this._route }
      )
    },
    {
      title: 'Associate',
      action: () => this._router.navigate(
        ['associate'],
        { relativeTo: this._route }
      )
    },
    {
      title: 'Add Parameter',
      action: () => this._router.navigate(
        ['parameter'],
        { relativeTo: this._route }
      )
    },
    {
      title: 'Add Local Variable',
      action: () => this._router.navigate(
        ['local-variable'],
        { relativeTo: this._route }
      )
    },
    {
      title: 'View',
      action: () => this._router.navigate(
        ['view'],
        { relativeTo: this._route }
      )
    }
  ];
}
