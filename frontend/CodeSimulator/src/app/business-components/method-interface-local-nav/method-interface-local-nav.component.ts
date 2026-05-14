import { Component } from '@angular/core';
import { LocalNavComponent } from "../../components/local-nav/local-nav.component";
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-method-interface-local-nav',
  standalone: true,
  imports: [LocalNavComponent],
  templateUrl: './method-interface-local-nav.component.html',
  styles: ``
})
export class MethodInterfaceLocalNavComponent {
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
      title: 'Add Parameter',
      action: () => this._router.navigate(
        ['parameter'],
        { relativeTo: this._route }
      )
    },
    {      
      title: 'View Methods',
      action: () => this._router.navigate(
        ['view'],
        { relativeTo: this._route }
      )
    }
  ];
}
