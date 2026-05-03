import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { AccountService } from '../../core/services/account.service';
import { environment } from '../../../environments/environment';
import type { GetAccountDto } from '../../core/models/account.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-accounts',
  standalone: true,
  imports: [CurrencyPipe, FormsModule],
  templateUrl: './accounts.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AccountsComponent {
  protected auth    = inject(AuthService);
  private accountSvc = inject(AccountService);

  private accountsRes = httpResource<ApiResult<GetAccountDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Accounts` : undefined
  );

  protected accounts = computed(() => this.accountsRes.value()?.value ?? []);
  protected loading  = computed(() => this.accountsRes.isLoading());

  protected showCreateForm = signal(false);
  protected creating       = signal(false);
  protected error          = signal('');
  protected success        = signal('');

  protected newType     = signal('Checking');
  protected newCurrency = signal('USD');

  protected accountTypeBadge(type: string): string {
    const map: Record<string, string> = {
      checking:   'badge-indigo',
      savings:    'badge-green',
      investment: 'badge-amber'
    };
    return map[type.toLowerCase()] ?? 'badge-indigo';
  }

  protected accountGradient(type: string): string {
    const map: Record<string, string> = {
      checking:   'linear-gradient(135deg,rgba(99,102,241,0.18),rgba(139,92,246,0.08))',
      savings:    'linear-gradient(135deg,rgba(16,185,129,0.18),rgba(5,150,105,0.08))',
      investment: 'linear-gradient(135deg,rgba(251,146,60,0.18),rgba(245,158,11,0.08))'
    };
    return map[type.toLowerCase()] ?? 'rgba(255,255,255,0.04)';
  }

  protected statusBadge(status: string): string {
    const map: Record<string, string> = {
      active:    'badge-green',
      suspended: 'badge-amber',
      closed:    'badge-red'
    };
    return map[status.toLowerCase()] ?? 'badge-indigo';
  }

  protected createAccount(): void {
    this.error.set('');
    this.success.set('');
    this.creating.set(true);

    this.accountSvc.create({ accountType: this.newType(), currencyCode: this.newCurrency() }).subscribe({
      next: res => {
        this.creating.set(false);
        if (res.value) {
          this.showCreateForm.set(false);
          this.newType.set('Checking');
          this.newCurrency.set('USD');
          this.success.set('Account created successfully.');
          this.accountsRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to create account.');
        }
      },
      error: () => {
        this.creating.set(false);
        this.error.set('Request failed. Please try again.');
      }
    });
  }

  protected closeAccount(id: number): void {
    this.error.set('');
    this.success.set('');

    this.accountSvc.close(id).subscribe({
      next: res => {
        if (res.status === 200 || res.status === 204 || !res.message) {
          this.success.set('Account closed.');
          this.accountsRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to close account.');
        }
      },
      error: () => this.error.set('Request failed. Please try again.')
    });
  }
}
