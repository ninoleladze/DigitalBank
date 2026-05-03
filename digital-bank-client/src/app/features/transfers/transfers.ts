import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { AccountService } from '../../core/services/account.service';
import { TransactionService } from '../../core/services/transaction.service';
import { BeneficiaryService } from '../../core/services/beneficiary.service';
import { environment } from '../../../environments/environment';
import type { GetAccountDto } from '../../core/models/account.model';
import type { GetTransactionDto } from '../../core/models/transaction.model';
import type { GetBeneficiaryDto } from '../../core/models/beneficiary.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

type Tab = 'history' | 'deposit' | 'withdraw' | 'transfer' | 'send';

const ALL_TABS: { id: Tab; label: string }[] = [
  { id: 'history',  label: 'History' },
  { id: 'deposit',  label: 'Deposit' },
  { id: 'withdraw', label: 'Withdraw' },
  { id: 'transfer', label: 'Transfer' },
  { id: 'send',     label: 'Send' }
];

const API = environment.apiUrl;

@Component({
  selector: 'app-transfers',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, FormsModule],
  templateUrl: './transfers.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TransfersComponent {
  protected auth           = inject(AuthService);
  private accountSvc       = inject(AccountService);
  private transactionSvc   = inject(TransactionService);
  private beneficiarySvc   = inject(BeneficiaryService);

  private accountsRes = httpResource<ApiResult<GetAccountDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Accounts` : undefined
  );
  private transactionsRes = httpResource<ApiResult<GetTransactionDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Transactions` : undefined
  );
  private beneficiariesRes = httpResource<ApiResult<GetBeneficiaryDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Beneficiaries` : undefined
  );

  protected accounts      = computed(() => this.accountsRes.value()?.value      ?? []);
  protected transactions  = computed(() => this.transactionsRes.value()?.value  ?? []);
  protected beneficiaries = computed(() => this.beneficiariesRes.value()?.value ?? []);
  protected txLoading     = computed(() => this.transactionsRes.isLoading());

  protected activeTab = signal<Tab>('history');
  protected readonly tabs = ALL_TABS;

  protected depAccountId  = signal(0);
  protected depAmount     = signal(0);
  protected depDesc       = signal('');
  protected depLoading    = signal(false);
  protected depError      = signal('');
  protected depSuccess    = signal('');

  protected wdAccountId   = signal(0);
  protected wdAmount      = signal(0);
  protected wdDesc        = signal('');
  protected wdLoading     = signal(false);
  protected wdError       = signal('');
  protected wdSuccess     = signal('');

  protected trFromId      = signal(0);
  protected trToId        = signal(0);
  protected trAmount      = signal(0);
  protected trDesc        = signal('');
  protected trLoading     = signal(false);
  protected trError       = signal('');
  protected trSuccess     = signal('');

  protected snFromId      = signal(0);
  protected snBenId       = signal(0);
  protected snAmount      = signal(0);
  protected snDesc        = signal('');
  protected snLoading     = signal(false);
  protected snError       = signal('');
  protected snSuccess     = signal('');

  protected txIcon(type: string): string {
    return ({ transfer: '⇄', deposit: '↓', withdrawal: '↑', payment: '⊙' } as Record<string, string>)[type.toLowerCase()] ?? '·';
  }

  protected txColor(type: string): string {
    return ({ deposit: '#34d399', transfer: '#818cf8', withdrawal: '#f87171', payment: '#fb923c' } as Record<string, string>)[type.toLowerCase()] ?? 'rgba(255,255,255,0.5)';
  }

  protected txBg(type: string): string {
    return ({ deposit: 'rgba(16,185,129,0.12)', transfer: 'rgba(99,102,241,0.12)', withdrawal: 'rgba(239,68,68,0.12)', payment: 'rgba(251,146,60,0.12)' } as Record<string, string>)[type.toLowerCase()] ?? 'rgba(255,255,255,0.06)';
  }

  protected isCredit(tx: GetTransactionDto): boolean {
    return tx.transactionType.toLowerCase() === 'deposit';
  }

  protected toAccounts(fromId: number): GetAccountDto[] {
    return this.accounts().filter(a => a.id !== fromId);
  }

  protected doDeposit(): void {
    this.depError.set('');
    this.depSuccess.set('');
    if (!this.depAccountId() || !this.depAmount()) { this.depError.set('Please fill all required fields.'); return; }
    this.depLoading.set(true);
    this.transactionSvc.deposit({ accountId: this.depAccountId(), amount: this.depAmount(), description: this.depDesc() || undefined }).subscribe({
      next: res => {
        this.depLoading.set(false);
        if (res.value) {
          this.depSuccess.set('Deposit successful.');
          this.depAmount.set(0); this.depDesc.set('');
          this.transactionsRes.reload(); this.accountsRes.reload();
        } else { this.depError.set(res.message ?? 'Deposit failed.'); }
      },
      error: () => { this.depLoading.set(false); this.depError.set('Request failed.'); }
    });
  }

  protected doWithdraw(): void {
    this.wdError.set('');
    this.wdSuccess.set('');
    if (!this.wdAccountId() || !this.wdAmount()) { this.wdError.set('Please fill all required fields.'); return; }
    this.wdLoading.set(true);
    this.transactionSvc.withdraw({ accountId: this.wdAccountId(), amount: this.wdAmount(), description: this.wdDesc() || undefined }).subscribe({
      next: res => {
        this.wdLoading.set(false);
        if (res.value) {
          this.wdSuccess.set('Withdrawal successful.');
          this.wdAmount.set(0); this.wdDesc.set('');
          this.transactionsRes.reload(); this.accountsRes.reload();
        } else { this.wdError.set(res.message ?? 'Withdrawal failed.'); }
      },
      error: () => { this.wdLoading.set(false); this.wdError.set('Request failed.'); }
    });
  }

  protected doTransfer(): void {
    this.trError.set('');
    this.trSuccess.set('');
    if (!this.trFromId() || !this.trToId() || !this.trAmount()) { this.trError.set('Please fill all required fields.'); return; }
    if (this.trFromId() === this.trToId()) { this.trError.set('From and To accounts must differ.'); return; }
    this.trLoading.set(true);
    this.transactionSvc.transfer({ fromAccountId: this.trFromId(), toAccountId: this.trToId(), amount: this.trAmount(), note: this.trDesc() || undefined }).subscribe({
      next: res => {
        this.trLoading.set(false);
        if (res.value) {
          this.trSuccess.set('Transfer successful.');
          this.trAmount.set(0); this.trDesc.set('');
          this.transactionsRes.reload(); this.accountsRes.reload();
        } else { this.trError.set(res.message ?? 'Transfer failed.'); }
      },
      error: () => { this.trLoading.set(false); this.trError.set('Request failed.'); }
    });
  }

  protected doSend(): void {
    this.snError.set('');
    this.snSuccess.set('');
    if (!this.snFromId() || !this.snBenId() || !this.snAmount()) { this.snError.set('Please fill all required fields.'); return; }
    const ben = this.beneficiaries().find(b => b.id === this.snBenId());
    if (!ben) { this.snError.set('Selected beneficiary not found.'); return; }
    this.snLoading.set(true);
    this.transactionSvc.send({ fromAccountId: this.snFromId(), toAccountNumber: ben.accountNumber, amount: this.snAmount(), note: this.snDesc() || undefined }).subscribe({
      next: res => {
        this.snLoading.set(false);
        if (res.value) {
          this.snSuccess.set('Payment sent.');
          this.snAmount.set(0); this.snDesc.set('');
          this.transactionsRes.reload(); this.accountsRes.reload();
        } else { this.snError.set(res.message ?? 'Send failed.'); }
      },
      error: () => { this.snLoading.set(false); this.snError.set('Request failed.'); }
    });
  }
}
