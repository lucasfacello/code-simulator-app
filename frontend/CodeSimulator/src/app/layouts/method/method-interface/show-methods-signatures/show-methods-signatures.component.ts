import { Component } from '@angular/core';
import { MethodSignatureModel } from '../../../../../backend/services/interface/models/MethodSignatureModel';
import { InterfaceService } from '../../../../../backend/services/interface/interface.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-show-methods-signatures',
  templateUrl: './show-methods-signatures.component.html',
  styles: ``
})
export class ShowMethodsSignaturesComponent {
  methodSignatures: MethodSignatureModel[] = [];
  isLoadingSignatures = false;
  interfaceId = '';

  constructor(
    private readonly _interfaceService: InterfaceService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.interfaceId = params.get('id')!;
    });
    this.loadSignatures(this.interfaceId);
  }

  private loadSignatures(interfaceId: string) {
    this.isLoadingSignatures = true;
    this._interfaceService.getMethodsSignatures(interfaceId).subscribe({
      next: sigs => {
        this.methodSignatures = sigs;
        this.isLoadingSignatures = false;
      },
      error: () => {
        this.methodSignatures = [];
        this.isLoadingSignatures = false;
      }
    });
  }
}
