import { Component, OnInit } from '@angular/core';
import { DropdownComponent } from '../../../components/dropdown/dropdown.component';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { ClassService } from '../../../../backend/services/class/class.service';
import { InterfaceService } from '../../../../backend/services/interface/interface.service';
import { Router } from '@angular/router';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { InheritInterfaceModel } from '../../../../backend/services/class/models/InheritInterfaceModel';

@Component({
  selector: 'app-inherit-interface-form',
  templateUrl: './inherit-interface-form.component.html',
  styles: ``
})
export class InheritInterfaceFormComponent implements OnInit {
  classOptions: DropdownOption[] = [];
  interfaceOptions: DropdownOption[] = [];
  isLoadingClasses = true;
  isLoadingInterfaces = true;
  classId = '';
  successMessage = '';

  updateStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  readonly formField = {
    class: {
      required: 'Class is required'
    },
    interface: {
      required: 'Interface is required'
    }
  };

  readonly InheritInterfaceForm = new FormGroup({
    class: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    }),
    interface: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    })
  });

  constructor(
    private readonly _classService: ClassService,
    private readonly _interfaceService: InterfaceService,
    private readonly _router: Router
  ) {}

  ngOnInit() {
    this.loadClassOptions();
    this.loadInterfaceOptions();
  }

  private loadInterfaceOptions(): void {
    this.isLoadingInterfaces = true;
    this._interfaceService.getAllInterfaces().subscribe({
      next: interfaces => {
        this.interfaceOptions = interfaces.map(i => ({
          label: i.name,
          value: i.name
        }));
        this.isLoadingInterfaces = false;
      },
      error: err => {
        console.error(err);
        this.interfaceOptions = [];
        this.isLoadingInterfaces = false;
      }
    });
  }

  private loadClassOptions(): void {
    this.isLoadingClasses = true;

    this._classService.getAllClasses().subscribe({
      next: (classes) => {
        this.classOptions = classes.map(c => ({
          label: c.name,
          value: c.id
        }));
        this.isLoadingClasses = false;
      },
      error: (error) => {
        console.error('Error loading classes:', error);
        this.classOptions = [];
        this.isLoadingClasses = false;
      }
    });
  }

  public onSubmit(): void {
    if (this.InheritInterfaceForm.invalid) return;

    this.updateStatus = { loading: true };

    const classId = this.InheritInterfaceForm.controls['class'].value!;
    const interfaceName = this.InheritInterfaceForm.controls['interface'].value!;

    const dto: InheritInterfaceModel = {
      InterfaceName: interfaceName
    };

    this._classService.inheritInterface(classId, dto)
    .subscribe({
      next: () => {
        this.updateStatus = null;
        this.successMessage = 'Interface inherited successfully! ✅';
        setTimeout(() => (this.successMessage = ''), 3000);
      },
     error: err => {
        this.updateStatus = {
          error:
            typeof err === 'string'
              ? err
              : err.message ?? 'Error desconocido'
        };
      }
   });
  }
}
