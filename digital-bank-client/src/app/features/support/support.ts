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
import { SupportService } from '../../core/services/support.service';
import { environment } from '../../../environments/environment';
import type { GetTicketDto } from '../../core/models/support.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-support',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './support.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SupportComponent {
  protected auth = inject(AuthService);
  private supportSvc = inject(SupportService);

  private ticketsRes = httpResource<ApiResult<GetTicketDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Support` : undefined
  );

  protected tickets = computed(() => this.ticketsRes.value()?.value ?? []);
  protected loading = computed(() => this.ticketsRes.isLoading());

  protected activeTicketId = signal<number | null>(null);
  protected activeTicket = signal<GetTicketDto | null>(null);
  protected loadingTicket = signal(false);

  protected showCreateForm = signal(false);
  protected creating = signal(false);
  protected error = signal('');
  protected success = signal('');

  protected subject = signal('');
  protected category = signal('General');
  protected message = signal('');

  protected replyText = signal('');
  protected replying = signal(false);

  protected readonly categories = ['General', 'Dispute', 'Card', 'Loans', 'Account', 'Other'];

  protected statusBadge(status: string): string {
    const map: Record<string, string> = {
      open: 'badge-green',
      inprogress: 'badge-amber',
      'in progress': 'badge-amber',
      closed: 'badge-red',
      resolved: 'badge-indigo'
    };
    return map[status.toLowerCase()] ?? 'badge';
  }

  protected categoryBadge(cat: string): string {
    const map: Record<string, string> = {
      general: 'badge-indigo',
      dispute: 'badge-red',
      card: 'badge-amber',
      loans: 'badge-green',
      account: 'badge-indigo',
      other: 'badge'
    };
    return map[cat.toLowerCase()] ?? 'badge';
  }

  protected isClosed(ticket: GetTicketDto): boolean {
    return ticket.ticketStatus.toLowerCase() === 'closed' || ticket.ticketStatus.toLowerCase() === 'resolved';
  }

  protected createTicket(): void {
    this.error.set('');
    this.success.set('');
    if (!this.subject().trim()) { this.error.set('Subject is required.'); return; }
    if (!this.message().trim()) { this.error.set('Message is required.'); return; }
    this.creating.set(true);
    this.supportSvc.create({
      subject: this.subject().trim(),
      category: this.category(),
      message: this.message().trim()
    }).subscribe({
      next: res => {
        this.creating.set(false);
        if (res.value || res.status < 300) {
          this.success.set('Ticket created.');
          this.showCreateForm.set(false);
          this.subject.set('');
          this.category.set('General');
          this.message.set('');
          this.ticketsRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to create ticket.');
        }
      },
      error: () => { this.creating.set(false); this.error.set('Request failed.'); }
    });
  }

  protected openTicket(id: number): void {
    this.activeTicketId.set(id);
    this.loadingTicket.set(true);
    this.activeTicket.set(null);
    this.supportSvc.getById(id).subscribe({
      next: res => {
        this.loadingTicket.set(false);
        this.activeTicket.set(res.value);
      },
      error: () => { this.loadingTicket.set(false); }
    });
  }

  protected sendReply(): void {
    const ticketId = this.activeTicketId();
    if (!ticketId || !this.replyText().trim()) return;
    this.replying.set(true);
    this.supportSvc.addMessage({ ticketId, message: this.replyText().trim() }).subscribe({
      next: () => {
        this.replying.set(false);
        this.replyText.set('');
        this.openTicket(ticketId);
      },
      error: () => { this.replying.set(false); }
    });
  }

  protected closeTicket(id: number): void {
    this.supportSvc.close(id).subscribe({
      next: () => {
        this.activeTicket.set(null);
        this.activeTicketId.set(null);
        this.ticketsRes.reload();
      },
      error: () => {}
    });
  }
}
