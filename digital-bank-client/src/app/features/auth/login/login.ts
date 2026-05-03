import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  inject,
  signal
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { animate, stagger } from 'animejs';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoginComponent implements AfterViewInit {
  private auth   = inject(AuthService);
  private router = inject(Router);
  private el     = inject(ElementRef<HTMLElement>);

  protected email     = signal('');
  protected password  = signal('');
  protected firstName = signal('');
  protected lastName  = signal('');
  protected code      = signal('');
  protected loading   = signal(false);
  protected error     = signal('');
  protected tab       = signal<'login' | 'register' | 'verify'>('login');

  ngAfterViewInit() {
    const card = this.el.nativeElement.querySelector('.login-card') as HTMLElement | null;
    if (card) {
      animate(card, { opacity: [0, 1], translateY: [36, 0], duration: 750, ease: 'easeOutExpo' });
    }
    animate(this.el.nativeElement.querySelectorAll('.anim-field'), {
      opacity:    [0, 1],
      translateY: [10, 0],
      duration:   480,
      delay:      stagger(65, { start: 180 }),
      ease:       'easeOutCubic'
    });
  }

  protected setTab(t: 'login' | 'register') {
    this.tab.set(t);
    this.error.set('');
  }

  protected submit() {
    this.error.set('');
    this.loading.set(true);
    const currentTab = this.tab();

    (currentTab === 'login'
      ? this.auth.login({ email: this.email(), password: this.password() })
      : currentTab === 'register'
      ? this.auth.register({ firstName: this.firstName(), lastName: this.lastName(), email: this.email(), password: this.password() })
      : this.auth.verifyEmail({ email: this.email(), code: this.code() })
    ).subscribe({
      next: () => {
        this.loading.set(false);
        if (currentTab === 'register') {
          this.tab.set('verify');
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: err => {
        this.error.set(err?.error?.message ?? 'Something went wrong. Please try again.');
        this.loading.set(false);
      }
    });
  }
}
