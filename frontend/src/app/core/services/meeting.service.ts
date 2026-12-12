import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Meeting } from '../models/models';

@Injectable({ providedIn: 'root' })
export class MeetingService {
  private http = inject(HttpClient);

  getMeetings(search = '') {
    const params = new HttpParams().set('search', search);
    return this.http.get<Meeting[]>(`${environment.apiUrl}/meetings`, { params });
  }
}
