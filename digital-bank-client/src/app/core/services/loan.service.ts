import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetLoanDto, GetLoanPaymentDto } from '../models/loan.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class LoanService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetLoanDto[]>> {
    return this.http.get<ApiResult<GetLoanDto[]>>(`${API}/api/Loans`);
  }

  apply(dto: { loanType: string; principalAmount: number; termMonths: number }): Observable<ApiResult<GetLoanDto>> {
    return this.http.post<ApiResult<GetLoanDto>>(`${API}/api/Loans`, dto);
  }

  makePayment(dto: { loanId: number; amount: number }): Observable<ApiResult<string>> {
    return this.http.post<ApiResult<string>>(`${API}/api/Loans/payment`, dto);
  }

  getPayments(loanId: number): Observable<ApiResult<GetLoanPaymentDto[]>> {
    return this.http.get<ApiResult<GetLoanPaymentDto[]>>(`${API}/api/Loans/${loanId}/payments`);
  }
}
