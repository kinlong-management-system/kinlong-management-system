import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-page-header',
  standalone: true,
  template: `
    <header class="page-header">
      <div>
        <p class="eyebrow">{{ eyebrow }}</p>
        <h1>{{ title }}</h1>
        <p class="subtitle">{{ subtitle }}</p>
      </div>
      <div class="actions"><ng-content /></div>
    </header>
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; gap: 16px; margin-bottom: 24px; }
    h1 { font-family: 'Manrope', sans-serif; font-weight: 800; font-size: 27px; letter-spacing: -0.04em; margin: 0; color: #163458; }
    .subtitle { font-size: 12.5px; color: var(--muted); margin: 8px 0 0; line-height: 1.5; }
    .actions { display: flex; gap: 9px; }
  `]
})
export class PageHeaderComponent {
  @Input() eyebrow = 'Workspace';
  @Input() title = '';
  @Input() subtitle = '';
}
