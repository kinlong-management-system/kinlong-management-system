import { Component, OnInit, inject, signal } from '@angular/core';
import { UserService } from '../../core/services/user.service';
import { User } from '../../core/models/models';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [PageHeaderComponent],
  templateUrl: './users.component.html'
})
export class UsersComponent implements OnInit {
  private userService = inject(UserService);

  users = signal<User[]>([]);
  errorMessage = signal('');

  ngOnInit() {
    this.userService.getUsers().subscribe({
      next: result => this.users.set(result),
      error: () => this.errorMessage.set('Could not load users.')
    });
  }

  initials(name: string): string {
    return name.split(' ').map(part => part[0]).slice(0, 2).join('').toUpperCase();
  }
}
