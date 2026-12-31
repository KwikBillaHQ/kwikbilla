import { inject, Injectable } from '@angular/core';
import { ApiResponse } from '../models/api-response';
import { BusinessProfile } from '../models/business.model';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class BusinessService {
  private http = inject(HttpClient);
  private url = '/api/v1/business';

  private options(token: string) {
    return { headers: { 'X-Access-Token': token } };
  }

  profile(token: string) {
    return this.http.get<ApiResponse<BusinessProfile>>(
      `${this.url}/profile`, this.options(token));
  }
  
  constructor() { }
}
