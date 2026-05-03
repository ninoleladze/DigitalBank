import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { CardService } from '../../core/services/card.service';
import { AccountService } from '../../core/services/account.service';
import { environment } from '../../../environments/environment';
import type { GetCardDto } from '../../core/models/card.model';
import type { GetAccountDto } from '../../core/models/account.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-cards',
  standalone: true,
  imports: [DatePipe, DecimalPipe, FormsModule],
  templateUrl: './cards.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CardsComponent {
  protected auth      = inject(AuthService);
  private cardSvc     = inject(CardService);
  private accountSvc  = inject(AccountService);

  private cardsRes = httpResource<ApiResult<GetCardDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Cards` : undefined
  );
  private accountsRes = httpResource<ApiResult<GetAccountDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Accounts` : undefined
  );

  protected cards    = computed(() => this.cardsRes.value()?.value    ?? []);
  protected accounts = computed(() => this.accountsRes.value()?.value ?? []);
  protected loading  = computed(() => this.cardsRes.isLoading());

  protected showIssueForm   = signal(false);
  protected issuing         = signal(false);
  protected error           = signal('');
  protected success         = signal('');

  protected selectedAccount = signal(0);
  protected cardType        = signal('Debit');

  protected editingLimitId = signal<number | null>(null);
  protected limitInput     = signal(0);
  protected limitLoading   = signal(false);

  protected statusBadge(status: string): string {
    const map: Record<string, string> = { active: 'badge-green', blocked: 'badge-red', inactive: 'badge-amber' };
    return map[status.toLowerCase()] ?? 'badge-indigo';
  }

  protected typeBadge(type: string): string {
    const map: Record<string, string> = { debit: 'badge-indigo', credit: 'badge-green', prepaid: 'badge-amber' };
    return map[type.toLowerCase()] ?? 'badge-indigo';
  }

  protected cardGradient(type: string): string {
    const map: Record<string, string> = {
      debit:   'linear-gradient(135deg,rgba(99,102,241,0.25),rgba(79,70,229,0.12))',
      credit:  'linear-gradient(135deg,rgba(16,185,129,0.22),rgba(5,150,105,0.1))',
      prepaid: 'linear-gradient(135deg,rgba(245,158,11,0.22),rgba(234,88,12,0.1))'
    };
    return map[type.toLowerCase()] ?? 'rgba(255,255,255,0.04)';
  }

  protected maskCard(number: string): string {
    const last4 = number.slice(-4);
    return `•••• •••• •••• ${last4}`;
  }

  protected issueCard(): void {
    this.error.set('');
    this.success.set('');
    if (!this.selectedAccount()) { this.error.set('Please select an account.'); return; }
    this.issuing.set(true);

    this.cardSvc.issue({ accountId: this.selectedAccount(), cardType: this.cardType() }).subscribe({
      next: res => {
        this.issuing.set(false);
        if (res.value) {
          this.showIssueForm.set(false);
          this.selectedAccount.set(0);
          this.cardType.set('Debit');
          this.success.set('Card issued successfully.');
          this.cardsRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to issue card.');
        }
      },
      error: () => { this.issuing.set(false); this.error.set('Request failed.'); }
    });
  }

  protected activateCard(id: number): void {
    this.error.set(''); this.success.set('');
    this.cardSvc.activate(id).subscribe({
      next: () => { this.success.set('Card activated.'); this.cardsRes.reload(); },
      error: () => this.error.set('Failed to activate card.')
    });
  }

  protected blockCard(id: number): void {
    this.error.set(''); this.success.set('');
    this.cardSvc.block(id).subscribe({
      next: () => { this.success.set('Card blocked.'); this.cardsRes.reload(); },
      error: () => this.error.set('Failed to block card.')
    });
  }

  protected unblockCard(id: number): void {
    this.error.set(''); this.success.set('');
    this.cardSvc.unblock(id).subscribe({
      next: () => { this.success.set('Card unblocked.'); this.cardsRes.reload(); },
      error: () => this.error.set('Failed to unblock card.')
    });
  }

  protected startEditLimit(card: GetCardDto): void {
    this.editingLimitId.set(card.id);
    this.limitInput.set(card.dailyLimit);
  }

  protected cancelEditLimit(): void {
    this.editingLimitId.set(null);
    this.limitInput.set(0);
  }

  protected saveLimit(cardId: number): void {
    this.error.set(''); this.success.set('');
    if (this.limitInput() <= 0) { this.error.set('Limit must be positive.'); return; }
    this.limitLoading.set(true);
    this.cardSvc.setLimit({ cardId, dailyLimit: this.limitInput() }).subscribe({
      next: () => {
        this.limitLoading.set(false);
        this.editingLimitId.set(null);
        this.success.set('Daily limit updated.');
        this.cardsRes.reload();
      },
      error: () => { this.limitLoading.set(false); this.error.set('Failed to update limit.'); }
    });
  }
}
