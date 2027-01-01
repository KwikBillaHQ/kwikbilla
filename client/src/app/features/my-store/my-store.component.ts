import { Component, inject, signal } from '@angular/core';
import { MyStoreService } from '../../core/services/my-store.service';
import { ActivatedRoute, Router } from '@angular/router';
import { OrderTab, StoreOrder } from '../../core/models/my-store.models';
import { BusinessService } from '../../core/services/business.service';
import { Page } from '../../core/models/api-response';
import { HttpErrorResponse } from '@angular/common/http';
import { DatePipe, DecimalPipe } from '@angular/common';
import { CatalogueComponent } from '../catalogue/catalogue.component';
import { BusinessProfile } from '../../core/models/business.model';
import { CatalogueService } from '../../core/services/catalogue.service';

@Component({
  selector: 'app-my-store',
  imports: [DatePipe, DecimalPipe, CatalogueComponent],
  templateUrl: './my-store.component.html',
  styleUrl: './my-store.component.scss'
})
export class MyStoreComponent {
  private service = inject(MyStoreService);
  private businessService = inject(BusinessService);
  private catalogueService = inject(CatalogueService);
  private token = new URLSearchParams(inject(ActivatedRoute).snapshot.fragment ?? '').get('token') ?? '';
  private router = inject(Router);
  
  readonly tabs: { status: OrderTab; label: string }[] = [
    { status: 'AwaitingConfirmation', label: 'Awaiting Review' },
    { status: 'Paid', label: 'To fulfil' },
    { status: 'Accepted', label: 'Awaiting payment' },
    { status: 'Fulfilled', label: 'Done' },
  ];

  section = signal<'orders' | 'items'>('orders');
  tab = signal<OrderTab>('Paid');          // default
  profile = signal<BusinessProfile | null>(null);
  page = signal<Page<StoreOrder> | null>(null);
  busyId = signal('');
  error = signal('');

  constructor() { 
    this.load('Paid');
    this.loadProfile();
  }

  load(status: OrderTab, number = 1) {
    this.tab.set(status);
    this.page.set(null);
    this.error.set('');
    this.service.orders(this.token, status, number).subscribe({
      next: r => { if (this.tab() === status) this.page.set(r); },
      error: e => this.fail(e),
    });
  }

  fulfil(order: StoreOrder) {
    if (this.busyId() || !confirm(`Mark ${order.publicId} as fulfilled?`)) return;
    this.busyId.set(order.id);
    this.error.set('');
    this.service.fulfil(this.token, order.id).subscribe({
      next: () => {
        this.load('Paid', this.page()?.page ?? 1);
        this.busyId.set('');
      },
      error: e => this.fail(e),
    });
  }

  review(order: StoreOrder) {
    this.service.review(this.token, order.id).subscribe({
      next: r => this.router.navigate(['/review-order'], { fragment: `token=${r.data}` }),
      error: e => this.fail(e),
    });
  }

  changeLogo(input: HTMLInputElement) {
      const file = input.files?.[0];
      if (!file) return;
      this.catalogueService.uploadLogo(this.token, file).subscribe({
        next: r => this.loadProfile(),
        error: e => this.fail(e),
      });
  }

  loadProfile(){
    this.businessService.profile(this.token).subscribe({
      next: r => this.profile.set(r.data), error: e => this.fail(e),
    });
  }

  private fail(e: HttpErrorResponse) {
    this.busyId.set('');
    this.error.set(e.status === 401
      ? 'This link has expired. Open “My store” on WhatsApp again.'
      : e.error?.message ?? 'Something went wrong. Try again.');
  }
}