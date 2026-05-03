import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { AdminService } from '../../../core/services/admin.service';
import { environment } from '../../../../environments/environment';
import type { GetAdminUserDto } from '../../../core/models/admin.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }
const API = environment.apiUrl;

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [],
  templateUrl: './admin-users.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminUsersComponent {
  protected auth     = inject(AuthService);
  private adminSvc   = inject(AdminService);

  private usersRes = httpResource<ApiResult<GetAdminUserDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Admin/users` : undefined
  );

  protected users   = computed(() => this.usersRes.value()?.value ?? []);
  protected loading = computed(() => this.usersRes.isLoading());

  protected actionId  = signal<number | null>(null);
  protected error     = signal('');
  protected success   = signal('');

  protected initials(u: GetAdminUserDto): string {
    return `${u.firstName[0] ?? ''}${u.lastName[0] ?? ''}`.toUpperCase();
  }

  protected approveKyc(userId: number): void {
    this.error.set(''); this.success.set('');
    this.actionId.set(userId);
    this.adminSvc.approveKyc(userId).subscribe({
      next: res => {
        this.actionId.set(null);
        if (res.status < 300) { this.success.set('KYC approved.'); this.usersRes.reload(); }
        else { this.error.set(res.message ?? 'Failed.'); }
      },
      error: () => { this.actionId.set(null); this.error.set('Request failed.'); }
    });
  }

  protected rejectKyc(userId: number): void {
    this.error.set(''); this.success.set('');
    this.actionId.set(userId);
    this.adminSvc.rejectKyc(userId).subscribe({
      next: res => {
        this.actionId.set(null);
        if (res.status < 300) { this.success.set('KYC rejected.'); this.usersRes.reload(); }
        else { this.error.set(res.message ?? 'Failed.'); }
      },
      error: () => { this.actionId.set(null); this.error.set('Request failed.'); }
    });
  }
}
