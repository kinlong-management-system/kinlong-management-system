import { Component, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';

const PAGE_TITLES: Record<string, string> = {
  overview: 'Overview',
  clients: 'Client Accounts',
  meetings: 'Meetings & Visits',
  tasks: 'Tasks & Follow-ups',
  products: 'Product Knowledge',
  users: 'Users'
};

@Component({
  selector: 'app-topbar',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './topbar.component.html',
  styleUrl: './topbar.component.scss'
})
export class TopbarComponent {
  private router = inject(Router);
  user = inject(AuthService).currentUser;

  today = new Date();
  pageTitle = this.titleFromUrl(this.router.url);

  constructor() {
    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => (this.pageTitle = this.titleFromUrl(this.router.url)));
  }

  private titleFromUrl(url: string): string {
    const firstSegment = url.split('/')[1] ?? '';
    return PAGE_TITLES[firstSegment] ?? 'Overview';
  }
}
