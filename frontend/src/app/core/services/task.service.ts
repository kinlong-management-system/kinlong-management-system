import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { FollowUpTask } from '../models/models';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private http = inject(HttpClient);

  getTasks() {
    return this.http.get<FollowUpTask[]>(`${environment.apiUrl}/tasks`);
  }

  changeStatus(id: number, status: string) {
    return this.http.patch<FollowUpTask>(`${environment.apiUrl}/tasks/${id}/status`, { status });
  }
}
