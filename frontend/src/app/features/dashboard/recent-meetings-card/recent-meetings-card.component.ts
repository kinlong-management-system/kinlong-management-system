import { Component, Input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Meeting } from '../../../core/models/models';
import { StatusPillComponent } from '../../../shared/status-pill/status-pill.component';

@Component({
  selector: 'app-recent-meetings-card',
  standalone: true,
  imports: [DatePipe, RouterLink, StatusPillComponent],
  templateUrl: './recent-meetings-card.component.html'
})
export class RecentMeetingsCardComponent {
  @Input() meetings: Meeting[] = [];
}
