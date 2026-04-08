import { Routes } from '@angular/router';
import { authGuard, trocarSenhaGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/auth/login.component').then(m => m.LoginComponent) },
  { path: 'trocar-senha', canActivate: [trocarSenhaGuard], loadComponent: () => import('./features/auth/trocar-senha.component').then(m => m.TrocarSenhaComponent) },
  {
    path: 'portal',
    canActivate: [authGuard],
    loadComponent: () => import('./features/portal/portal.component').then(m => m.PortalComponent)
  },
  {
    path: '',
    canActivate: [authGuard, adminGuard],
    loadComponent: () => import('./layout/shell.component').then(m => m.ShellComponent),
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent) },
      { path: 'eventos', loadComponent: () => import('./features/eventos/eventos.component').then(m => m.EventosComponent) },
      { path: 'eventos/:id', loadComponent: () => import('./features/eventos/evento-detalhe.component').then(m => m.EventoDetalheComponent) },
      { path: 'clientes', loadComponent: () => import('./features/clientes/clientes.component').then(m => m.ClientesComponent) },
      { path: 'fornecedores', loadComponent: () => import('./features/fornecedores/fornecedores.component').then(m => m.FornecedoresComponent) },
      { path: 'usuarios', loadComponent: () => import('./features/usuarios/usuarios.component').then(m => m.UsuariosComponent) },
    ]
  },
  { path: '**', redirectTo: '' }
];
