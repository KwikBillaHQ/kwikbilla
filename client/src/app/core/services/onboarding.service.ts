import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { OnboardingRequest, OnboardingSession, OnboardingStep } from '../models/onboarding.models';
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

  session(token: string) {
    return this.http.get<ApiResponse<OnboardingSession>>(
      `${this.url}/session`, this.options(token));
  }

  details(token: string, request: OnboardingRequest) {
    return this.http.post<ApiResponse<{ step: OnboardingStep }>>(`${this.url}/details`, request, this.options(token));
  }
  complete(token: string, code: string, pin: string) {
    return this.http.post<ApiResponse<{ publicId: string }>>(`${this.url}/complete`, { code, pin }, this.options(token));
  }

  constructor() { }
}
