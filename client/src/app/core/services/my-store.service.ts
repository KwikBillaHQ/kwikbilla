import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { OrderTab, StoreOrder } from '../models/my-store.models';
import { ApiResponse, Page } from '../models/api-response';

@Injectable({
  providedIn: 'root'
})
export class MyStoreService {
  private http = inject(HttpClient);
  private url = '/api/v1/my-store/orders';
  private options = (token: string) => ({ headers: { 'X-Access-Token': token } });

  constructor() { }

  orders(token: string, status: OrderTab, page: number) {
    return this.http.get<Page<StoreOrder>>(
      `${this.url}?status=${status}&page=${page}`, this.options(token));
  }

  fulfil(token: string, id: string) {
    return this.http.post<ApiResponse<boolean>>(
      `${this.url}/${id}/fulfil`, {}, this.options(token));
  }

  review(token: string, id: string) {
    return this.http.post<ApiResponse<string>>(
      `${this.url}/${id}/review`, {}, this.options(token));
  }
}
