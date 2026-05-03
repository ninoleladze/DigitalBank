import { inject, Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import type { AuthResponse, JwtPayload, LoginRequest, RegisterRequest, VerifyEmailRequest } from '../models/auth.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

const TOKEN_KEY = 'db_token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private _token = signal<string | null>(localStorage.getItem(TOKEN_KEY));

  readonly token = this._token.asReadonly();
  readonly isLoggedIn = computed(() => !!this._token());
  readonly isAdmin = computed(() => this.currentUser()?.role === 'Admin');
  readonly currentUser = computed<JwtPayload | null>(() => {
    const t = this._token();
    if (!t) return null;
    try {
      return JSON.parse(atob(t.split('.')[1])) as JwtPayload;
    } catch {
      return null;
    }
  });

  login(req: LoginRequest) {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/api/Auth/login`, req).pipe(
      tap(res => {
        if (res.value) {
          localStorage.setItem(TOKEN_KEY, res.value);
          this._token.set(res.value);
        }
      })
    );
  }

  register(req: RegisterRequest) {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/api/Auth/register`, req);
  }

  verifyEmail(req: VerifyEmailRequest) {
    return this.http.put<AuthResponse>(`${environment.apiUrl}/api/Auth/verify-email`, req).pipe(
      tap(res => {
        if (res.value) {
          localStorage.setItem(TOKEN_KEY, res.value);
          this._token.set(res.value);
        }
      })
    );
  }

  changePassword(dto: { currentPassword: string; newPassword: string }): Observable<ApiResult<null>> {
    return this.http.put<ApiResult<null>>(`${API}/api/Auth/change-password`, dto);
  }

  logout() {
    localStorage.removeItem(TOKEN_KEY);
    this._token.set(null);
    this.router.navigate(['/login']);
  }
}
