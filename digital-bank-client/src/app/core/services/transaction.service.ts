import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetTransactionDto } from '../models/transaction.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class TransactionService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetTransactionDto[]>> {
    return this.http.get<ApiResult<GetTransactionDto[]>>(`${API}/api/Transactions`);
  }

  deposit(dto: { accountId: number; amount: number; description?: string }): Observable<ApiResult<GetTransactionDto>> {
    return this.http.post<ApiResult<GetTransactionDto>>(`${API}/api/Transactions/deposit`, dto);
  }

  withdraw(dto: { accountId: number; amount: number; description?: string }): Observable<ApiResult<GetTransactionDto>> {
    return this.http.post<ApiResult<GetTransactionDto>>(`${API}/api/Transactions/withdraw`, dto);
  }

  transfer(dto: { fromAccountId: number; toAccountId: number; amount: number; note?: string }): Observable<ApiResult<GetTransactionDto>> {
    return this.http.post<ApiResult<GetTransactionDto>>(`${API}/api/Transactions/transfer`, dto);
  }

  send(dto: { fromAccountId: number; toAccountNumber: string; amount: number; note?: string }): Observable<ApiResult<GetTransactionDto>> {
    return this.http.post<ApiResult<GetTransactionDto>>(`${API}/api/Transactions/send`, dto);
  }
}
