import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InterfaceResponseModel } from '../../../backend/services/interface/models/InterfaceResponseModel';
import { InterfaceService } from '../../../backend/services/interface/interface.service';
import { TableComponent } from "../../components/table/table.component";

@Component({
  selector: 'app-interfaces-table',
  standalone: true,
  imports: [CommonModule, TableComponent],
  templateUrl: './interfaces-table.component.html',
  styles: ``
})
export class InterfacesTableComponent implements OnInit {
  interfaces: InterfaceResponseModel[] = [];

  tableHeaders: string[] = ['Nombre', 'Namespace Base'];
  tableColumns: string[] = ['name', 'baseNamespaceName'];

  constructor(
    private readonly _interfaceService: InterfaceService
  ) {}

  ngOnInit(): void {
    this._loadInterfaces();
  }

  private _loadInterfaces(): void {
    this._interfaceService.getAllInterfaces().subscribe({
      next: (data) => this.interfaces = data,
      error: (err)    => console.error('Error loading interfaces', err)
    });
  }
}
