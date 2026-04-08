import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { map } from 'rxjs';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const check = (u: ReturnType<typeof auth.user>) => {
    if (!u) return router.createUrlTree(['/login']);
    if (u.trocarSenha) return router.createUrlTree(['/trocar-senha']);
    return true;
  };

  if (auth.isLoggedIn()) return check(auth.user());

  return auth.loadMe().pipe(map(check));
};

export const trocarSenhaGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const check = (u: ReturnType<typeof auth.user>) => {
    if (!u) return router.createUrlTree(['/login']);
    if (!u.trocarSenha) return router.createUrlTree([u.perfil === 'Administrador' ? '/dashboard' : '/portal']);
    return true;
  };

  if (auth.isLoggedIn()) return check(auth.user());

  return auth.loadMe().pipe(map(check));
};
