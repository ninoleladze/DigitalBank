import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import type { GetAccountDto } from '../../../../core/models/account.model';

@Component({
  selector: 'app-account-overview',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './account-overview.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AccountOverviewComponent {
  accounts = input<GetAccountDto[]>([]);
  loading  = input(false);

  protected gradient(type: string): string {
    return ({
      checking:   'linear-gradient(135deg,rgba(99,102,241,0.22),rgba(139,92,246,0.1))',
      savings:    'linear-gradient(135deg,rgba(16,185,129,0.22),rgba(5,150,105,0.1))',
      investment: 'linear-gradient(135deg,rgba(251,146,60,0.22),rgba(245,158,11,0.1))',
    } as Record<string,string>)[type.toLowerCase()] ?? 'rgba(255,255,255,0.05)';
  }

  protected statusColor(s: string): string {
    return ({ active:'#10b981', suspended:'#f59e0b', closed:'#6b7280' } as Record<string,string>)[s.toLowerCase()] ?? '#9ca3af';
  }
}
