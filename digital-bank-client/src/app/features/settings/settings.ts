import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { UserDeviceService } from '../../core/services/user-device.service';
import { AuditLogService } from '../../core/services/audit-log.service';
import { environment } from '../../../environments/environment';
import type { GetUserDeviceDto } from '../../core/models/user-device.model';
import type { GetAuditLogDto } from '../../core/models/audit-log.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './settings.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SettingsComponent {
  protected auth = inject(AuthService);
  private deviceSvc = inject(UserDeviceService);
  private auditLogSvc = inject(AuditLogService);

  private devicesRes = httpResource<ApiResult<GetUserDeviceDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/UserDevices` : undefined
  );
  private auditLogsRes = httpResource<ApiResult<GetAuditLogDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/AuditLogs` : undefined
  );

  protected devices = computed(() => this.devicesRes.value()?.value ?? []);
  protected auditLogs = computed(() => this.auditLogsRes.value()?.value ?? []);
  protected loadingDevices = computed(() => this.devicesRes.isLoading());
  protected loadingLogs = computed(() => this.auditLogsRes.isLoading());

  protected currentPw = signal('');
  protected newPw = signal('');
  protected confirmPw = signal('');
  protected changingPw = signal(false);
  protected pwError = signal('');
  protected pwSuccess = signal('');

  protected deviceIcon(type: string): string {
    const t = type.toLowerCase();
    if (t.includes('mobile') || t.includes('phone')) return '📱';
    if (t.includes('tablet')) return '📱';
    return '💻';
  }

  protected actionBadge(action: string): string {
    const a = action.toUpperCase();
    if (a.includes('LOGIN')) return 'badge-green';
    if (a.includes('TRANSFER')) return 'badge-indigo';
    if (a.includes('CARD')) return 'badge-amber';
    if (a.includes('FAIL') || a.includes('ERROR')) return 'badge-red';
    return 'badge';
  }

  protected changePassword(): void {
    this.pwError.set('');
    this.pwSuccess.set('');
    if (!this.currentPw()) { this.pwError.set('Current password is required.'); return; }
    if (!this.newPw()) { this.pwError.set('New password is required.'); return; }
    if (this.newPw() !== this.confirmPw()) { this.pwError.set('New passwords do not match.'); return; }
    this.changingPw.set(true);
    this.auth.changePassword({ currentPassword: this.currentPw(), newPassword: this.newPw() }).subscribe({
      next: res => {
        this.changingPw.set(false);
        if (res.status < 300) {
          this.pwSuccess.set('Password changed successfully.');
          this.currentPw.set('');
          this.newPw.set('');
          this.confirmPw.set('');
        } else {
          this.pwError.set(res.message ?? 'Failed to change password.');
        }
      },
      error: () => { this.changingPw.set(false); this.pwError.set('Request failed.'); }
    });
  }

  protected trustDevice(id: number): void {
    this.deviceSvc.trust(id).subscribe({
      next: () => this.devicesRes.reload(),
      error: () => {}
    });
  }

  protected removeDevice(id: number): void {
    this.deviceSvc.remove(id).subscribe({
      next: () => this.devicesRes.reload(),
      error: () => {}
    });
  }
}
