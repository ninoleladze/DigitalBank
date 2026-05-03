import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { httpResource } from '@angular/common/http';
import { AuthService } from '../services/auth.service';
import { environment } from '../../../environments/environment';
import type { GetNotificationDto } from '../models/notification.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet],
  templateUrl: './shell.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ShellComponent {
  protected auth   = inject(AuthService);
  protected router = inject(Router);
  protected mobileOpen = signal(false);

  private notifsRes = httpResource<ApiResult<GetNotificationDto[]>>(
    () => `${environment.apiUrl}/api/Notifications`
  );

  protected unreadCount = computed(() =>
    (this.notifsRes.value()?.value ?? []).filter(n => !n.isRead).length
  );

  protected get initials(): string {
    const u = this.auth.currentUser();
    if (!u) return 'U';
    return ((u.firstName?.[0] ?? '') + (u.lastName?.[0] ?? '')).toUpperCase() || 'U';
  }

  protected get fullName(): string {
    const u = this.auth.currentUser();
    if (!u) return 'User';
    return `${u.firstName ?? ''} ${u.lastName ?? ''}`.trim();
  }

  protected isActive(path: string): boolean {
    const url = this.router.url;
    if (path === 'dashboard') return url === '/dashboard';
    return url.startsWith('/' + path);
  }

  protected navigate(path: string): void {
    this.router.navigate(['/' + path]);
    this.mobileOpen.set(false);
  }

  protected logout(): void {
    this.auth.logout();
  }
}
