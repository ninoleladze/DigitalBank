import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input
} from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { Router } from '@angular/router';
import { GlassGlowDirective } from '../../../../core/directives/glass-glow.directive';
import { AuthService } from '../../../../core/services/auth.service';
import type { GetAccountDto } from '../../../../core/models/account.model';

@Component({
  selector: 'app-balance-card',
  standalone: true,
  imports: [GlassGlowDirective, CurrencyPipe],
  templateUrl: './balance-card.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BalanceCardComponent {
  private auth   = inject(AuthService);
  protected router = inject(Router);

  accounts = input<GetAccountDto[]>([]);
  loading  = input(false);

  protected user           = computed(() => this.auth.currentUser());
  protected totalBalance   = computed(() => this.accounts().reduce((s, a) => s + a.balance, 0));
  protected primaryAccount = computed(() => this.accounts()[0] ?? null);
}
