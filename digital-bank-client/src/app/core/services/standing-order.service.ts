import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetStandingOrderDto } from '../models/standing-order.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class StandingOrderService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetStandingOrderDto[]>> {
    return this.http.get<ApiResult<GetStandingOrderDto[]>>(`${API}/api/StandingOrders`);
  }

  create(dto: {
    accountId: number;
    toAccountNumber: string;
    amount: number;
    description?: string;
    frequency: string;
    startDate: string;
    endDate?: string;
  }): Observable<ApiResult<GetStandingOrderDto>> {
    return this.http.post<ApiResult<GetStandingOrderDto>>(`${API}/api/StandingOrders`, dto);
  }

  cancel(id: number): Observable<ApiResult<null>> {
    return this.http.delete<ApiResult<null>>(`${API}/api/StandingOrders/${id}`);
  }
}
