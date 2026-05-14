import { Component, OnInit } from '@angular/core';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ClassService } from '../../../../backend/services/class/class.service';

@Component({
  selector: 'app-delete-class-form',
  templateUrl: './delete-class-form.component.html',
  styles: ``
})
export class DeleteClassFormComponent implements OnInit {
  classOptions: DropdownOption[] = [];
  isLoadingClasses = true;
  successMessage = '';

  readonly formField = {
    class: {
       required: 'Class is required' 
    }
  };

  readonly deleteClassForm = new FormGroup({
    class: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.required]
    })
  });

  deleteStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _router: Router,
    private readonly _classService: ClassService
  ){}

  ngOnInit() {
    this.loadClassOptions();
  }

  private loadClassOptions(): void {
    this.isLoadingClasses = true;
    this._classService.getAllClasses().subscribe({
      next: classes => {
        this.classOptions = classes.map(c => ({
          label: c.name,
          value: c.id
        }));
        this.isLoadingClasses = false;
      },
      error: err => {
        console.error(err);
        this.classOptions = [];
        this.isLoadingClasses = false;
      }
    });
  }

  public onSubmit(): void {
    if (this.deleteClassForm.invalid){
      this.deleteClassForm.markAllAsTouched();
      return;
    }

    const id = this.deleteClassForm.controls.class.value;
  
    if (!id || id.trim() === '') {
      this.deleteClassForm.controls.class.markAsTouched();
      return;
    }

    this.deleteStatus = { loading: true };
    this._classService.deleteClass(id).subscribe({
      next: () => {
        this.deleteStatus = null;
        this.successMessage = 'Class deleted successfully! ✅';
        this.deleteClassForm.reset();
      },
      error: err => {
        this.deleteStatus = {
          error:
            typeof err === 'string'
              ? err
              : err.message ?? 'Error desconocido'
        };
      }
    });
  }
}
