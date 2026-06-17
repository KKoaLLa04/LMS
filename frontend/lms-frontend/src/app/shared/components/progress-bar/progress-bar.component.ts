import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-progress-bar',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="progress-track">
      <div class="progress-fill" [style.width.%]="value"></div>
    </div>
    <span>{{ value }}%</span>
  `,
  styles: [`.progress-track{height:8px;background:#e0e0e0;border-radius:4px}.progress-fill{height:100%;background:#1976d2;border-radius:4px;transition:width .3s}`]
})
export class ProgressBarComponent {
  @Input() value = 0;
}
