import { Directive, ElementRef, HostListener, inject } from '@angular/core';

@Directive({
  selector: '[appGlassGlow]',
  standalone: true
})
export class GlassGlowDirective {
  private el = inject(ElementRef<HTMLElement>);

  @HostListener('mousemove', ['$event'])
  onMouseMove(e: MouseEvent) {
    const rect = this.el.nativeElement.getBoundingClientRect();
    const x = ((e.clientX - rect.left) / rect.width) * 100;
    const y = ((e.clientY - rect.top) / rect.height) * 100;
    this.el.nativeElement.style.setProperty('--gx', `${x}%`);
    this.el.nativeElement.style.setProperty('--gy', `${y}%`);
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.el.nativeElement.style.setProperty('--gx', '50%');
    this.el.nativeElement.style.setProperty('--gy', '50%');
  }
}
