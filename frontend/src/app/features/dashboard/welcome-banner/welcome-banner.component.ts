import { Component, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-welcome-banner',
  standalone: true,
  imports: [DatePipe],
  template: `
    <section class="hero">
      <div class="copy">
        <div class="tag">KIN LONG SMART360</div>
        <h2>{{ greeting }}, {{ firstName }}.</h2>
        <p>Here is where your client meetings and follow-ups stand today.</p>
      </div>
      <div class="date-box">
        <small>Today</small>
        <strong>{{ today | date: 'd MMM y' }}</strong>
      </div>
    </section>
  `,
  styles: [`
    .hero {
      position: relative; overflow: hidden; border-radius: 19px; color: #fff; margin-bottom: 24px;
      background: linear-gradient(110deg, #09316c 0%, #08549e 68%, #0c76cb 100%);
      padding: 28px 32px; min-height: 150px; display: flex; align-items: center; justify-content: space-between; gap: 24px;
      box-shadow: 0 13px 29px rgba(17, 72, 128, 0.1);
    }
    .hero::before {
      content: ''; position: absolute; inset: auto -8% -260px 30%; height: 420px; border: 1px solid #ffffff28; border-radius: 50%;
      box-shadow: 0 0 0 45px #ffffff08, 0 0 0 90px #ffffff06;
    }
    .copy, .date-box { position: relative; z-index: 1; }
    .tag { font-size: 10px; letter-spacing: 0.14em; color: #bcdcff; font-weight: 800; margin-bottom: 11px; }
    h2 { font-family: 'Manrope', sans-serif; font-size: 24px; margin: 0 0 10px; }
    p { font-size: 12px; line-height: 1.6; color: #cbdff3; margin: 0; max-width: 520px; }
    .date-box { border: 1px solid #ffffff50; background: #ffffff12; padding: 15px 19px; border-radius: 13px; min-width: 150px; }
    .date-box small { display: block; color: #c9ddf5; font-size: 11px; }
    .date-box strong { font-family: 'Manrope', sans-serif; font-size: 21px; display: block; margin-top: 3px; }
    @media (max-width: 820px) { .date-box { display: none; } }
  `]
})
export class WelcomeBannerComponent {
  private user = inject(AuthService).currentUser;

  today = new Date();
  firstName = this.user()?.fullName.split(' ')[0] ?? '';

  get greeting(): string {
    const hour = this.today.getHours();
    if (hour < 12) return 'Good morning';
    if (hour < 17) return 'Good afternoon';
    return 'Good evening';
  }
}
