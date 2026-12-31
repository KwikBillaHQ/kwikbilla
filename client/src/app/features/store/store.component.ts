import { Component, computed, inject, signal } from '@angular/core';
import { StoreService } from '../../core/services/store.service';
import { ActivatedRoute } from '@angular/router';
import { CartLine, CheckoutResult, Store } from '../../core/models/store.models';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Item } from '../../core/models/catalogue.models';
import { HttpErrorResponse } from '@angular/common/http';
import { CurrencyPipe } from '@angular/common';

@Component({
  selector: 'app-store',
  imports: [CurrencyPipe, ReactiveFormsModule],
  templateUrl: './store.component.html',
  styleUrl: './store.component.scss'
})
export class StoreComponent {
  private service = inject(StoreService);
  private storeId = inject(ActivatedRoute).snapshot.paramMap.get('storeId') ?? '';
  private term = '';
  private latest = 0;

  store = signal<Store | null>(null);
  cart = signal<CartLine[]>([]);
  result = signal<CheckoutResult | null>(null);
  busy = signal(false);
  error = signal('');
  total = computed(() => this.cart().reduce((sum, l) => sum + l.item.price * l.quantity, 0));

  form = inject(FormBuilder).nonNullable.group({
    customerName: ['', [Validators.required, Validators.maxLength(100)]],
    note: ['', Validators.maxLength(500)],
  });

  constructor() { this.load(1); }

  load(page: number) {
    const request = ++this.latest;
    this.service.get(this.storeId, page, this.term).subscribe({
      next: r => { if (request === this.latest) this.store.set(r.data); },
      error: e => this.fail(e),
    });
  }

  search(term: string) {
    this.term = term.trim();
    this.load(1);
  }

  quantity(id: string) {
    return this.cart().find(l => l.item.id === id)?.quantity ?? 0;
  }

  change(item: Item, by: number) {
    const quantity = Math.min(this.quantity(item.id) + by, 1000);
    this.cart.update(lines => {
      if (quantity <= 0) return lines.filter(l => l.item.id !== item.id);
      if (lines.some(l => l.item.id === item.id))
        return lines.map(l => l.item.id === item.id ? { item, quantity } : l);
      return lines.length < 50 ? [...lines, { item, quantity }] : lines;
    });
  }

  checkout() {
    if (this.form.invalid || !this.cart().length || this.busy()) return;
    this.busy.set(true);
    this.error.set('');

    this.service.checkout(this.storeId, {
      ...this.form.getRawValue(),
      items: this.cart().map(l => ({ itemId: l.item.id, quantity: l.quantity })),
    }).subscribe({
      next: r => {
        this.result.set(r.data);
        this.cart.set([]);
        this.busy.set(false);
        window.scrollTo({ top: 0 });
      },
      error: e => this.fail(e),
    });
  }

  private fail(e: HttpErrorResponse) {
    this.busy.set(false);
    const fields = Object.values(e.error?.errors ?? {}).flat().join(' ');
    this.error.set(e.status === 429
      ? 'Too many requests. Wait a minute and try again.'
      : fields || e.error?.message || 'Something went wrong. Try again.');
  }
}
