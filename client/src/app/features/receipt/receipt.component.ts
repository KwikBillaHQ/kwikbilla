import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ApiResponse } from '../../core/models/api-response';
import { Receipt } from '../../core/models/store.models';
import { CurrencyPipe, DatePipe } from '@angular/common';

@Component({
  selector: 'app-receipt',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './receipt.component.html',
  styleUrl: './receipt.component.scss'
})
export class ReceiptComponent {
  receipt = signal<Receipt | null>(null);
  missing = signal(false);

  constructor() {
    const id = inject(ActivatedRoute).snapshot.paramMap.get('invoiceId') ?? '';
    inject(HttpClient)
      .get<ApiResponse<Receipt>>(`/api/v1/receipts/${encodeURIComponent(id)}`)
      .subscribe({
        next: r => this.receipt.set(r.data),
        error: () => this.missing.set(true),
      });
  }
}
