import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { StandingOrderService } from '../../core/services/standing-order.service';
import { environment } from '../../../environments/environment';
import type { GetStandingOrderDto } from '../../core/models/standing-order.model';
import type { GetAccountDto } from '../../core/models/account.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-standing-orders',
  standalone: true,
  imports: [DatePipe, CurrencyPipe],
  templateUrl: './standing-orders.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StandingOrdersComponent {
  protected auth = inject(AuthService);
  private standingOrderSvc = inject(StandingOrderService);

  private ordersRes = httpResource<ApiResult<GetStandingOrderDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/StandingOrders` : undefined
  );
  private accountsRes = httpResource<ApiResult<GetAccountDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Accounts` : undefined
  );

  protected orders = computed(() => this.ordersRes.value()?.value ?? []);
  protected accounts = computed(() => this.accountsRes.value()?.value ?? []);
  protected loading = computed(() => this.ordersRes.isLoading());

  protected showCreateForm = signal(false);
  protected creating = signal(false);
  protected error = signal('');
  protected success = signal('');

  protected soAccountId = signal(0);
  protected soToAccount = signal('');
  protected soAmount = signal(0);
  protected soDesc = signal('');
  protected soFrequency = signal('Monthly');
  protected soStartDate = signal('');

  protected readonly frequencies = ['Daily', 'Weekly', 'Monthly', 'Quarterly', 'Annually'];

  protected frequencyBadge(freq: string): string {
    const map: Record<string, string> = {
      daily: 'badge-red',
      weekly: 'badge-amber',
      monthly: 'badge-green',
      quarterly: 'badge-indigo',
      annually: 'badge-indigo'
    };
    return map[freq.toLowerCase()] ?? 'badge';
  }

  protected maskAccount(number: string): string {
    return `•••• ${number.slice(-4)}`;
  }

  protected createOrder(): void {
    this.error.set('');
    this.success.set('');
    if (!this.soAccountId()) { this.error.set('Please select an account.'); return; }
    if (!this.soToAccount().trim()) { this.error.set('Destination account number is required.'); return; }
    if (this.soAmount() <= 0) { this.error.set('Amount must be greater than zero.'); return; }
    if (!this.soStartDate()) { this.error.set('Start date is required.'); return; }
    this.creating.set(true);
    this.standingOrderSvc.create({
      accountId: this.soAccountId(),
      toAccountNumber: this.soToAccount().trim(),
      amount: this.soAmount(),
      description: this.soDesc().trim() || undefined,
      frequency: this.soFrequency(),
      startDate: this.soStartDate()
    }).subscribe({
      next: res => {
        this.creating.set(false);
        if (res.value || res.status < 300) {
          this.success.set('Standing order created.');
          this.showCreateForm.set(false);
          this.soAccountId.set(0);
          this.soToAccount.set('');
          this.soAmount.set(0);
          this.soDesc.set('');
          this.soFrequency.set('Monthly');
          this.soStartDate.set('');
          this.ordersRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to create standing order.');
        }
      },
      error: () => { this.creating.set(false); this.error.set('Request failed.'); }
    });
  }

  protected cancelOrder(id: number): void {
    this.error.set('');
    this.success.set('');
    this.standingOrderSvc.cancel(id).subscribe({
      next: res => {
        if (res.status < 300 || res.value === null) {
          this.success.set('Standing order cancelled.');
          this.ordersRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to cancel.');
        }
      },
      error: () => this.error.set('Request failed.')
    });
  }
}
