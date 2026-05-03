import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-stat-card',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="bento-card h-full" style="padding:1.5rem;display:flex;flex-direction:column;justify-content:space-between;gap:16px;">
      <div style="display:flex;align-items:flex-start;justify-content:space-between;">
        <p class="label-caps">{{ label() }}</p>
        <div style="width:36px;height:36px;border-radius:10px;display:flex;align-items:center;justify-content:center;font-size:1rem;"
             [style.background]="iconBg()">{{ icon() }}</div>
      </div>
      <div>
        <div class="number-mono font-bold" style="font-size:2rem;line-height:1;letter-spacing:-0.04em;"
             [style.color]="accent()">{{ value() }}</div>
        <p style="color:rgba(255,255,255,0.28);font-size:0.75rem;margin-top:6px;">{{ sub() }}</p>
      </div>
    </div>
  `
})
export class StatCardComponent {
  label   = input('');
  value   = input('');
  sub     = input('');
  icon    = input('');
  accent  = input('#fff');
  iconBg  = input('rgba(255,255,255,0.06)');
}
