import { Component, Input } from '@angular/core';
import { StatusCount } from '../../../core/models/models';

@Component({
  selector: 'app-task-status-card',
  standalone: true,
  templateUrl: './task-status-card.component.html',
  styleUrl: './task-status-card.component.scss'
})
export class TaskStatusCardComponent {
  @Input() statuses: StatusCount[] = [];

  // Canceled tasks are left out of the progress view
  get rows() {
    const shown = this.statuses.filter(s => s.status !== 'Canceled');
    const total = shown.reduce((sum, s) => sum + s.count, 0);
    return shown.map(s => ({
      name: s.status,
      count: s.count,
      percent: total === 0 ? 0 : Math.round((100 * s.count) / total),
      colour: this.colourFor(s.status)
    }));
  }

  private colourFor(status: string): string {
    switch (status) {
      case 'Completed': return '#27b581';
      case 'In Progress': return '#157ced';
      case 'Blocked': return '#e55f66';
      default: return '#f0a650';
    }
  }
}
