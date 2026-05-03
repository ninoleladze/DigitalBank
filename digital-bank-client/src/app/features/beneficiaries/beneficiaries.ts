import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal
} from '@angular/core';
import { httpResource } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { BeneficiaryService } from '../../core/services/beneficiary.service';
import { environment } from '../../../environments/environment';
import type { GetBeneficiaryDto } from '../../core/models/beneficiary.model';

interface ApiResult<T> { status: number; message: string | null; value: T | null; }

const API = environment.apiUrl;

@Component({
  selector: 'app-beneficiaries',
  standalone: true,
  imports: [],
  templateUrl: './beneficiaries.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BeneficiariesComponent {
  protected auth = inject(AuthService);
  private beneficiarySvc = inject(BeneficiaryService);

  private beneficiariesRes = httpResource<ApiResult<GetBeneficiaryDto[]>>(
    () => this.auth.isLoggedIn() ? `${API}/api/Beneficiaries` : undefined
  );

  protected beneficiaries = computed(() => this.beneficiariesRes.value()?.value ?? []);
  protected loading = computed(() => this.beneficiariesRes.isLoading());

  protected showAddForm = signal(false);
  protected adding = signal(false);
  protected error = signal('');
  protected success = signal('');

  protected accountNumber = signal('');
  protected nickname = signal('');

  protected initials(fullName: string): string {
    return fullName
      .split(' ')
      .slice(0, 2)
      .map(p => p[0] ?? '')
      .join('')
      .toUpperCase();
  }

  protected maskAccount(number: string): string {
    return `•••• •••• ${number.slice(-4)}`;
  }

  protected addBeneficiary(): void {
    this.error.set('');
    this.success.set('');
    if (!this.accountNumber().trim()) { this.error.set('Account number is required.'); return; }
    if (!this.nickname().trim()) { this.error.set('Nickname is required.'); return; }
    this.adding.set(true);
    this.beneficiarySvc.add({ accountNumber: this.accountNumber().trim(), nickname: this.nickname().trim() }).subscribe({
      next: res => {
        this.adding.set(false);
        if (res.value || res.status < 300) {
          this.success.set('Beneficiary added.');
          this.showAddForm.set(false);
          this.accountNumber.set('');
          this.nickname.set('');
          this.beneficiariesRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to add beneficiary.');
        }
      },
      error: () => { this.adding.set(false); this.error.set('Request failed.'); }
    });
  }

  protected removeBeneficiary(id: number): void {
    this.error.set('');
    this.success.set('');
    this.beneficiarySvc.remove(id).subscribe({
      next: res => {
        if (res.status < 300 || res.value === null) {
          this.success.set('Beneficiary removed.');
          this.beneficiariesRes.reload();
        } else {
          this.error.set(res.message ?? 'Failed to remove.');
        }
      },
      error: () => this.error.set('Request failed.')
    });
  }
}
