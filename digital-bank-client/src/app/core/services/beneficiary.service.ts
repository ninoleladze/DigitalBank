import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { GetBeneficiaryDto } from '../models/beneficiary.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Injectable({ providedIn: 'root' })
export class BeneficiaryService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResult<GetBeneficiaryDto[]>> {
    return this.http.get<ApiResult<GetBeneficiaryDto[]>>(`${API}/api/Beneficiaries`);
  }

  add(dto: { accountNumber: string; nickname: string }): Observable<ApiResult<GetBeneficiaryDto>> {
    return this.http.post<ApiResult<GetBeneficiaryDto>>(`${API}/api/Beneficiaries`, dto);
  }

  remove(id: number): Observable<ApiResult<null>> {
    return this.http.delete<ApiResult<null>>(`${API}/api/Beneficiaries/${id}`);
  }
}
