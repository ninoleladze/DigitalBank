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
import { NotificationService } from '../../core/services/notification.service';
import { environment } from '../../../environments/environment';
import type { GetNotificationDto } from '../../core/models/notification.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './notifications.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class NotificationsComponent {
  protected auth = inject(AuthService);
  private notifSvc = inject(NotificationService);

  private notificationsRes = httpResource<ApiResult<GetNotificationDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Notifications` : undefined
  );

  protected notifications = computed(() => this.notificationsRes.value()?.value ?? []);
  protected loading = computed(() => this.notificationsRes.isLoading());
  protected unread = computed(() => this.notifications().filter(n => !n.isRead));

  protected filter = signal<'all' | 'unread'>('all');
  protected filteredNotifications = computed(() =>
    this.filter() === 'unread' ? this.unread() : this.notifications()
  );

  protected markingAll = signal(false);
  protected error = signal('');
  protected success = signal('');

  protected notifIcon(type: string): string {
    const map: Record<string, string> = {
      transaction: '↕',
      security: '🔒',
      loan: '💰',
      system: '⚙'
    };
    return map[type.toLowerCase()] ?? '🔔';
  }

  protected notifIconBg(type: string): string {
    const map: Record<string, string> = {
      transaction: 'rgba(99,102,241,0.15)',
      security: 'rgba(239,68,68,0.12)',
      loan: 'rgba(16,185,129,0.12)',
      system: 'rgba(245,158,11,0.12)'
    };
    return map[type.toLowerCase()] ?? 'rgba(99,102,241,0.12)';
  }

  protected markRead(id: number): void {
    this.notifSvc.markRead(id).subscribe({
      next: () => this.notificationsRes.reload(),
      error: () => {}
    });
  }

  protected markAllRead(): void {
    if (this.markingAll() || !this.unread().length) return;
    this.markingAll.set(true);
    this.notifSvc.markAllRead().subscribe({
      next: () => { this.markingAll.set(false); this.notificationsRes.reload(); },
      error: () => this.markingAll.set(false)
    });
  }

  protected deleteNotif(id: number): void {
    this.notifSvc.delete(id).subscribe({
      next: () => this.notificationsRes.reload(),
      error: () => {}
    });
  }
}
