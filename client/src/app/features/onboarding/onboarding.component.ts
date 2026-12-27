import { Component, inject, isDevMode, signal } from '@angular/core';
import { PayoutService } from '../../core/services/payout.service';
import { ActivatedRoute } from '@angular/router';
import { Bank } from '../../core/models/payout.models';
import { OnboardingService } from '../../core/services/onboarding.service';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { ConfigService } from '../../core/services/config.service';
import { OnboardingStep } from '../../core/models/onboarding.models';
import { HttpErrorResponse } from '@angular/common/http';

const SIX_DIGITS = [Validators.required, Validators.pattern(/^\d{6}$/)];

@Component({
  selector: 'app-onboarding',
  imports: [ReactiveFormsModule],
  templateUrl: './onboarding.component.html',
  styleUrl: './onboarding.component.scss'
})
export class OnboardingComponent {
  private payoutService = inject(PayoutService);
  private service = inject(OnboardingService);
  config = inject(ConfigService);

  private token = new URLSearchParams(inject(ActivatedRoute).snapshot.fragment ?? '').get('token') ?? '';
  private fb = inject(FormBuilder).nonNullable;

  readonly Step = OnboardingStep;
  step = signal<OnboardingStep | null>(null);
  banks = signal<Bank[]>([]);
  accountName = signal('');
  publicId = signal('');
  error = signal('');
  busy = signal(false);
  done = signal(false);

  form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    businessName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email, Validators.pattern(/^[^@\s]+@[^@\s]+\.[^@\s]+$/)]],
    bankCode: ['', Validators.required],
    accountNumber: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],
    agreed: [false, Validators.requiredTrue],
  });

  verifyForm = this.fb.group({ code: ['', SIX_DIGITS], pin: ['', SIX_DIGITS], confirmPin: ['', SIX_DIGITS] });

  constructor() {
    const route = inject(ActivatedRoute);
    const preview = isDevMode() ? route.snapshot.queryParamMap.get('preview') : null;

    if (preview) {
      this.step.set(preview === 'details'
        ? OnboardingStep.PendingVerification
        : OnboardingStep.Complete);
      if (preview === 'done') this.publicId.set('KB-7F3K9Q');
      return;   // skip the API calls
    }

    this.service.session(this.token).subscribe({
      next: ({ data }) => {
        if (data.details) {
          const { accountName, ...fields } = data.details;
          this.form.patchValue({ ...fields, agreed: true });
          this.accountName.set(accountName);
        }
        this.step.set(data.step);
      },
      error: () => this.error.set('This link has expired. Message us on WhatsApp for a new one.'),
    });

    this.payoutService.banks(this.token).subscribe({
      next: r => this.banks.set(r.data),
      error: () => this.error.set('This link didn’t load. Message us on WhatsApp for a new one.'),
    });
  }

  resolve() {
    this.accountName.set('');
    this.error.set('');
    const { bankCode, accountNumber } = this.form.getRawValue();
    if (!bankCode || this.form.controls.accountNumber.invalid) return;

    this.payoutService.resolve(this.token, bankCode, accountNumber).subscribe({
      next: r => {
        const now = this.form.getRawValue();
        if (now.bankCode === bankCode && now.accountNumber === accountNumber)
          this.accountName.set(r.data.accountName);
      },
      error: e => this.fail(e),
    });
  }

  submitDetails() {
    if (this.form.invalid || !this.accountName() || this.busy()) return;
    this.start();
    this.service.details(this.token, this.form.getRawValue()).subscribe({
      next: r => { this.busy.set(false); this.step.set(r.data.step); },
      error: e => this.fail(e),
    });
  }

  complete() {
    const { code, pin, confirmPin } = this.verifyForm.getRawValue();
    if (this.verifyForm.invalid || this.busy()) return;
    if (pin !== confirmPin) { this.error.set('The PINs don’t match.'); return; }

    this.start();
    this.service.complete(this.token, code, pin).subscribe({
      next: r => { this.busy.set(false); this.publicId.set(r.data.publicId); },
      error: e => this.fail(e),
    });
  }

  editDetails() {
    this.error.set('');
    this.verifyForm.reset();
    this.step.set(OnboardingStep.PendingVerification);
  }

  private start() { this.busy.set(true); this.error.set(''); }

  private fail(e: HttpErrorResponse) {
    this.busy.set(false);
    const fieldErrors = Object.values(e.error?.errors ?? {}).flat().join(' ');
    this.error.set(fieldErrors || e.error?.message || 'Something went wrong. Try again.');
  }
}
