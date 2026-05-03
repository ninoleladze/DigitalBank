import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetUserDeviceDto } from '../models/user-device.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class UserDeviceService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetUserDeviceDto[]>> {
    return this.http.get<ApiResult<GetUserDeviceDto[]>>(`${API}/api/UserDevices`);
  }

  trust(id: number): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/UserDevices/${id}/trust`, {});
  }

  remove(id: number): Observable<ApiResult<null>> {
    return this.http.delete<ApiResult<null>>(`${API}/api/UserDevices/${id}`);
  }
}
