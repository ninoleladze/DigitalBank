import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { httpResource } from '@angular/common/http';
import { CurrencyPipe } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { environment } from '../../../../environments/environment';
import type { GetAdminStatsDto } from '../../../core/models/admin.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }
const API = environment.apiUrl;

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './admin-dashboard.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminDashboardComponent {
  protected auth   = inject(AuthService);
  protected router = inject(Router);

  private statsRes = httpResource<ApiResult<GetAdminStatsDto>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Admin/stats` : undefined
  );

  protected stats   = computed(() => this.statsRes.value()?.value ?? null);
  protected loading = computed(() => this.statsRes.isLoading());

}
