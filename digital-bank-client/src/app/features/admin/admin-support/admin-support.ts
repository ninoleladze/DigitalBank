import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { AdminService } from '../../../core/services/admin.service';
import { environment } from '../../../../environments/environment';
import type { GetAdminTicketDto } from '../../../core/models/admin.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }
const API = environment.apiUrl;

@Component({
  selector: 'app-admin-support',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './admin-support.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminSupportComponent {
  protected auth   = inject(AuthService);
  private adminSvc = inject(AdminService);

  private ticketsRes = httpResource<ApiResult<GetAdminTicketDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Admin/support` : undefined
  );

  protected tickets         = computed(() => this.ticketsRes.value()?.value ?? []);
  protected loading         = computed(() => this.ticketsRes.isLoading());
  protected activeTicket    = signal<GetAdminTicketDto | null>(null);
  protected replyText       = signal('');
  protected replying        = signal(false);
  protected closing         = signal(false);
  protected error           = signal('');
  protected success         = signal('');

  protected statusBadge(s: string): string {
    const m: Record<string, string> = { open: 'badge-green', inprogress: 'badge-amber', 'in progress': 'badge-amber', resolved: 'badge-indigo', closed: 'badge-red' };
    return m[s.toLowerCase()] ?? 'badge';
  }

  protected categoryBadge(c: string): string {
    const m: Record<string, string> = { dispute: 'badge-red', card: 'badge-amber', loans: 'badge-green', account: 'badge-indigo', general: 'badge', other: 'badge' };
    return m[c.toLowerCase()] ?? 'badge';
  }

  protected openTicket(ticket: GetAdminTicketDto): void {
    this.activeTicket.set(ticket);
    this.replyText.set('');
    this.error.set('');
    this.success.set('');
  }

  protected isClosed(t: GetAdminTicketDto): boolean {
    return t.ticketStatus.toLowerCase() === 'closed';
  }

  protected sendReply(): void {
    const ticket = this.activeTicket();
    if (!ticket || !this.replyText().trim()) return;
    this.error.set(''); this.success.set('');
    this.replying.set(true);
    this.adminSvc.replyToTicket({ ticketId: ticket.id, message: this.replyText().trim() }).subscribe({
      next: res => {
        this.replying.set(false);
        if (res.status < 300) {
          this.replyText.set('');
          this.success.set('Reply sent.');
          this.ticketsRes.reload();
        } else { this.error.set(res.message ?? 'Failed.'); }
      },
      error: () => { this.replying.set(false); this.error.set('Request failed.'); }
    });
  }

  protected closeTicket(): void {
    const ticket = this.activeTicket();
    if (!ticket) return;
    this.error.set(''); this.success.set('');
    this.closing.set(true);
    this.adminSvc.closeTicket(ticket.id).subscribe({
      next: res => {
        this.closing.set(false);
        if (res.status < 300) {
          this.success.set('Ticket closed.');
          this.activeTicket.set(null);
          this.ticketsRes.reload();
        } else { this.error.set(res.message ?? 'Failed.'); }
      },
      error: () => { this.closing.set(false); this.error.set('Request failed.'); }
    });
  }
}
