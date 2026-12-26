import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, of } from 'rxjs';
import { ApiResponse, ClientConfig } from '../models/api-response';

@Injectable({
  providedIn: 'root'
})
export class ConfigService {
  private http = inject(HttpClient);
  readonly whatsAppUrl = signal<string | null>(null);

  constructor() { 
    this.http.get<ApiResponse<ClientConfig>>('/api/v1/config').subscribe({
      next: ({ data }) => {
        if (data?.whatsAppNumber)
          this.whatsAppUrl.set(`https://wa.me/${data.whatsAppNumber}?text=Hi`);
      },
      error: e => console.error('Config failed to load', e),
    });
  }
}
