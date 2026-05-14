import { Component } from '@angular/core';
import DropdownOption from '../../components/dropdown/models/DropdownOption';
import { ClassService } from '../../../backend/services/class/class.service';
import { InterfaceService } from '../../../backend/services/interface/interface.service';
import { CheckboxComponent } from "../../components/checkbox/checkbox.component";
import { EntitySelectorComponent } from "../entity-selector/entity-selector.component";
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-class-or-interface-selector',
  standalone: true,
  imports: [CheckboxComponent, EntitySelectorComponent],
  templateUrl: './class-or-interface-selector.component.html',
  styles: [` 
    .selector-wrapper {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 0.75rem;
      max-width: 300px;
      margin: 0 auto;
    }
    .checkbox-group {
      display: inline-flex;
      flex-direction: row;
      align-items: center;
      gap: 7.50rem;
      margin-bottom: 0rem;
    }
  `]
})
export class ClassOrInterfaceSelectorComponent {
  selectedType: 'class' | 'interface' = 'class';
  classOptions: DropdownOption[] = [];
  interfaceOptions: DropdownOption[] = [];

  get options(): DropdownOption[] {
    return this.selectedType === 'class'
      ? this.classOptions
      : this.interfaceOptions;
  }

  constructor(
    private classService: ClassService,
    private interfaceService: InterfaceService,
    private readonly router: Router,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.onTypeChange('class', true);
  }

  onTypeChange(type: 'class' | 'interface', checked: boolean) {
    if (!checked) {
      return;
    }

    this.router.navigate(['/methods']);
    this.selectedType = type;

    if (type === 'class' && this.classOptions.length === 0) {
      this.classService.getAllClasses()
      .subscribe(models => {
        this.classOptions = models.map(m => ({
          value: m.id,
          label: m.name
        }));
      });
    }

    if (type === 'interface' && this.interfaceOptions.length === 0) {
      this.interfaceService.getAllInterfaces()
      .subscribe(models => {
        this.interfaceOptions = models.map(m => ({
          value: m.id,
          label: m.name
        }));
      });
    }
  }

  onLoadEntity(id: string) {
    if (this.selectedType === 'class') {
      this.router.navigate(['classes', id], {relativeTo: this.route});
    } else {
      this.router.navigate(['interfaces', id], { relativeTo: this.route });
    }
  }

  onEntitySelect() {
    this.router.navigate(['/methods']);
  }
}
