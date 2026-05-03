import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetCardDto } from '../models/card.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class CardService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetCardDto[]>> {
    return this.http.get<ApiResult<GetCardDto[]>>(`${API}/api/Cards`);
  }

  issue(dto: { accountId: number; cardType: string }): Observable<ApiResult<GetCardDto>> {
    return this.http.post<ApiResult<GetCardDto>>(`${API}/api/Cards`, dto);
  }

  activate(id: number): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Cards/${id}/activate`, {});
  }

  block(id: number): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Cards/${id}/block`, {});
  }

  unblock(id: number): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Cards/${id}/unblock`, {});
  }

  setLimit(dto: { cardId: number; dailyLimit: number }): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Cards/daily-limit`, dto);
  }
}
