import { Component } from '@angular/core';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { ClassService } from '../../../../backend/services/class/class.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-class-to-update-selector',
  templateUrl: './class-to-update-selector.component.html',
  styles: [`
    :host {
      display: block;
      padding: 1rem;
      box-sizing: border-box;
    }

    .update-selector-wrapper {
      max-width: 400px;
      margin: 1rem auto 0;
      width: 100%;
      text-align: center;
    }

    .selector-title {
      margin-bottom: 1rem;
    }

    .full-width {
      width: 100%;
    }
  `]
})
export class ClassToUpdateSelectorComponent {
  
classOptions: DropdownOption[] = [];

  constructor(
    private readonly classService: ClassService,
    private readonly router: Router,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.classService.getAllClasses().subscribe(list =>
      this.classOptions = list.map(c => ({ label: c.name, value: c.id }))
    );
  }

  onSelect(id: string) {
    this.router.navigate([id], { relativeTo: this.route });
  }
}
