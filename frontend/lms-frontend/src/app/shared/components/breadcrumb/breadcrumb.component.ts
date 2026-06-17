import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

export interface Breadcrumb { label: string; url?: string; }

@Component({
  selector: 'app-breadcrumb',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <nav class="breadcrumb">
      @for (crumb of items; track crumb.label; let last = $last) {
        @if (!last) { <a [routerLink]="crumb.url">{{ crumb.label }}</a><span> / </span> }
        @else { <span>{{ crumb.label }}</span> }
      }
    </nav>
  `,
  styles: [`.breadcrumb{display:flex;gap:.25rem;font-size:.875rem;color:#666}`]
})
export class BreadcrumbComponent {
  @Input() items: Breadcrumb[] = [];
}
