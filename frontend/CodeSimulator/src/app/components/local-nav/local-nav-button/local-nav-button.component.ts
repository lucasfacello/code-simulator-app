import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-local-nav-button',
  standalone: true,
  templateUrl: './local-nav-button.component.html',
  styles: [`
    .tab-btn {
      padding: 0.4rem 1rem;
      font-size: 0.95rem;
      background-color: #3d3d4f;
      color: #e0e0e0;
      border: none;
      border-radius: 6px;
      text-align: center;
      transition: background-color 0.2s ease-in-out;
      white-space: nowrap;
    }

    .tab-btn:hover {
      background-color: #4b4b5f;
    }

    .tab-btn.active {
      background-color: #5e5e7b;
      font-weight: bold;
    }
  `]
})
export class LocalNavButtonComponent {
  @Input({ required: true }) title!: string;
  @Output() onClick = new EventEmitter<void>();

  handleClick() {
    this.onClick.emit();
  }
}
