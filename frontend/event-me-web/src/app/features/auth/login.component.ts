import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../core/services/auth.service';
import { ApiService } from '../../core/services/api.service';
import { ThemeService } from '../../core/services/theme.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatIconModule, MatProgressSpinnerModule],
  styles: [`
    .login-page {
      min-height: 100vh;
      background: var(--surface);
      display: flex;
      align-items: center;
      justify-content: center;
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
    .login-card {
      background: var(--white);
      border-radius: 16px;
      box-shadow: var(--card-shadow);
      padding: 40px 40px 36px;
      width: 100%;
      max-width: 380px;
    }
    .brand { text-align: center; margin-bottom: 28px; }
    .brand h1 {
      font-family: 'Cormorant Garamond', serif;
      font-size: 36px;
      color: var(--rose);
      letter-spacing: .06em;
    }
    .brand p { color: var(--muted); font-size: 14px; margin-top: 4px; }
    .form-group { display: flex; flex-direction: column; gap: 14px; }
    .error-msg {
      background: rgba(192,57,43,.1);
      color: var(--danger);
      padding: 8px 12px;
      border-radius: 6px;
      font-size: 13px;
    }
    .success-msg {
      background: rgba(39,174,96,.1);
      color: var(--success);
      padding: 8px 12px;
      border-radius: 6px;
      font-size: 13px;
      text-align: center;
    }
    .submit-btn {
      margin-top: 8px;
      width: 100%;
      padding: 12px;
      background: var(--rose);
      color: #fff;
      border: none;
      border-radius: 8px;
      font-size: 15px;
      font-weight: 500;
      cursor: pointer;
      display: flex; align-items: center; justify-content: center; gap: 8px;
      transition: opacity .15s;
      &:hover:not(:disabled) { opacity: .85; }
      &:disabled { opacity: .6; cursor: not-allowed; }
    }
    .forgot-link {
      text-align: center; font-size: 13px; color: var(--muted);
      background: none; border: none; cursor: pointer; text-decoration: underline;
      &:hover { color: var(--rose); }
    }
    .back-link {
      text-align: center; font-size: 13px; color: var(--muted);
      background: none; border: none; cursor: pointer;
      display: flex; align-items: center; justify-content: center; gap: 4px;
      &:hover { color: var(--ink); }
    }
  `],
  template: `
    <div class="login-page">
      <button class="theme-toggle" (click)="theme.toggle()">
        <mat-icon>{{ theme.dark() ? 'light_mode' : 'dark_mode' }}</mat-icon>
      </button>
      <div class="login-card">
        <div class="brand">
          <h1>Event.me</h1>
          <p>Gestão de Eventos</p>
        </div>

        @if (!showForgot()) {
          <!-- ── Formulário de login ── -->
          <form class="form-group" (ngSubmit)="onSubmit()">
            <mat-form-field appearance="outline">
              <mat-label>E-mail</mat-label>
              <input matInput type="email" [(ngModel)]="email" name="email" required autocomplete="email" />
              <mat-icon matPrefix>email</mat-icon>
            </mat-form-field>
            <mat-form-field appearance="outline">
              <mat-label>Senha</mat-label>
              <input matInput [type]="showPass() ? 'text' : 'password'" [(ngModel)]="senha" name="senha" required autocomplete="current-password" />
              <mat-icon matPrefix>lock</mat-icon>
              <button mat-icon-button matSuffix type="button" (click)="showPass.set(!showPass())">
                <mat-icon>{{ showPass() ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
            </mat-form-field>
            @if (error()) {
              <div class="error-msg">{{ error() }}</div>
            }
            <button type="submit" class="submit-btn" [disabled]="loading()">
              @if (loading()) { <mat-spinner diameter="18" /> }
              {{ loading() ? 'Entrando...' : 'Entrar' }}
            </button>
            <button type="button" class="forgot-link" (click)="abrirForgot()">
              Esqueci minha senha
            </button>
          </form>
        } @else {
          <!-- ── Formulário de recuperação ── -->
          <div class="form-group">
            @if (!forgotSent()) {
              <p style="font-size:14px;color:var(--muted);margin-bottom:4px">
                Informe seu e-mail e enviaremos uma senha provisória.
              </p>
              <mat-form-field appearance="outline">
                <mat-label>E-mail cadastrado</mat-label>
                <input matInput type="email" [(ngModel)]="forgotEmail" autocomplete="email" />
                <mat-icon matPrefix>email</mat-icon>
              </mat-form-field>
              @if (forgotError()) {
                <div class="error-msg">{{ forgotError() }}</div>
              }
              <button type="button" class="submit-btn" [disabled]="forgotLoading()" (click)="enviarRecuperacao()">
                @if (forgotLoading()) { <mat-spinner diameter="18" /> }
                {{ forgotLoading() ? 'Enviando...' : 'Enviar senha provisória' }}
              </button>
            } @else {
              <div class="success-msg">
                Se o e-mail estiver cadastrado, você receberá as instruções em breve.
              </div>
            }
            <button type="button" class="back-link" (click)="voltarLogin()">
              <mat-icon style="font-size:16px;width:16px;height:16px">arrow_back</mat-icon>
              Voltar para o login
            </button>
          </div>
        }
      </div>
    </div>
  `
})
export class LoginComponent {
  auth = inject(AuthService);
  api = inject(ApiService);
  theme = inject(ThemeService);

  // Login
  email = '';
  senha = '';
  loading = signal(false);
  error = signal('');
  showPass = signal(false);

  // Recuperação
  showForgot = signal(false);
  forgotEmail = '';
  forgotLoading = signal(false);
  forgotError = signal('');
  forgotSent = signal(false);

  onSubmit() {
    if (!this.email || !this.senha) return;
    this.loading.set(true);
    this.error.set('');
    this.auth.login(this.email, this.senha).subscribe({
      error: () => {
        this.error.set('E-mail ou senha inválidos.');
        this.loading.set(false);
      }
    });
  }

  abrirForgot() {
    this.forgotEmail = this.email;
    this.forgotError.set('');
    this.forgotSent.set(false);
    this.showForgot.set(true);
  }

  voltarLogin() {
    this.showForgot.set(false);
    this.error.set('');
  }

  enviarRecuperacao() {
    if (!this.forgotEmail) { this.forgotError.set('Informe o e-mail.'); return; }
    this.forgotLoading.set(true);
    this.forgotError.set('');
    this.api.esqueceuSenha({ email: this.forgotEmail }).subscribe({
      next: () => { this.forgotSent.set(true); this.forgotLoading.set(false); },
      error: () => { this.forgotError.set('Erro ao enviar. Tente novamente.'); this.forgotLoading.set(false); }
    });
  }
}
