import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ApiResponse, Page } from '../models/api-response';
import { Item, ItemInput } from '../models/catalogue.models';

@Injectable({
  providedIn: 'root'
})
export class CatalogueService {
  private http = inject(HttpClient);
  private url = '/api/v1/catalogue/items';
  private options = (token: string) => ({ headers: { 'X-Access-Token': token } });

  constructor() { }

  list(token: string, page: number) {
    return this.http.get<Page<Item>>(`${this.url}?page=${page}`, this.options(token));
  }

  create(token: string, item: ItemInput) {
    return this.http.post<ApiResponse<string>>(this.url, item, this.options(token));
  }

  update(token: string, id: string, item: ItemInput) {
    return this.http.put<ApiResponse<string>>(`${this.url}/${id}`, item, this.options(token));
  }

  upload(token: string, id: string, file: File) {
    const body = new FormData();
    body.append('file', file);
    return this.http.post<ApiResponse<string>>(`${this.url}/${id}/image`, body, this.options(token));
  }

  uploadLogo(token: string, file: File) {
    const body = new FormData();
    body.append('file', file);
    return this.http.post<ApiResponse<string>>(
      '/api/v1/catalogue/logo', body, this.options(token));
  }
}