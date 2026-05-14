import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { LocalNavComponent } from "../../components/local-nav/local-nav.component";

@Component({
  selector: 'app-namespace-local-nav',
  standalone: true,
  imports: [LocalNavComponent],
  templateUrl: './namespace-local-nav.component.html',
  styles: ``
})
export class NamespaceLocalNavComponent {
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
      title: 'Table',
      action: () => this._router.navigate(
        ['table'],
        { relativeTo: this._route }
      )
    }
  ];
}
