import { Injectable, inject, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { tap, catchError, of } from 'rxjs';
import { ApiService } from './api.service';
import { UsuarioLogado } from '../models/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private api = inject(ApiService);
  private router = inject(Router);

  private _user = signal<UsuarioLogado | null>(null);
  readonly user = this._user.asReadonly();
  readonly isLoggedIn = computed(() => this._user() !== null);
  readonly isAdmin = computed(() => this._user()?.perfil === 'Administrador');

  loadMe() {
    return this.api.me().pipe(
      tap(u => this._user.set(u)),
      catchError(() => {
        this._user.set(null);
        return of(null);
      })
    );
  }

  readonly mustChangePassword = computed(() => this._user()?.trocarSenha === true);

  login(email: string, senha: string) {
    return this.api.login({ email, senha }).pipe(
      tap(u => {
        this._user.set(u);
        if (u.trocarSenha) {
          this.router.navigate(['/trocar-senha']);
        } else if (u.perfil === 'Administrador') {
          this.router.navigate(['/dashboard']);
        } else {
          this.router.navigate(['/portal']);
        }
      })
    );
  }

  logout() {
    return this.api.logout().pipe(
      tap(() => {
        this._user.set(null);
        this.router.navigate(['/login']);
      })
    );
  }
}
