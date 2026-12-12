import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Client } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ClientService {
  private http = inject(HttpClient);

  getClients(search = '') {
    const params = new HttpParams().set('search', search);
    return this.http.get<Client[]>(`${environment.apiUrl}/clients`, { params });
  }
}
