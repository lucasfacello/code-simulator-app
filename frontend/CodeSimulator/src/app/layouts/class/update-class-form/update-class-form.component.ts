import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ClassService } from '../../../../backend/services/class/class.service';
import { NamespaceService } from '../../../../backend/services/namespace/namespace.service';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { CreateClassModel } from '../../../../backend/services/class/models/CreateClassModel';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-update-class-form',
  templateUrl: './update-class-form.component.html',
  styles: ``
})
export class UpdateClassFormComponent implements OnInit {
  classOptions: DropdownOption[] = [];
  namespaceOptions: DropdownOption[] = [];

  isLoadingClasses = true;
  isLoadingNamespaces = true;
  successMessage = '';
  private classId!: string;
  
  readonly formField = {
    name: { required: 'Class name is required' },
    inheritance: { required: 'Inheritance type is required' },
    baseclassname: { required: 'Base class is required' },
    basenamespacename: { required: 'Base namespace is required' }
  };

  updateClassForm = new FormGroup({
    Name: new FormControl('', Validators.required),
    Inheritance: new FormControl('CONCRETE', Validators.required),
    BaseClassName: new FormControl<string|null>(null),
    BaseNamespaceName: new FormControl<string|null>(null)
  });

  registerStatus: { 
    loading?: true;
    error?: string }
  | null = null;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly _classService: ClassService,
    private readonly _namespaceService: NamespaceService
  ) {}

  ngOnInit(): void {
    this.classId = this.route.snapshot.paramMap.get('id')!;

    forkJoin({
      classes: this._classService.getAllClasses(),
      namespaces: this._namespaceService.getAllNamespaces(),
      dto: this._classService.getClassById(this.classId)
    }).subscribe({
      next: ({ classes, namespaces, dto }) => {
        this.classOptions = classes.map(c => ({ label: c.name, value: c.name }));
        this.namespaceOptions = namespaces.map(n => ({ label: n.name, value: n.name }));

        this.isLoadingClasses = false;
        this.isLoadingNamespaces = false;

        this.updateClassForm.patchValue({
          Name: dto.name,
          Inheritance: dto.inheritance ?? this.updateClassForm.get('Inheritance')!.value,
          BaseClassName: dto.baseClassName,
          BaseNamespaceName: dto.baseNamespaceName
        });
      },
      error: err => {
        this.isLoadingClasses = false;
        this.isLoadingNamespaces = false;
      }
    });
  }

  onSubmit(values: CreateClassModel): void {
    if (this.updateClassForm.invalid) {
      this.updateClassForm.markAllAsTouched();
      return;
    }

    this.registerStatus = { loading: true };
    this._classService.updateClass(this.classId, values).subscribe({
      next: () => {
        this.registerStatus = null;
        this.successMessage = 'Class was updated successfully ✅';
        setTimeout(() => this.successMessage = '', 3000);
      },
      error: (error) => {
        this.registerStatus = {
          error: typeof error === 'string'
            ? error
            : error.message ?? error.mensaje ?? 'Error desconocido'
        };
      }
    });
  }
}
