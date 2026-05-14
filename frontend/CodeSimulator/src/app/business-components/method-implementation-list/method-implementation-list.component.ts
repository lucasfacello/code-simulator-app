import { Component, Input } from '@angular/core';
import { GetAllMethodsImplementationsResponseModel } from '../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';
import { ListComponent } from "../../components/list/list.component";
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-method-implementation-list',
  standalone: true,
  imports: [CommonModule, ListComponent],
  templateUrl: './method-implementation-list.component.html',
  styles: ``
})
export class MethodImplementationListComponent {
  @Input() signatures: GetAllMethodsImplementationsResponseModel[] = [];

  formatSignature(sig: GetAllMethodsImplementationsResponseModel): string {
    const args = sig.parameters
      .map(p => `${p.dataTypeName} ${p.name}`)
      .join(', ');

    const accessMap: Record<string,string> = {
      Public: 'public',
      Protected: 'protected',
      Private: 'private'
    };

    const inheritanceMap: Record<string,string> = {
      Regular: '',
      Virtual: 'virtual',
      Override: 'override',
      Sealed: 'sealed override',
      Abstract: 'abstract'
    };

    const keywords: string[] = [];

    keywords.push(accessMap[sig.access] || '');

    if (sig.scope === 'Static') {
      keywords.push('static');
    }

    const inhKeyword = inheritanceMap[sig.inheritanceType];
    if (inhKeyword) {
      keywords.push(inhKeyword);
    }

    const prefix = keywords.filter(k => k).join(' ');
    return `${prefix} ${sig.returnTypeName} ${sig.name}(${args})`.trim();
  }
}
