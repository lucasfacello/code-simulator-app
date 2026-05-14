import { Component, OnInit } from '@angular/core';
import DropdownOption from '../../../../components/dropdown/models/DropdownOption';
import { InterfaceService } from '../../../../../backend/services/interface/interface.service';
import { ActivatedRoute } from '@angular/router';
import { MethodService } from '../../../../../backend/services/method/method.service';

@Component({
  selector: 'app-delete-method-interface-form',
  templateUrl: './delete-method-interface-form.component.html',
  styles: ``
})
export class DeleteInterfaceMethodFormComponent implements OnInit {
  methodOptions: DropdownOption[] = [];
  isLoadingOptions = true;
  interfaceId = '';
  successMessage = '';

  deleteStatus: { 
    loading?: boolean;
    error?: string 
  } | null = null;

  constructor(
    private readonly _methodService: MethodService,
    private readonly _interfaceService: InterfaceService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
    this.interfaceId = params.get('id')!;
    });
    this.loadMethods();
  }

  private loadMethods() {
    this.isLoadingOptions = true;
    this._interfaceService.getMethodsSignatures(this.interfaceId)
      .subscribe({
        next: methods => {
          this.methodOptions = methods.map(m => ({
            label: m.name,
            value: m.id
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
