import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetAccountDto } from '../models/account.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class AccountService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetAccountDto[]>> {
    return this.http.get<ApiResult<GetAccountDto[]>>(`${API}/api/Accounts`);
  }

  getById(id: number): Observable<ApiResult<GetAccountDto>> {
    return this.http.get<ApiResult<GetAccountDto>>(`${API}/api/Accounts/${id}`);
  }

  create(dto: { accountType: string; currencyCode: string }): Observable<ApiResult<GetAccountDto>> {
    return this.http.post<ApiResult<GetAccountDto>>(`${API}/api/Accounts`, dto);
  }

  close(id: number): Observable<ApiResult<null>> {
    return this.http.delete<ApiResult<null>>(`${API}/api/Accounts/${id}`);
  }
}
