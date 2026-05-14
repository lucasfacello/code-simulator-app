import { Component, OnInit } from '@angular/core';
import DropdownOption from '../../../../components/dropdown/models/DropdownOption';
import { MethodService } from '../../../../../backend/services/method/method.service';
import { ClassService } from '../../../../../backend/services/class/class.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-delete-method-class-form',
  templateUrl: './delete-method-class-form.component.html',
  styles: ``
})
export class DeleteMethodClassFormComponent implements OnInit {
  methodOptions: DropdownOption[] = [];
  isLoadingOptions = true;
  classId = '';
  successMessage = '';
  
  deleteStatus: { 
    loading?: boolean; 
    error?: string 
  } | null = null;

  constructor(
    private readonly _methodService: MethodService,
    private readonly _classService: ClassService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
    this.classId = params.get('id')!;
    });
    this.loadMethods();
  }

  private loadMethods() {
    this.isLoadingOptions = true;
    this._classService.getClassMethodsImplementations(this.classId)
    .subscribe({
      next: methods => {
        this.methodOptions = methods.map(m => ({
          label: m.name,
          value: m.methodSignatureId,
        }));
        this.isLoadingOptions = false;
      },
      error: () => {
        this.methodOptions = [];
        this.isLoadingOptions = false;
      }
    });
  }

  onDelete(methodId: string) {
    this.deleteStatus = { loading: true };

    this._methodService.deleteMethod(methodId)
    .subscribe({
      next: () => {
        this.deleteStatus = null;
        this.successMessage = 'Method deleted successfully ✅';
        this.loadMethods();
        setTimeout(() => (this.successMessage = ''), 3000);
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
