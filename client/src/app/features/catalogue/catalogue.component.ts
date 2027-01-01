import { Component, effect, ElementRef, inject, signal, viewChild } from '@angular/core';
import { CatalogueService } from '../../core/services/catalogue.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Item, ItemInput } from '../../core/models/catalogue.models';
import { Page } from '../../core/models/api-response';
import { firstValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { DecimalPipe } from '@angular/common';
import { BusinessService } from '../../core/services/business.service';
import QRCodeStyling from 'qr-code-styling';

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
  private qrHost = viewChild<ElementRef<HTMLDivElement>>('qr');
  private qr?: QRCodeStyling;

  data = signal<Page<Item> | null>(null);
  logoUrl = signal<string | null>(null);
  businessName = signal('');
  storeLink = signal('');
  editingId = signal<string | null>(null);
  file = signal<File | null>(null);
  busy = signal(false);
  error = signal('');
  qrReady = signal(false);
  copied = signal(false);

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    price: [null as number | null, [Validators.required, Validators.min(1)]],
    description: ['', Validators.maxLength(500)],
    isAvailable: [true],
  });

  constructor() { 
    this.load(1); 
    this.loadProfile();
    
    effect((onCleanup) => {
      const host = this.qrHost()?.nativeElement;
      const link = this.storeLink();
      const logo = this.logoUrl() || 'logo.png';
      if (!host || !link) return;

      let stale = false;
      onCleanup(() => (stale = true));

      const draw = (image: string) => {
        if (stale) return;
        this.qrReady.set(false);
        host.replaceChildren();
        this.renderQr(link, image);

        this.qr!.getRawData('png').then(() => {
          if (!stale) this.qrReady.set(true);
        });
      };

      const img = new Image();
      img.crossOrigin = 'anonymous';
      img.onload = () => draw(this.toBadge(img));
      img.onerror = () => draw('');
      img.src = logo;
    });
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
          this.storeLink.set(data.storeLink);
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

  renderQr(storeUrl: string, logoUrl: string) {
    this.qr = new QRCodeStyling({
      width: 260, height: 260, data: storeUrl, image: logoUrl, margin: 8,
      qrOptions: { errorCorrectionLevel: 'H' },   // survives the logo
      dotsOptions: { type: 'rounded', color: '#0B2E2B' },
      cornersSquareOptions: { type: 'extra-rounded', color: '#0F766E' },
      imageOptions: { crossOrigin: 'anonymous', imageSize: 0.3, margin: 4 },
    });
    this.qr.append(this.qrHost()!.nativeElement);
  }

  downloadQr() {
    this.qr?.download({ name: 'store-qr', extension: 'png' });
  }

  async copyLink() {
    try {
      await navigator.clipboard.writeText(this.storeLink());
      this.copied.set(true);
      setTimeout(() => this.copied.set(false), 2000);
    } catch {
      this.error.set(`Could not copy. Your link is ${this.storeLink()}`);
    }
  }

  private fail(e: HttpErrorResponse) {
    this.error.set(e.status === 401
      ? 'This link has expired. Open “My items” on WhatsApp again.'
      : e.error?.message ?? 'Something went wrong. Try again.');
  }

  private toBadge(img: HTMLImageElement): string {
    const size = 400, border = 24, inner = size - border * 2;
    const canvas = document.createElement('canvas');
    canvas.width = canvas.height = size;
    const ctx = canvas.getContext('2d')!;

    // white rounded square, which forms the border
    ctx.fillStyle = '#fff';
    ctx.beginPath();
    ctx.roundRect(0, 0, size, size, 80);
    ctx.fill();

    // round the logo's corners too
    ctx.beginPath();
    ctx.roundRect(border, border, inner, inner, 60);
    ctx.clip();

    // fit the whole logo, centred
    const scale = Math.min(inner / img.width, inner / img.height);
    const w = img.width * scale, h = img.height * scale;
    ctx.drawImage(img, (size - w) / 2, (size - h) / 2, w, h);

    return canvas.toDataURL('image/png');
  }
}
