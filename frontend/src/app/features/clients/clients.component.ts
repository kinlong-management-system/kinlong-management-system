import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ClientService } from '../../core/services/client.service';
import { Client } from '../../core/models/models';
import { PageHeaderComponent } from '../../shared/page-header/page-header.component';
import { StatusPillComponent } from '../../shared/status-pill/status-pill.component';
import { IconComponent } from '../../shared/icon/icon.component';

@Component({
  selector: 'app-clients',
  standalone: true,
  imports: [FormsModule, PageHeaderComponent, StatusPillComponent, IconComponent],
  templateUrl: './clients.component.html',
  styleUrl: './clients.component.scss'
})
export class ClientsComponent implements OnInit {
  private clientService = inject(ClientService);

  clients = signal<Client[]>([]);
  search = '';
  errorMessage = signal('');

  ngOnInit() {
    this.loadClients();
  }

  loadClients() {
    this.clientService.getClients(this.search).subscribe({
      next: result => this.clients.set(result),
      error: () => this.errorMessage.set('Could not load clients.')
    });
  }
}
