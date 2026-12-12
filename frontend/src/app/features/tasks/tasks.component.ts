import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TaskService } from '../../core/services/task.service';
import { FollowUpTask } from '../../core/models/models';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { StatusPillComponent } from '../../shared/status-pill/status-pill.component';
import { IconComponent } from '../../shared/icon/icon.component';

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [DatePipe, PageHeaderComponent, StatusPillComponent, IconComponent],
  templateUrl: './tasks.component.html',
  styleUrl: './tasks.component.scss'
})
export class TasksComponent implements OnInit {
  private taskService = inject(TaskService);

  // The board columns, in the order a task moves through them
  columns = ['Open', 'In Progress', 'Blocked', 'Completed'];

  tasks = signal<FollowUpTask[]>([]);
  errorMessage = signal('');

  tasksByColumn = computed(() =>
    this.columns.map(name => ({ name, items: this.tasks().filter(t => t.status === name) }))
  );

  ngOnInit() {
    this.taskService.getTasks().subscribe({
      next: result => this.tasks.set(result),
      error: () => this.errorMessage.set('Could not load tasks.')
    });
  }

  initials(name: string): string {
    return name.split(' ').map(part => part[0]).slice(0, 2).join('').toUpperCase();
  }

  moveTask(task: FollowUpTask, direction: -1 | 1) {
    const newIndex = this.columns.indexOf(task.status) + direction;
    if (newIndex < 0 || newIndex >= this.columns.length) return;

    this.taskService.changeStatus(task.id, this.columns[newIndex]).subscribe({
      next: updated => this.tasks.update(list => list.map(t => (t.id === updated.id ? updated : t))),
      error: () => this.errorMessage.set('Could not update the task.')
    });
  }

  canMove(task: FollowUpTask, direction: -1 | 1): boolean {
    const newIndex = this.columns.indexOf(task.status) + direction;
    return newIndex >= 0 && newIndex < this.columns.length;
  }
}
