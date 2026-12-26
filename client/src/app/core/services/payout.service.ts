import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ApiResponse } from '../models/api-response';
import { Bank } from '../models/payout.models';

@Injectable({
  providedIn: 'root'
})
export class PayoutService {
   private http = inject(HttpClient);
  private url = '/api/v1/payouts';

  private options(token: string) {
    return { headers: { 'X-Access-Token': token } };
  }

  banks(token: string) {
    return this.http.get<ApiResponse<Bank[]>>(`${this.url}/banks`, this.options(token));
  }

  resolve(token: string, bankCode: string, accountNumber: string) {
    return this.http.post<ApiResponse<{ accountName: string }>>(
      `${this.url}/resolve-account`, { bankCode, accountNumber }, this.options(token));
  }

  constructor() { }
}
