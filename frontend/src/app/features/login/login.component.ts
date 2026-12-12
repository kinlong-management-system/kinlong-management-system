import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { IconComponent } from '../../shared/icon/icon.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, IconComponent],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private auth = inject(AuthService);
  private router = inject(Router);

  email = '';
  password = '';
  errorMessage = signal('');
  isLoading = signal(false);

  // Sample accounts created by database/02_seed.sql (all share one password)
  samplePassword = 'Smart360@2026';
  sampleAccounts = [
    { role: 'General Manager', email: 'gm@kinlong.demo' },
    { role: 'Sales Manager', email: 'manager@kinlong.demo' },
    { role: 'Sales Engineer', email: 'sales@kinlong.demo' },
    { role: 'Technical Manager', email: 'technical@kinlong.demo' },
    { role: 'System Administrator', email: 'admin@kinlong.demo' }
  ];

  useAccount(email: string) {
    this.email = email;
    this.password = this.samplePassword;
  }

  signIn() {
    if (!this.email || !this.password) {
      this.errorMessage.set('Please enter your email and password.');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.auth.login(this.email, this.password).subscribe({
      next: () => this.router.navigate(['/overview']),
      error: error => {
        this.isLoading.set(false);
        this.errorMessage.set(
          error.status === 401 ? 'Incorrect email or password.' : 'Cannot reach the server. Is the API running?'
        );
      }
    });
  }
}
