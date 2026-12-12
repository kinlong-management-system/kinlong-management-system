import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MeetingService } from '../../core/services/meeting.service';
import { Meeting } from '../../core/models/models';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { StatusPillComponent } from '../../shared/status-pill/status-pill.component';
import { IconComponent } from '../../shared/icon/icon.component';

@Component({
  selector: 'app-meetings',
  standalone: true,
  imports: [DatePipe, FormsModule, PageHeaderComponent, StatusPillComponent, IconComponent],
  templateUrl: './meetings.component.html'
})
export class MeetingsComponent implements OnInit {
  private meetingService = inject(MeetingService);

  meetings = signal<Meeting[]>([]);
  statusFilter = signal('All');
  search = '';
  errorMessage = signal('');

  // The list after the status dropdown is applied
  visibleMeetings = computed(() => {
    const status = this.statusFilter();
    return status === 'All' ? this.meetings() : this.meetings().filter(m => m.status === status);
  });

  ngOnInit() {
    this.loadMeetings();
  }

  loadMeetings() {
    this.meetingService.getMeetings(this.search).subscribe({
      next: result => this.meetings.set(result),
      error: () => this.errorMessage.set('Could not load meetings.')
    });
  }
}
