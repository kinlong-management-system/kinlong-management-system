import { Component, Input } from '@angular/core';

// Which colour each status or priority gets
const PILL_COLOURS: Record<string, string> = {
  Completed: 'green', Active: 'green', Low: 'green',
  'In Progress': 'blue', Scheduled: 'blue',
  Open: 'orange', Prospect: 'orange', Medium: 'orange',
  Blocked: 'red', High: 'red',
  Canceled: 'gray', Inactive: 'gray'
};

@Component({
  selector: 'app-status-pill',
  standalone: true,
  template: '<span class="pill" [class]="colour"><i class="dot"></i>{{ label }}</span>'
})
export class StatusPillComponent {
  @Input() label = '';

  get colour(): string {
    return 'pill ' + (PILL_COLOURS[this.label] ?? 'blue');
  }
}
