import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { IconComponent } from '../../shared/icon/icon.component';

interface MenuItem { label: string; path: string; icon: string; adminOnly?: boolean; }

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, IconComponent],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss'
})
export class SidebarComponent {
  private auth = inject(AuthService);

  user = this.auth.currentUser;

  private allItems: MenuItem[] = [
    { label: 'Overview', path: '/overview', icon: 'home' },
    { label: 'Client Accounts', path: '/clients', icon: 'clients' },
    { label: 'Meetings & Visits', path: '/meetings', icon: 'calendar' },
    { label: 'Tasks & Follow-ups', path: '/tasks', icon: 'tasks' },
    { label: 'Product Knowledge', path: '/products', icon: 'book' },
    { label: 'Users', path: '/users', icon: 'shield', adminOnly: true }
  ];

  // Hide the admin-only page from everyone else
  menuItems = computed(() => this.allItems.filter(item => !item.adminOnly || this.auth.isAdmin()));

  initials = computed(() => {
    const name = this.user()?.fullName ?? 'U';
    return name.split(' ').map(part => part[0]).slice(0, 2).join('').toUpperCase();
  });

  logout() {
    this.auth.logout();
  }
}
