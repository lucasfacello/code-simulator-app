import { Component } from '@angular/core';
import { GetAllAttributesResponseModel } from '../../../backend/services/class/models/GetAllAttributesResponseModel';
import { ClassService } from '../../../backend/services/class/class.service';
import { ActivatedRoute } from '@angular/router';
import { TableComponent } from '../../components/table/table.component';

@Component({
  selector: 'app-attribute-table',
  standalone: true,
  imports: [TableComponent],
  templateUrl: './attribute-table.component.html',
  styles: ``
})
export class AttributeTableComponent {
  attributes: GetAllAttributesResponseModel[] = [];
  tableItems: any[] = [];
  classId = '';

  tableHeaders: string[] = [
    'Name',
    'Data Type',
    'Accessibility',
    'Scope'
  ];

  tableColumns: string[] = [
    'name',
    'dataTypeName',
    'access',
    'scope'
  ];

  constructor(
    private  classService: ClassService,
    private  route: ActivatedRoute) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
      this._loadAttributes();
    });
  }

  private _loadAttributes(): void {
    this.classService.getAllClassAttributes(this.classId).subscribe({
      next: data => {
        this.tableItems = data.map(attr => ({
          name: attr.name,
          dataTypeName: attr.dataTypeName,
          access: attr.access,
          scope: attr.scope
        }));
      },
      error: err => console.error('Error loading attributes', err)
    });
  }
}
