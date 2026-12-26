import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { OnboardingRequest, OnboardingStep } from '../models/onboarding.models';
import { ApiResponse } from '../models/api-response';

@Injectable({
  providedIn: 'root'
})
export class OnboardingService {
  private http = inject(HttpClient);
  private url = '/api/v1/onboarding';

  private options(token: string) {
    return { headers: { 'X-Access-Token': token } };
  }

  submit(token: string, request: OnboardingRequest) {
    return this.http.post<ApiResponse<unknown>>(this.url, request, this.options(token));
  }

  step(token: string) {
    return this.http.get<ApiResponse<{ step: OnboardingStep }>>(
      `${this.url}/session`, this.options(token));
  }

  constructor() { }
}
