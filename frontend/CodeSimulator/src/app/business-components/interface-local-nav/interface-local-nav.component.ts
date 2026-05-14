import { Component } from '@angular/core';
import { LocalNavComponent } from "../../components/local-nav/local-nav.component";
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-interface-local-nav',
  standalone: true,
  imports: [LocalNavComponent],
  templateUrl: './interface-local-nav.component.html',
  styles: ``
})
export class InterfaceLocalNavComponent {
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
      title: 'Add Method',
      action: () => this._router.navigate(
        ['add-method'],
        { relativeTo: this._route }
      )
    },
    {
      title: 'Table',
      action: () => this._router.navigate(
        ['table'],
        { relativeTo: this._route }
      )
    }
  ];
}
