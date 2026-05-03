import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetTicketDto } from '../models/support.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class SupportService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetTicketDto[]>> {
    return this.http.get<ApiResult<GetTicketDto[]>>(`${API}/api/Support`);
  }

  getById(id: number): Observable<ApiResult<GetTicketDto>> {
    return this.http.get<ApiResult<GetTicketDto>>(`${API}/api/Support/${id}`);
  }

  create(dto: { subject: string; category: string; message: string }): Observable<ApiResult<GetTicketDto>> {
    return this.http.post<ApiResult<GetTicketDto>>(`${API}/api/Support`, dto);
  }

  addMessage(dto: { ticketId: number; message: string }): Observable<ApiResult<null>> {
    return this.http.post<ApiResult<null>>(`${API}/api/Support/message`, dto);
  }

  close(id: number): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Support/${id}/close`, {});
  }
}
