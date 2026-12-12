import { Component, Input } from '@angular/core';
import { MonthlyCount } from '../../../core/models/models';

interface Bar { x: number; y: number; height: number; value: number; label: string; }

/// A simple bar chart drawn with SVG, so no chart library is needed.
@Component({
  selector: 'app-meeting-trend-chart',
  standalone: true,
  templateUrl: './meeting-trend-chart.component.html',
  styleUrl: './meeting-trend-chart.component.scss'
})
export class MeetingTrendChartComponent {
  @Input() trend: MonthlyCount[] = [];

  readonly width = 560;
  readonly height = 215;
  private readonly bottom = 185;   // y position of the baseline
  private readonly top = 25;       // space above the tallest bar

  get bars(): Bar[] {
    if (this.trend.length === 0) return [];

    const tallest = Math.max(1, ...this.trend.map(t => t.count));
    const slot = this.width / this.trend.length;
    const barWidth = slot * 0.5;

    return this.trend.map((point, index) => {
      const barHeight = ((this.bottom - this.top) * point.count) / tallest;
      return {
        x: index * slot + (slot - barWidth) / 2,
        y: this.bottom - barHeight,
        height: barHeight,
        value: point.count,
        label: new Date(point.month + '-01T12:00:00').toLocaleString('en-GB', { month: 'short' })
      };
    });
  }

  get barWidth(): number {
    return (this.width / Math.max(1, this.trend.length)) * 0.5;
  }

  get baseline(): number {
    return this.bottom;
  }
}
