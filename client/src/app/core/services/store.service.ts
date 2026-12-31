import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ApiResponse } from '../models/api-response';
import { CheckoutRequest, CheckoutResult, Store } from '../models/store.models';

@Injectable({
  providedIn: 'root'
})
export class StoreService {
  private http = inject(HttpClient);
  private url = (id: string) => `/api/v1/store/${encodeURIComponent(id)}`;

  get(storeId: string, page: number, search: string) {
    const params = new HttpParams().set('page', page).set('search', search);
    return this.http.get<ApiResponse<Store>>(this.url(storeId), { params });
  }

  checkout(storeId: string, request: CheckoutRequest) {
    return this.http.post<ApiResponse<CheckoutResult>>(`${this.url(storeId)}/checkout`, request);
  }
  
  constructor() { }
}
