import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { AuthService } from '../../core/services/auth.service';
import { ThemeService } from '../../core/services/theme.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-trocar-senha',
  imports: [FormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatIconModule, MatProgressSpinnerModule],
  styles: [`
    .page {
      min-height: 100vh;
      background: var(--surface);
      display: flex; align-items: center; justify-content: center;
      position: relative;
    }
    .theme-toggle {
      position: fixed; top: 20px; right: 20px;
      background: var(--white); border: 1px solid var(--border);
      border-radius: 8px; width: 38px; height: 38px;
      display: flex; align-items: center; justify-content: center;
      cursor: pointer; color: var(--ink);
      mat-icon { font-size: 18px; width: 18px; height: 18px; }
    }
    .card {
      background: var(--white);
      border-radius: 16px;
      box-shadow: var(--card-shadow);
      padding: 40px 40px 36px;
      width: 100%; max-width: 400px;
    }
    .brand { text-align: center; margin-bottom: 28px; }
    .brand h1 {
      font-family: 'Cormorant Garamond', serif;
      font-size: 36px; color: var(--rose); letter-spacing: .06em;
    }
    .aviso {
      background: rgba(184,150,107,.12);
      border-left: 3px solid var(--gold);
      border-radius: 6px;
      padding: 10px 14px;
      font-size: 13px;
      color: var(--ink);
      margin-bottom: 4px;
      line-height: 1.5;
    }
    .form-group { display: flex; flex-direction: column; gap: 14px; }
    .error-msg {
      background: rgba(192,57,43,.1); color: var(--danger);
      padding: 8px 12px; border-radius: 6px; font-size: 13px;
    }
    .regras { font-size: 12px; color: var(--muted); line-height: 1.6; }
    .submit-btn {
      width: 100%; padding: 12px;
      background: var(--rose); color: #fff;
      border: none; border-radius: 8px;
      font-size: 15px; font-weight: 500; cursor: pointer;
      display: flex; align-items: center; justify-content: center; gap: 8px;
      transition: opacity .15s;
      &:hover:not(:disabled) { opacity: .85; }
      &:disabled { opacity: .6; cursor: not-allowed; }
    }
  `],
  template: `
    <div class="page">
      <button class="theme-toggle" (click)="theme.toggle()">
        <mat-icon>{{ theme.dark() ? 'light_mode' : 'dark_mode' }}</mat-icon>
      </button>
      <div class="card">
        <div class="brand">
          <h1>Event.me</h1>
        </div>
        <div class="form-group">
          <div class="aviso">
            Por segurança, você precisa criar uma nova senha antes de continuar.
          </div>
          <mat-form-field appearance="outline">
            <mat-label>Nova senha</mat-label>
            <input matInput [type]="showNova() ? 'text' : 'password'" [(ngModel)]="novaSenha" autocomplete="new-password" />
            <mat-icon matPrefix>lock</mat-icon>
            <button mat-icon-button matSuffix type="button" (click)="showNova.set(!showNova())">
              <mat-icon>{{ showNova() ? 'visibility_off' : 'visibility' }}</mat-icon>
            </button>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Confirmar nova senha</mat-label>
            <input matInput [type]="showConf() ? 'text' : 'password'" [(ngModel)]="confirmar" autocomplete="new-password" />
            <mat-icon matPrefix>lock_outline</mat-icon>
            <button mat-icon-button matSuffix type="button" (click)="showConf.set(!showConf())">
              <mat-icon>{{ showConf() ? 'visibility_off' : 'visibility' }}</mat-icon>
            </button>
          </mat-form-field>
          <p class="regras">
            A senha deve ter no mínimo 8 caracteres, incluindo letra maiúscula, número e caractere especial (@#!&*...).
          </p>
          @if (error()) {
            <div class="error-msg">{{ error() }}</div>
          }
          <button type="button" class="submit-btn" [disabled]="loading()" (click)="salvar()">
            @if (loading()) { <mat-spinner diameter="18" /> }
            {{ loading() ? 'Salvando...' : 'Definir nova senha' }}
          </button>
        </div>
      </div>
    </div>
  `
})
export class TrocarSenhaComponent {
  private api = inject(ApiService);
  private auth = inject(AuthService);
  private router = inject(Router);
  theme = inject(ThemeService);

  novaSenha = '';
  confirmar = '';
  loading = signal(false);
  error = signal('');
  showNova = signal(false);
  showConf = signal(false);

  salvar() {
    this.error.set('');

    if (!this.novaSenha || !this.confirmar) {
      this.error.set('Preencha os dois campos.'); return;
    }
    if (this.novaSenha !== this.confirmar) {
      this.error.set('As senhas não coincidem.'); return;
    }
    if (this.novaSenha.length < 8) {
      this.error.set('A senha deve ter no mínimo 8 caracteres.'); return;
    }

    this.loading.set(true);
    this.api.trocarSenhaObrigatorio({ novaSenha: this.novaSenha }).subscribe({
      next: () => {
        // Recarrega dados do usuário (TrocarSenha agora é false)
        this.auth.loadMe().subscribe(u => {
          if (u?.perfil === 'Administrador') this.router.navigate(['/dashboard']);
          else this.router.navigate(['/portal']);
        });
      },
      error: err => {
        this.error.set(err.error?.mensagem ?? 'Senha inválida. Verifique os requisitos.');
        this.loading.set(false);
      }
    });
  }
}
