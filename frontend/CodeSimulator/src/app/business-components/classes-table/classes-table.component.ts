import { Component, OnInit } from '@angular/core';
import { ClassService } from '../../../backend/services/class/class.service';
import { GetClassesResponseModel } from '../../../backend/services/class/models/GetClassesResponseModel';
import { TableComponent } from '../../components/table/table.component';

@Component({
  selector: 'app-classes-table',
  standalone:true,
  imports: [TableComponent],
  templateUrl: './classes-table.component.html',
  styles: ``
})
export class ClassesTableComponent implements OnInit {
  classes: GetClassesResponseModel[] = [];
  tableItems: any[] = [];

  tableHeaders: string[] = [
    'Name',
    'Inheritance Type',
    'Base Class',
    'Base Namespace'
  ];

  tableColumns: string[] = [
    'name',
    'inheritance',
    'baseClassName',
    'baseNamespaceName'
  ];

  constructor(
    private readonly _classService: ClassService
  ) {}

  ngOnInit(): void {
    this._loadClasses();
  }

  private _loadClasses(): void {
    this._classService.getAllClasses().subscribe({
      next: data => {
        this.tableItems = data.map(c => ({
          name: c.name,
          inheritance: c.inheritance,
          baseNamespaceName: c.baseNamespaceName ?? '-',
          baseClassName: c.baseClassName ?? '-',
        }));
      },
      error: err => console.error('Error loading classes', err)
    });
  }
}
