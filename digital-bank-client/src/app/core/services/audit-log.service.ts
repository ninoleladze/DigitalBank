import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetAuditLogDto } from '../models/audit-log.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class AuditLogService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetAuditLogDto[]>> {
    return this.http.get<ApiResult<GetAuditLogDto[]>>(`${API}/api/AuditLogs`);
  }
}
