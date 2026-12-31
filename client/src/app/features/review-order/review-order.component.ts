import { CurrencyPipe } from "@angular/common";
import { HttpClient, HttpErrorResponse } from "@angular/common/http";
import { Component, inject, signal } from "@angular/core";
import { ActivatedRoute } from "@angular/router";
import { ApiResponse } from "../../core/models/api-response";
import { Review } from '../../core/models/order-review.model'; 

@Component({
  selector: 'app-review-order',
  imports: [CurrencyPipe],
  templateUrl: './review-order.component.html',
  styleUrl: './review-order.component.scss'
})
export class ReviewOrderComponent {
  private http = inject(HttpClient);
  private url = '/api/v1/review-order';
  private token = new URLSearchParams(
    inject(ActivatedRoute).snapshot.fragment ?? '').get('token') ?? '';
  private options = { headers: { 'X-Access-Token': this.token } };

  order = signal<Review | null>(null);
  outcome = signal('');
  error = signal('');
  busy = signal(false);

  constructor() {
    this.http.get<ApiResponse<Review>>(this.url, this.options).subscribe({
      next: r => this.order.set(r.data),
      error: e => this.fail(e),
    });
  }

  accept(fee: string) {
    this.send('accept', { deliveryFee: Number(fee || 0) }, 'Order accepted.');
  }

  reject() {
    this.send('reject', {}, 'Order rejected.');
  }

  private send(action: string, body: object, message: string) {
    if (this.busy()) return;
    this.busy.set(true);
    this.error.set('');
    this.http.post(`${this.url}/${action}`, body, this.options).subscribe({
      next: () => this.outcome.set(message),
      error: e => this.fail(e),
    });
  }

  private fail(e: HttpErrorResponse) {
    this.busy.set(false);
    this.error.set(e.status === 401
      ? 'This link has expired or was already used.'
      : e.error?.message ?? 'Something went wrong. Try again.');
  }
}
