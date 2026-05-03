import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { AdminService } from '../../../core/services/admin.service';
import { environment } from '../../../../environments/environment';
import type { GetAdminLoanDto } from '../../../core/models/admin.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }
const API = environment.apiUrl;

@Component({
  selector: 'app-admin-loans',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, DecimalPipe],
  templateUrl: './admin-loans.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminLoansComponent {
  protected auth   = inject(AuthService);
  private adminSvc = inject(AdminService);

  private loansRes = httpResource<ApiResult<GetAdminLoanDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Admin/loans` : undefined
  );

  protected loans   = computed(() => this.loansRes.value()?.value ?? []);
  protected loading = computed(() => this.loansRes.isLoading());
  protected pending = computed(() => this.loans().filter(l => l.loanStatus.toLowerCase() === 'pending'));
  protected others  = computed(() => this.loans().filter(l => l.loanStatus.toLowerCase() !== 'pending'));

  protected actionId = signal<number | null>(null);
  protected error    = signal('');
  protected success  = signal('');

  protected statusBadge(s: string): string {
    const m: Record<string, string> = { active: 'badge-green', pending: 'badge-amber', paidoff: 'badge-indigo', defaulted: 'badge-red' };
    return m[s.toLowerCase()] ?? 'badge';
  }

  protected typeBadge(t: string): string {
    const m: Record<string, string> = { mortgage: 'badge-indigo', auto: 'badge-green', business: 'badge-amber', personal: 'badge' };
    return m[t.toLowerCase()] ?? 'badge';
  }

  protected progressPct(loan: GetAdminLoanDto): number {
    if (loan.totalAmount <= 0) return 0;
    const paid = loan.totalAmount - loan.remainingBalance;
    return Math.min(100, Math.max(0, (paid / loan.totalAmount) * 100));
  }

  protected approveLoan(id: number): void {
    this.error.set(''); this.success.set('');
    this.actionId.set(id);
    this.adminSvc.approveLoan(id).subscribe({
      next: res => {
        this.actionId.set(null);
        if (res.status < 300) { this.success.set('Loan approved and activated.'); this.loansRes.reload(); }
        else { this.error.set(res.message ?? 'Failed.'); }
      },
      error: () => { this.actionId.set(null); this.error.set('Request failed.'); }
    });
  }

  protected rejectLoan(id: number): void {
    this.error.set(''); this.success.set('');
    this.actionId.set(id);
    this.adminSvc.rejectLoan(id).subscribe({
      next: res => {
        this.actionId.set(null);
        if (res.status < 300) { this.success.set('Loan application rejected.'); this.loansRes.reload(); }
        else { this.error.set(res.message ?? 'Failed.'); }
      },
      error: () => { this.actionId.set(null); this.error.set('Request failed.'); }
    });
  }
}
