import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import DropdownOption from './models/DropdownOption';

@Component({
  selector: 'app-dropdown',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dropdown.component.html',
  styles: ``
})
export class DropdownComponent implements OnInit {
  @Input({ required: true }) options!: DropdownOption[];
  @Input() label: string | null = null;
  @Input() placeholder: string | null = null;
  @Input() emptyMessage = 'No options found';
  @Input() value: string | null = null;
  
  @Output() valueChange = new EventEmitter<string | null>();

  ngOnInit(): void {
    if (!this.options || this.options.length === 0) return;

    if (this.value === null && !this.placeholder) {
      this.propagateChange(this.options[0].value);
    }
  }

  public onChange(event: Event) {
    const select = event.target as HTMLSelectElement;
    const v = select.value === 'null' ? null : select.value;

    this.propagateChange(v);
  }

  private propagateChange(v: string | null) {
    this.value = v;
    this.valueChange.emit(v);
  }
}
