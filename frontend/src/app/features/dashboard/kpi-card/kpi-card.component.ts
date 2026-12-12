import { Component, Input } from '@angular/core';
import { IconComponent } from '../../../shared/icon/icon.component';

@Component({
  selector: 'app-kpi-card',
  standalone: true,
  imports: [IconComponent],
  template: `
    <div class="card kpi">
      <div class="label">{{ label }}</div>
      <div class="number">{{ value }}</div>
      <div class="note">{{ note }}</div>
      <div class="icon-box" [class]="'icon-box ' + tone"><app-icon [name]="icon" [size]="20" /></div>
    </div>
  `,
  styles: [`
    .kpi { padding: 21px 22px; position: relative; min-height: 130px; overflow: hidden; }
    .label { font-weight: 700; font-size: 12px; color: #657992; }
    .number { font-family: 'Manrope', sans-serif; font-size: 31px; font-weight: 800; letter-spacing: -0.04em; color: #153d70; margin-top: 9px; }
    .note { font-size: 11px; color: #7692ad; margin-top: 8px; }
    .icon-box { position: absolute; right: 19px; top: 19px; width: 42px; height: 42px; border-radius: 13px; display: grid; place-items: center; }
    .blue { background: #e7f1ff; color: #1670cd; }
    .green { background: #e6f6ee; color: #14986e; }
    .orange { background: #fff3e5; color: #e7a245; }
    .purple { background: #f0edfc; color: #7055bf; }
  `]
})
export class KpiCardComponent {
  @Input() label = '';
  @Input() value: string | number = 0;
  @Input() note = '';
  @Input() icon = 'info';
  @Input() tone: 'blue' | 'green' | 'orange' | 'purple' = 'blue';
}
