import { Component, input } from '@angular/core';

@Component({
  selector: 'app-status-badge',
  template: `<span class="status badge rounded-pill" [class.status-inactive]="!active()">{{ active() ? 'Activo' : 'Inactivo' }}</span>`,
  styles: `
    .status {
      border: 1px solid var(--color-primary);
      border-radius: 999px;
      color: var(--color-primary);
      display: inline-flex;
      font-size: 0.82rem;
      font-weight: 800;
      line-height: 1;
      padding: 0.36rem 0.8rem;
    }
    .status-inactive { border-color: var(--color-warning); color: var(--color-warning); }
  `,
})
export class StatusBadge {
  readonly active = input.required<boolean>();
}
