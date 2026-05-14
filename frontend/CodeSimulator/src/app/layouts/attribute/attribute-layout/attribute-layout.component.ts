import { Component } from '@angular/core';
import DropdownOption from '../../../components/dropdown/models/DropdownOption';
import { ClassService } from '../../../../backend/services/class/class.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-attribute-layout',
  templateUrl: './attribute-layout.component.html',
  styles: `
      .selector-wrapper {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 0.75rem;
      max-width: 300px;
      margin: 0 auto;
    }`
})
export class AttributeLayoutComponent {
  
  classOptions: DropdownOption[] = [];

constructor(
    private readonly classService: ClassService,
    private readonly router: Router,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.classService.getAllClasses().subscribe(models => {
      this.classOptions = models.map(m => ({
        value: m.id,
        label: m.name
      }));
    });
  }

  onLoadClass(classId: string)  {
    this.router.navigate([ classId ], { relativeTo: this.route });
  }

  onClassSelectionChange() {
    this.router.navigate(['/attributes']);
  }
}