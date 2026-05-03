import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetNotificationDto } from '../models/notification.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetNotificationDto[]>> {
    return this.http.get<ApiResult<GetNotificationDto[]>>(`${API}/api/Notifications`);
  }

  markRead(id: number): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Notifications/${id}/read`, {});
  }

  markAllRead(): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Notifications/read-all`, {});
  }

  delete(id: number): Observable<ApiResult<null>> {
    return this.http.delete<ApiResult<null>>(`${API}/api/Notifications/${id}`);
  }
}
