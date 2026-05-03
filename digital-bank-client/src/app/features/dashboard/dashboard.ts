import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { environment } from '../../../environments/environment';
import type { GetAccountDto } from '../../core/models/account.model';
import type { GetTransactionDto } from '../../core/models/transaction.model';
import { BalanceCardComponent } from './components/balance-card/balance-card';
import { StatCardComponent } from './components/stat-card/stat-card';
import { RecentTransactionsComponent } from './components/recent-transactions/recent-transactions';
import { AccountOverviewComponent } from './components/account-overview/account-overview';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [BalanceCardComponent, StatCardComponent, RecentTransactionsComponent, AccountOverviewComponent],
  templateUrl: './dashboard.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DashboardComponent {
  protected auth = inject(AuthService);

  private accountsRes = httpResource<ApiResult<GetAccountDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Accounts` : undefined
  );
  private transactionsRes = httpResource<ApiResult<GetTransactionDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Transactions` : undefined
  );

  protected accounts     = computed(() => this.accountsRes.value()?.value     ?? []);
  protected transactions = computed(() => this.transactionsRes.value()?.value ?? []);

  protected accountsLoading     = computed(() => this.accountsRes.isLoading());
  protected transactionsLoading = computed(() => this.transactionsRes.isLoading());

  protected totalBalance = computed(() =>
    this.accounts().reduce((s, a) => s + a.balance, 0)
  );
}
