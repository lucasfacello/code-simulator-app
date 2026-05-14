import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ListComponent } from '../../components/list/list.component';
import { MethodSignatureModel } from '../../../backend/services/interface/models/MethodSignatureModel';

@Component({
  selector: 'app-method-signature-list',
  standalone: true,
  imports: [ CommonModule, ListComponent ],
  templateUrl: './method-signature-list.component.html',
})
export class MethodSignatureListComponent {
  @Input() signatures: MethodSignatureModel[] = [];

  formatSignature(sig: MethodSignatureModel): string {
    const args = sig.parameters
      .map(p => `${p.dataTypeName} ${p.name}`)
      .join(', ');
    return `${sig.returnTypeName} ${sig.name}(${args})`;
  }
}
