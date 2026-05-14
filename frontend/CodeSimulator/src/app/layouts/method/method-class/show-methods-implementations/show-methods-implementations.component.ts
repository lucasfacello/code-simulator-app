import { Component } from '@angular/core';
import { GetAllMethodsImplementationsResponseModel } from '../../../../../backend/services/class/models/GetAllMethodsImplementationsResponseModel';
import { ClassService } from '../../../../../backend/services/class/class.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-show-methods-implementations',
  templateUrl: './show-methods-implementations.component.html',
  styles: ``
})
export class ShowMethodsImplementationsComponent {
  methodImplementations: GetAllMethodsImplementationsResponseModel[] = [];
  isLoadingImplementations = false;
  classId = '';

  constructor(
    private readonly _classService: ClassService,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.parent!.paramMap.subscribe(params => {
      this.classId = params.get('id')!;
    });
    this.loadSignatures(this.classId);
  }

  private loadSignatures(classId: string) {
    this.isLoadingImplementations = true;
    this._classService.getClassMethodsImplementations(classId)
    .subscribe({
      next: sigs => {
        this.methodImplementations = sigs;
        this.isLoadingImplementations = false;
      },
      error: () => {
        this.methodImplementations = [];
        this.isLoadingImplementations = false;
      }
    });
  }
}
