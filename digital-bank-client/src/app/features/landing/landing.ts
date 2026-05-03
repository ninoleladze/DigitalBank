import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  inject,
  OnDestroy,
  signal
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { animate, stagger } from 'animejs';

interface AnimationStrategy {
  selector: string;
  props: Record<string, unknown>;
}

const SECTION_STRATEGIES: Record<string, AnimationStrategy> = {
  hero: {
    selector: '.hero-anim',
    props: { opacity: [0, 1], translateY: [32, 0], duration: 750, ease: 'easeOutExpo' }
  },
  features: {
    selector: '.feature-card',
    props: { opacity: [0, 1], translateY: [28, 0], scale: [0.97, 1], duration: 550, ease: 'easeOutExpo' }
  },
  stats: {
    selector: '.stat-item',
    props: { opacity: [0, 1], translateY: [20, 0], duration: 500, ease: 'easeOutCubic' }
  },
  deals: {
    selector: '.deal-card',
    props: { opacity: [0, 1], translateY: [28, 0], scale: [0.97, 1], duration: 550, ease: 'easeOutExpo' }
  },
  about: {
    selector: '.about-anim',
    props: { opacity: [0, 1], translateX: [-20, 0], duration: 600, ease: 'easeOutCubic' }
  },
  testimonials: {
    selector: '.testimonial-card',
    props: { opacity: [0, 1], translateY: [24, 0], duration: 520, ease: 'easeOutExpo' }
  },
  contact: {
    selector: '.contact-anim',
    props: { opacity: [0, 1], translateY: [20, 0], duration: 500, ease: 'easeOutCubic' }
  }
};

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './landing.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LandingComponent implements AfterViewInit, OnDestroy {
  private el = inject(ElementRef<HTMLElement>);

  protected mobileMenuOpen = signal(false);
  protected contactName    = signal('');
  protected contactEmail   = signal('');
  protected contactMessage = signal('');
  protected contactSent    = signal(false);
  protected contactSending = signal(false);

  private observers: IntersectionObserver[] = [];
  private cleanup: (() => void)[] = [];

  ngAfterViewInit(): void {
    this.animateHero();
    this.setupScrollObservers();
    this.setupScrollProgress();
    this.setupCardTilt();
    this.setupCursor();
  }

  ngOnDestroy(): void {
    this.observers.forEach(o => o.disconnect());
    this.cleanup.forEach(fn => fn());
  }

  private animateHero(): void {
    const host = this.el.nativeElement;
    const items = host.querySelectorAll('.hero-anim') as NodeListOf<HTMLElement>;
    if (!items.length) return;

    animate(items, {
      opacity:    [0, 1],
      translateY: [32, 0],
      duration:   750,
      delay:      stagger(90, { start: 120 }),
      ease:       'easeOutExpo'
    });
  }

  private setupScrollObservers(): void {
    const host = this.el.nativeElement;
    const sectionIds = ['features', 'stats', 'deals', 'about', 'testimonials', 'contact'];

    for (const id of sectionIds) {
      const section = host.querySelector(`#${id}`) as HTMLElement | null;
      if (!section) continue;

      const strategy = SECTION_STRATEGIES[id];
      if (!strategy) continue;

      const observer = new IntersectionObserver(
        (entries) => {
          for (const entry of entries) {
            if (!entry.isIntersecting) continue;
            const targets = (entry.target as HTMLElement).querySelectorAll(strategy.selector) as NodeListOf<HTMLElement>;
            if (!targets.length) continue;

            animate(targets, {
              ...strategy.props,
              delay: stagger(70, { start: 0 })
            });
            observer.disconnect();
          }
        },
        { threshold: 0.12 }
      );

      observer.observe(section);
      this.observers.push(observer);
    }
  }

  private setupScrollProgress(): void {
    const bar = document.getElementById('nav-progress') as HTMLElement | null;
    if (!bar) return;
    const handler = () => {
      const { scrollTop, scrollHeight, clientHeight } = document.documentElement;
      bar.style.width = `${Math.min((scrollTop / (scrollHeight - clientHeight)) * 100, 100)}%`;
    };
    window.addEventListener('scroll', handler, { passive: true });
    this.cleanup.push(() => window.removeEventListener('scroll', handler));
  }

  private setupCardTilt(): void {
    const host = this.el.nativeElement;
    const card = host.querySelector('.hero-card-tilt') as HTMLElement | null;
    const hero = host.querySelector('#hero') as HTMLElement | null;
    if (!card || !hero) return;

    const onMove = (e: MouseEvent) => {
      const r = card.getBoundingClientRect();
      const dx = (e.clientX - (r.left + r.width  / 2)) / 180;
      const dy = (e.clientY - (r.top  + r.height / 2)) / 180;
      card.style.transition = 'transform 0.08s linear';
      card.style.transform  = `perspective(700px) rotateY(${dx * 12}deg) rotateX(${-dy * 9}deg) scale(1.03)`;
    };

    const onLeave = () => {
      card.style.transition = 'transform 0.6s cubic-bezier(0.23,1,0.32,1)';
      card.style.transform  = 'perspective(700px) rotateY(0deg) rotateX(0deg) scale(1)';
    };

    hero.addEventListener('mousemove', onMove);
    hero.addEventListener('mouseleave', onLeave);
    this.cleanup.push(() => {
      hero.removeEventListener('mousemove', onMove);
      hero.removeEventListener('mouseleave', onLeave);
    });
  }

  private setupCursor(): void {
    const dot  = document.getElementById('cursor-dot')  as HTMLElement | null;
    const ring = document.getElementById('cursor-ring') as HTMLElement | null;
    if (!dot || !ring) return;

    document.body.style.cursor = 'none';

    let mx = -100, my = -100;
    let rx = -100, ry = -100;
    let raf: number;

    const lerp = (a: number, b: number, t: number) => a + (b - a) * t;

    const onMove = (e: MouseEvent) => {
      mx = e.clientX;
      my = e.clientY;
      dot.style.left = `${mx}px`;
      dot.style.top  = `${my}px`;
    };

    const tick = () => {
      rx = lerp(rx, mx, 0.12);
      ry = lerp(ry, my, 0.12);
      ring.style.left = `${rx}px`;
      ring.style.top  = `${ry}px`;
      raf = requestAnimationFrame(tick);
    };
    raf = requestAnimationFrame(tick);

    const grow = () => {
      dot.style.opacity = '0';
      dot.style.width   = '4px';
      dot.style.height  = '4px';
      ring.style.width       = '56px';
      ring.style.height      = '56px';
      ring.style.background  = 'rgba(99,102,241,0.1)';
      ring.style.borderColor = 'rgba(165,180,252,0.9)';
    };

    const shrink = () => {
      dot.style.opacity = '1';
      dot.style.width   = '8px';
      dot.style.height  = '8px';
      ring.style.width       = '38px';
      ring.style.height      = '38px';
      ring.style.background  = 'transparent';
      ring.style.borderColor = 'rgba(99,102,241,0.65)';
    };

    const onDown = () => {
      dot.style.transform  = 'translate(-50%,-50%) scale(0.45)';
      ring.style.transform = 'translate(-50%,-50%) scale(0.75)';
    };

    const onUp = () => {
      dot.style.transform  = 'translate(-50%,-50%) scale(1)';
      ring.style.transform = 'translate(-50%,-50%) scale(1)';
    };

    const targets = document.querySelectorAll('a,button,[role="button"],input,textarea,select,label');
    targets.forEach(el => {
      el.addEventListener('mouseenter', grow);
      el.addEventListener('mouseleave', shrink);
    });

    document.addEventListener('mousemove', onMove);
    document.addEventListener('mousedown', onDown);
    document.addEventListener('mouseup',   onUp);

    this.cleanup.push(() => {
      cancelAnimationFrame(raf);
      document.body.style.cursor = '';
      document.removeEventListener('mousemove', onMove);
      document.removeEventListener('mousedown', onDown);
      document.removeEventListener('mouseup',   onUp);
      targets.forEach(el => {
        el.removeEventListener('mouseenter', grow);
        el.removeEventListener('mouseleave', shrink);
      });
    });
  }

  protected toggleMobileMenu(): void {
    this.mobileMenuOpen.update(v => !v);
  }

  protected closeMobileMenu(): void {
    this.mobileMenuOpen.set(false);
  }

  protected submitContact(): void {
    if (this.contactSending()) return;
    this.contactSending.set(true);
    setTimeout(() => {
      this.contactSending.set(false);
      this.contactSent.set(true);
      this.contactName.set('');
      this.contactEmail.set('');
      this.contactMessage.set('');
    }, 1200);
  }
}
