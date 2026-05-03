import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { LoanService } from '../../core/services/loan.service';
import { environment } from '../../../environments/environment';
import type { GetLoanDto } from '../../core/models/loan.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-loans',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, DecimalPipe, FormsModule],
  templateUrl: './loans.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoansComponent {
  protected auth    = inject(AuthService);
  private loanSvc   = inject(LoanService);

  private loansRes = httpResource<ApiResult<GetLoanDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Loans` : undefined
  );

  protected loans   = computed(() => this.loansRes.value()?.value ?? []);
  protected loading = computed(() => this.loansRes.isLoading());

  protected showApplyForm = signal(false);
  protected applying      = signal(false);
  protected error         = signal('');
  protected success       = signal('');

  protected loanType   = signal('Personal');
  protected amount     = signal(0);
  protected termMonths = signal(12);

  protected paymentInputs = signal<Record<number, number>>({});
  protected payingId      = signal<number | null>(null);

  protected statusBadge(status: string): string {
    const map: Record<string, string> = {
      active:    'badge-green',
      pending:   'badge-amber',
      paid:      'badge-indigo',
      defaulted: 'badge-red',
      closed:    'badge-red'
    };
    return map[status.toLowerCase()] ?? 'badge-indigo';
  }

  protected progressPct(loan: GetLoanDto): number {
    if (loan.principalAmount <= 0) return 0;
    const paid = loan.principalAmount - loan.remainingBalance;
    return Math.min(100, Math.max(0, (paid / loan.principalAmount) * 100));
  }

  protected getPaymentInput(loanId: number): number {
    return this.paymentInputs()[loanId] ?? 0;
  }

  protected setPaymentInput(loanId: number, value: number): void {
    this.paymentInputs.update(current => ({ ...current, [loanId]: value }));
  }

  protected applyLoan(): void {
    this.error.set('');
    this.success.set('');
    if (!this.amount() || this.amount() <= 0) { this.error.set('Please enter a valid amount.'); return; }
    this.applying.set(true);

    this.loanSvc.apply({ loanType: this.loanType(), principalAmount: this.amount(), termMonths: this.termMonths() }).subscribe({
      next: res => {
        this.applying.set(false);
        if (res.value) {
          this.showApplyForm.set(false);
          this.loanType.set('Personal');
          this.amount.set(0);
          this.termMonths.set(12);
          this.success.set('Loan application submitted.');
          this.loansRes.reload();
        } else {
          this.error.set(res.message ?? 'Application failed.');
        }
      },
      error: () => { this.applying.set(false); this.error.set('Request failed.'); }
    });
  }

  protected makePayment(loanId: number): void {
    const amt = this.getPaymentInput(loanId);
    this.error.set('');
    this.success.set('');
    if (!amt || amt <= 0) { this.error.set('Enter a valid payment amount.'); return; }
    this.payingId.set(loanId);

    this.loanSvc.makePayment({ loanId, amount: amt }).subscribe({
      next: res => {
        this.payingId.set(null);
        if (res.status < 300) {
          this.success.set('Payment recorded.');
          this.setPaymentInput(loanId, 0);
          this.loansRes.reload();
        } else {
          this.error.set(res.message ?? 'Payment failed.');
        }
      },
      error: () => { this.payingId.set(null); this.error.set('Request failed.'); }
    });
  }
}
