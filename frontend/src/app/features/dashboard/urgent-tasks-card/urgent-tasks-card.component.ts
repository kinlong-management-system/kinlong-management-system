import { Component, Input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FollowUpTask } from '../../../core/models/models';
import { StatusPillComponent } from '../../../shared/status-pill/status-pill.component';

@Component({
  selector: 'app-urgent-tasks-card',
  standalone: true,
  imports: [DatePipe, RouterLink, StatusPillComponent],
  templateUrl: './urgent-tasks-card.component.html',
  styleUrl: './urgent-tasks-card.component.scss'
})
export class UrgentTasksCardComponent {
  @Input() tasks: FollowUpTask[] = [];
}
