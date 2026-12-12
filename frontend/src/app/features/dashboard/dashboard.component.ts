import { Component, OnInit, inject, signal } from '@angular/core';
import { DashboardService } from '../../core/services/dashboard.service';
import { Dashboard } from '../../core/models/models';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { WelcomeBannerComponent } from './welcome-banner/welcome-banner.component';
import { KpiCardComponent } from './kpi-card/kpi-card.component';
import { MeetingTrendChartComponent } from './meeting-trend-chart/meeting-trend-chart.component';
import { TaskStatusCardComponent } from './task-status-card/task-status-card.component';
import { RecentMeetingsCardComponent } from './recent-meetings-card/recent-meetings-card.component';
import { UrgentTasksCardComponent } from './urgent-tasks-card/urgent-tasks-card.component';

/// The Overview page. It loads the numbers once and hands them to the smaller cards.
@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    PageHeaderComponent, WelcomeBannerComponent, KpiCardComponent, MeetingTrendChartComponent,
    TaskStatusCardComponent, RecentMeetingsCardComponent, UrgentTasksCardComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private dashboardService = inject(DashboardService);

  data = signal<Dashboard | null>(null);
  errorMessage = signal('');

  ngOnInit() {
    this.dashboardService.getDashboard().subscribe({
      next: result => this.data.set(result),
      error: () => this.errorMessage.set('Could not load the dashboard. Please check the API is running.')
    });
  }
}
