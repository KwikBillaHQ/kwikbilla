import { Component, inject, signal } from '@angular/core';
import { PayoutService } from '../../core/services/payout.service';
import { ActivatedRoute } from '@angular/router';
import { Bank } from '../../core/models/payout.models';
import { OnboardingService } from '../../core/services/onboarding.service';
import { FormBuilder, Validators, ReactiveFormsModule, EmailValidator } from '@angular/forms';

@Component({
  selector: 'app-onboarding',
  imports: [ReactiveFormsModule],
  templateUrl: './onboarding.component.html',
  styleUrl: './onboarding.component.scss'
})
export class OnboardingComponent {
  private payoutService = inject(PayoutService);
  private service = inject(OnboardingService);
  private token = new URLSearchParams(inject(ActivatedRoute).snapshot.fragment ?? '').get('token') ?? '';

  banks = signal<Bank[]>([]);
  accountName = signal('');
  error = signal('');
  busy = signal(false);
  done = signal(false);

  form = inject(FormBuilder).nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    businessName: ['', Validators.required],
    email: ['', Validators.required, Validators.email, Validators.pattern(/^[^@\s]+@[^@\s]+\.[^@\s]+$/)],
    bankCode: ['', Validators.required],
    accountNumber: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],
    agreed: [false, Validators.requiredTrue],
  });

  constructor() {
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
      error: () => this.error.set('We couldn’t verify that account. Check the bank and number.'),
    });
  }

  submit() {
    if (this.form.invalid || !this.accountName() || this.busy()) return;
    this.busy.set(true);
    this.error.set('');

    this.service.submit(this.token, this.form.getRawValue()).subscribe({
      next: () => this.done.set(true),
      error: () => {
        this.busy.set(false);
        this.error.set('Setup didn’t finish. Please try again.');
      },
    });
  }
}
