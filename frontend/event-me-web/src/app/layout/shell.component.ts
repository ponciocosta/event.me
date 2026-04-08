import { Component, inject } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AuthService } from '../core/services/auth.service';
import { ThemeService } from '../core/services/theme.service';

interface NavItem { label: string; icon: string; route: string; }

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, MatIconModule, MatTooltipModule],
  styles: [`
    .shell { display: flex; height: 100vh; overflow: hidden; }
    .sidebar {
      width: 220px; min-width: 220px;
      background: var(--sidebar-bg);
      color: var(--sidebar-text);
      display: flex; flex-direction: column;
      padding: 0;
    }
    .sidebar-brand {
      padding: 24px 20px 20px;
      border-bottom: 1px solid rgba(255,255,255,.08);
      h1 { font-family: 'Cormorant Garamond', serif; font-size: 22px; color: var(--rose); letter-spacing: .04em; }
      small { font-size: 11px; opacity: .5; }
    }
    .sidebar-nav { flex: 1; padding: 12px 0; overflow-y: auto; }
    .nav-link {
      display: flex; align-items: center; gap: 10px;
      padding: 10px 20px;
      color: rgba(255,255,255,.65);
      text-decoration: none;
      font-size: 14px;
      border-left: 3px solid transparent;
      transition: all .15s;
      cursor: pointer;
      mat-icon { font-size: 18px; width: 18px; height: 18px; }
      &:hover { background: rgba(255,255,255,.06); color: rgba(255,255,255,.9); }
      &.active { border-left-color: var(--rose); background: rgba(201,121,106,.12); color: #fff; }
    }
    .sidebar-footer {
      padding: 16px 20px;
      border-top: 1px solid rgba(255,255,255,.08);
      display: flex; flex-direction: column; gap: 8px;
    }
    .user-info { font-size: 13px; opacity: .7; overflow: hidden; white-space: nowrap; text-overflow: ellipsis; }
    .footer-actions { display: flex; gap: 8px; }
    .icon-btn {
      background: rgba(255,255,255,.08); border: none; border-radius: 6px;
      color: rgba(255,255,255,.7); width: 32px; height: 32px;
      display: flex; align-items: center; justify-content: center;
      cursor: pointer; transition: background .15s;
      mat-icon { font-size: 16px; width: 16px; height: 16px; }
      &:hover { background: rgba(255,255,255,.16); }
    }
    .main { flex: 1; overflow-y: auto; background: var(--surface); }
    .main-content { padding: 28px 32px; }
  `],
  template: `
    <div class="shell">
      <aside class="sidebar">
        <div class="sidebar-brand">
          <h1>Event.me</h1>
          <small>Gestão de Eventos</small>
        </div>
        <nav class="sidebar-nav">
          @for (item of navItems; track item.route) {
            <a class="nav-link" [routerLink]="item.route" routerLinkActive="active">
              <mat-icon>{{ item.icon }}</mat-icon>
              {{ item.label }}
            </a>
          }
        </nav>
        <div class="sidebar-footer">
          <div class="user-info">{{ auth.user()?.nome }}</div>
          <div class="footer-actions">
            <button class="icon-btn" (click)="theme.toggle()" [matTooltip]="theme.dark() ? 'Modo claro' : 'Modo escuro'">
              <mat-icon>{{ theme.dark() ? 'light_mode' : 'dark_mode' }}</mat-icon>
            </button>
            <button class="icon-btn" (click)="logout()" matTooltip="Sair">
              <mat-icon>logout</mat-icon>
            </button>
          </div>
        </div>
      </aside>
      <main class="main">
        <div class="main-content">
          <router-outlet />
        </div>
      </main>
    </div>
  `
})
export class ShellComponent {
  auth = inject(AuthService);
  theme = inject(ThemeService);

  navItems: NavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    { label: 'Eventos', icon: 'event', route: '/eventos' },
    { label: 'Clientes', icon: 'people', route: '/clientes' },
    { label: 'Fornecedores', icon: 'storefront', route: '/fornecedores' },
    { label: 'Usuários', icon: 'manage_accounts', route: '/usuarios' },
  ];

  logout() {
    this.auth.logout().subscribe();
  }
}
