import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { TopbarComponent } from '../topbar/topbar.component';

/// The frame around every page: sidebar on the left, top bar and page content on the right.
@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, SidebarComponent, TopbarComponent],
  template: `
    <div class="shell">
      <app-sidebar />
      <div class="main">
        <app-topbar />
        <main class="content"><router-outlet /></main>
      </div>
    </div>
  `,
  styles: [`
    .shell { display: flex; min-height: 100vh; }
    .main { flex: 1; min-width: 0; }
    .content { padding: 30px 34px 60px; max-width: 1720px; margin: auto; }
    @media (max-width: 820px) { .content { padding: 22px 17px 45px; } }
  `]
})
export class ShellComponent {}
