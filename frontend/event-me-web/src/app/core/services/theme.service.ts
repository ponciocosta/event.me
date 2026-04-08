import { Injectable, signal, effect } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private _dark = signal(this.initialDark());

  readonly dark = this._dark.asReadonly();

  constructor() {
    effect(() => {
      document.documentElement.setAttribute('data-theme', this._dark() ? 'dark' : 'light');
      localStorage.setItem('eventme-theme', this._dark() ? 'dark' : 'light');
    });
  }

  toggle() { this._dark.update(v => !v); }

  private initialDark(): boolean {
    const saved = localStorage.getItem('eventme-theme');
    if (saved) return saved === 'dark';
    return window.matchMedia('(prefers-color-scheme: dark)').matches;
  }
}
