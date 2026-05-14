import { Component } from '@angular/core';
import NamespaceNameResponseModel from '../../../../backend/services/namespace/models/NamespaceNameResponseModel';
import { NamespaceService } from '../../../../backend/services/namespace/namespace.service';

@Component({
  selector: 'app-show-namespaces',
  templateUrl: './show-namespaces.component.html',
  styles: ``
})
export class ShowNamespacesComponent {
  namespaces: NamespaceNameResponseModel[] = [];

  tableHeaders: string[] = ['Name', 'Namespace Base'];
  tableColumns: string[] = ['name', 'baseNamespaceName'];

  constructor(
    private readonly _namespaceService: NamespaceService
  ) {}

  ngOnInit(): void {
    this._loadNamespaces();
  }

  private _loadNamespaces() {
    this._namespaceService.getAllNamespaces().subscribe({
      next: (data) => this.namespaces = data,
      error: (err)    => console.error('Error loading namespaces', err)
    });
  }
}
