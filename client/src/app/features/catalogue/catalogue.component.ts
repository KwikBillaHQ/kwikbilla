import { Component, inject, signal } from '@angular/core';
import { CatalogueService } from '../../core/services/catalogue.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Item, ItemInput } from '../../core/models/catalogue.models';
import { Page } from '../../core/models/api-response';
import { firstValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { DecimalPipe } from '@angular/common';
import { BusinessService } from '../../core/services/business.service';
import { BusinessProfile } from '../../core/models/business.model';

@Component({
  selector: 'app-catalogue',
  imports: [ReactiveFormsModule, DecimalPipe],
  templateUrl: './catalogue.component.html',
  styleUrl: './catalogue.component.scss'
})
export class CatalogueComponent {
  private service = inject(CatalogueService);
  private businessService = inject(BusinessService);
  private fb = inject(FormBuilder).nonNullable;
  private token = new URLSearchParams(inject(ActivatedRoute).snapshot.fragment ?? '').get('token') ?? '';

  data = signal<Page<Item> | null>(null);
  logoUrl = signal<string | null>(null);
  businessName = signal('');
  editingId = signal<string | null>(null);
  file = signal<File | null>(null);
  busy = signal(false);
  error = signal('');

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    price: [null as number | null, [Validators.required, Validators.min(1)]],
    description: ['', Validators.maxLength(500)],
    isAvailable: [true],
  });

  constructor() { 
    this.load(1); 
    this.loadProfile();
  }

  load(page: number) {
    this.service.list(this.token, page).subscribe({
      next: r => this.data.set(r),
      error: e => this.fail(e),
    });
  }

  loadProfile(){
    this.businessService.profile(this.token).subscribe({
      next: ({ data }) => {
        if(data){
          this.logoUrl.set(data.logoUrl);
          this.businessName.set(data.name);
        }
      },
      error: e => this.fail(e)
    })
  }

  pick(input: HTMLInputElement) {
    const file = input.files?.[0] ?? null;
    if (file && file.size > 2 * 1024 * 1024) {
      input.value = '';
      this.file.set(null);
      this.error.set('Choose an image of 2 MB or less.');
      return;
    }
    this.error.set('');
    this.file.set(file);
  }

  edit(item: Item) {
    this.editingId.set(item.id);
    this.file.set(null);
    this.form.setValue({
      name: item.name, price: item.price,
      description: item.description ?? '', isAvailable: item.isAvailable,
    });
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  reset() {
    this.editingId.set(null);
    this.file.set(null);
    this.form.reset();
  }

  async save(photo: HTMLInputElement) {
    if (this.form.invalid || this.busy()) return;
    this.busy.set(true);
    this.error.set('');

    try {
      const item = this.form.getRawValue() as ItemInput;
      let id = this.editingId();

      if (id) {
        await firstValueFrom(this.service.update(this.token, id, item));
      } else {
        id = (await firstValueFrom(this.service.create(this.token, item))).data;
        this.editingId.set(id);   // a retry updates instead of duplicating
      }

      const file = this.file();
      if (file) await firstValueFrom(this.service.upload(this.token, id, file));

      photo.value = '';
      this.reset();
      this.load(this.data()?.page ?? 1);
    } catch (e) {
      this.fail(e as HttpErrorResponse);
    } finally {
      this.busy.set(false);
    }
  }

  changeLogo(input: HTMLInputElement) {
    const file = input.files?.[0];
    if (!file) return;
    this.service.uploadLogo(this.token, file).subscribe({
      next: r => this.loadProfile(),
      error: e => this.fail(e),
    });
  }

  private fail(e: HttpErrorResponse) {
    this.error.set(e.status === 401
      ? 'This link has expired. Open “My items” on WhatsApp again.'
      : e.error?.message ?? 'Something went wrong. Try again.');
  }
}
