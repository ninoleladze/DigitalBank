import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetAdminStatsDto, GetAdminUserDto, GetAdminLoanDto, GetAdminTicketDto } from '../models/admin.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class AdminService {
  private http = inject(HttpClient);

  getStats(): Observable<ApiResult<GetAdminStatsDto>> {
    return this.http.get<ApiResult<GetAdminStatsDto>>(`${API}/api/Admin/stats`);
  }

  getUsers(): Observable<ApiResult<GetAdminUserDto[]>> {
    return this.http.get<ApiResult<GetAdminUserDto[]>>(`${API}/api/Admin/users`);
  }

  approveKyc(userId: number): Observable<ApiResult<string>> {
    return this.http.put<ApiResult<string>>(`${API}/api/Admin/users/${userId}/kyc-approve`, {});
  }

  rejectKyc(userId: number): Observable<ApiResult<string>> {
    return this.http.put<ApiResult<string>>(`${API}/api/Admin/users/${userId}/kyc-reject`, {});
  }

  getLoans(): Observable<ApiResult<GetAdminLoanDto[]>> {
    return this.http.get<ApiResult<GetAdminLoanDto[]>>(`${API}/api/Admin/loans`);
  }

  approveLoan(loanId: number): Observable<ApiResult<string>> {
    return this.http.put<ApiResult<string>>(`${API}/api/Admin/loans/${loanId}/approve`, {});
  }

  rejectLoan(loanId: number): Observable<ApiResult<string>> {
    return this.http.put<ApiResult<string>>(`${API}/api/Admin/loans/${loanId}/reject`, {});
  }

  getTickets(): Observable<ApiResult<GetAdminTicketDto[]>> {
    return this.http.get<ApiResult<GetAdminTicketDto[]>>(`${API}/api/Admin/support`);
  }

  replyToTicket(dto: { ticketId: number; message: string }): Observable<ApiResult<string>> {
    return this.http.post<ApiResult<string>>(`${API}/api/Admin/support/reply`, dto);
  }

  closeTicket(ticketId: number): Observable<ApiResult<string>> {
    return this.http.put<ApiResult<string>>(`${API}/api/Admin/support/${ticketId}/close`, {});
  }
}
