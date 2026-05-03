import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { Router } from '@angular/router';
import type { GetTransactionDto } from '../../../../core/models/transaction.model';

@Component({
  selector: 'app-recent-transactions',
  standalone: true,
  imports: [DatePipe, CurrencyPipe],
  templateUrl: './recent-transactions.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RecentTransactionsComponent {
  protected router = inject(Router);

  transactions = input<GetTransactionDto[]>([]);
  loading      = input(false);

  protected icon(type: string): string {
    return ({ transfer: '⇄', deposit: '↓', withdrawal: '↑', payment: '⊙' } as Record<string,string>)[type.toLowerCase()] ?? '·';
  }

  protected color(type: string): string {
    return ({ deposit: '#34d399', transfer: '#818cf8', withdrawal: '#f87171', payment: '#fb923c' } as Record<string,string>)[type.toLowerCase()] ?? 'rgba(255,255,255,0.5)';
  }

  protected bg(type: string): string {
    return ({ deposit: 'rgba(16,185,129,0.12)', transfer: 'rgba(99,102,241,0.12)', withdrawal: 'rgba(239,68,68,0.12)', payment: 'rgba(251,146,60,0.12)' } as Record<string,string>)[type.toLowerCase()] ?? 'rgba(255,255,255,0.06)';
  }

  protected isCredit(tx: GetTransactionDto): boolean {
    return tx.transactionType.toLowerCase() === 'deposit';
  }

  protected delay(i: number): string { return `${i * 55}ms`; }
}
