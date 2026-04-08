import { Component, inject, signal, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { ApiService } from '../../core/services/api.service';
import { UsuarioDto, CriarUsuarioRequest, PerfilUsuario } from '../../core/models/models';

@Component({
  selector: 'app-usuarios',
  imports: [FormsModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatIconModule, MatSlideToggleModule],
  styles: [`
    .table-wrap { background: var(--white); border-radius: var(--radius); box-shadow: var(--card-shadow); overflow: hidden; }
    .action-btn {
      background: none; border: none; cursor: pointer; color: var(--muted); padding: 4px; border-radius: 4px;
      mat-icon { font-size: 18px; } &:hover { color: var(--rose); }
    }
    .dialog-form { display: flex; flex-direction: column; gap: 12px; }
    .dialog-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 8px; }
    .btn-cancel { background: var(--surface); border: 1px solid var(--border); border-radius: 6px; padding: 8px 16px; cursor: pointer; color: var(--ink); }
  `],
  template: `
    <div class="page-header">
      <h2>Usuários</h2>
      <button class="btn-primary" (click)="openModal()">+ Novo Usuário</button>
    </div>

    <div class="table-wrap">
      <table class="data-table">
        <thead>
          <tr><th>Nome</th><th>E-mail</th><th>Perfil</th><th>Ativo</th><th></th></tr>
        </thead>
        <tbody>
          @for (u of usuarios(); track u.id) {
            <tr>
              <td>{{ u.nome }}</td>
              <td>{{ u.email }}</td>
              <td><span class="badge" [class.badge-rose]="u.perfil === 'Administrador'" [class.badge-gold]="u.perfil === 'Cliente'">{{ u.perfil }}</span></td>
              <td>
                <mat-slide-toggle [checked]="u.ativo" (change)="toggleAtivo(u, $event.checked)" />
              </td>
              <td>
                <button class="action-btn" (click)="openModal(u)"><mat-icon>edit</mat-icon></button>
                <button class="action-btn" (click)="openReset(u)"><mat-icon>lock_reset</mat-icon></button>
              </td>
            </tr>
          } @empty {
            <tr><td colspan="5" style="text-align:center;color:var(--muted);padding:32px">Nenhum usuário.</td></tr>
          }
        </tbody>
      </table>
    </div>

    @if (showModal()) {
      <div class="modal-backdrop" (click)="closeModal()">
        <div class="modal-box" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>{{ editando() ? 'Editar Usuário' : 'Novo Usuário' }}</h3>
            <button class="modal-close" (click)="closeModal()">✕</button>
          </div>
          <div class="dialog-form">
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Nome</mat-label>
                <input matInput [(ngModel)]="form.nome" /></mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Perfil</mat-label>
                <mat-select [(ngModel)]="form.perfil">
                  <mat-option value="Administrador">Administrador</mat-option>
                  <mat-option value="Cliente">Cliente</mat-option>
                </mat-select>
              </mat-form-field>
            </div>
            <mat-form-field appearance="outline"><mat-label>E-mail</mat-label>
              <input matInput type="email" [(ngModel)]="form.email" /></mat-form-field>
            @if (!editando()) {
              <mat-form-field appearance="outline"><mat-label>Senha</mat-label>
                <input matInput type="password" [(ngModel)]="form.senha" /></mat-form-field>
              <p style="font-size:12px;color:var(--muted);margin-top:-6px">
                Mínimo 8 caracteres com letra maiúscula, número e caractere especial (@#!&*...).
              </p>
            }
            @if (error()) { <div style="color:var(--danger);font-size:13px">{{ error() }}</div> }
            <div class="dialog-actions">
              <button class="btn-cancel" (click)="closeModal()">Cancelar</button>
              <button class="btn-primary" (click)="salvar()">Salvar</button>
            </div>
          </div>
        </div>
      </div>
    }

    @if (showReset()) {
      <div class="modal-backdrop" (click)="showReset.set(false)">
        <div class="modal-box" style="max-width:400px" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Redefinir Senha</h3>
            <button class="modal-close" (click)="showReset.set(false)">✕</button>
          </div>
          <div class="dialog-form">
            <mat-form-field appearance="outline"><mat-label>Nova Senha</mat-label>
              <input matInput type="password" [(ngModel)]="novaSenha" /></mat-form-field>
            <div class="dialog-actions">
              <button class="btn-cancel" (click)="showReset.set(false)">Cancelar</button>
              <button class="btn-primary" (click)="resetSenha()">Redefinir</button>
            </div>
          </div>
        </div>
      </div>
    }
  `
})
export class UsuariosComponent implements OnInit {
  private api = inject(ApiService);

  usuarios = signal<UsuarioDto[]>([]);
  showModal = signal(false);
  showReset = signal(false);
  editando = signal<UsuarioDto | null>(null);
  resetTarget = signal<UsuarioDto | null>(null);
  novaSenha = '';
  error = signal('');
  form: CriarUsuarioRequest = this.emptyForm();

  ngOnInit() { this.carregar(); }

  carregar() { this.api.listarUsuarios().subscribe(u => this.usuarios.set(u)); }

  openModal(u?: UsuarioDto) {
    this.editando.set(u ?? null);
    this.form = u ? { nome: u.nome, email: u.email, senha: '', perfil: u.perfil } : this.emptyForm();
    this.error.set('');
    this.showModal.set(true);
  }

  closeModal() { this.showModal.set(false); }

  salvar() {
    const e = this.editando();
    const obs = e
      ? this.api.atualizarUsuario(e.id, { nome: this.form.nome, email: this.form.email, perfil: this.form.perfil })
      : this.api.criarUsuario(this.form);
    obs.subscribe({
      next: () => { this.closeModal(); this.carregar(); },
      error: err => {
        const erros = err.error?.erros;
        if (erros) {
          const msgs = Object.values(erros).flat() as string[];
          this.error.set(msgs.join(' '));
        } else {
          this.error.set(err.error?.mensagem ?? 'Erro ao salvar.');
        }
      }
    });
  }

  toggleAtivo(u: UsuarioDto, ativo: boolean) {
    this.api.atualizarAtivoUsuario(u.id, ativo).subscribe(() => this.carregar());
  }

  openReset(u: UsuarioDto) {
    this.resetTarget.set(u);
    this.novaSenha = '';
    this.showReset.set(true);
  }

  resetSenha() {
    const t = this.resetTarget();
    if (!t) return;
    this.api.resetSenhaAdmin(t.id, this.novaSenha).subscribe(() => this.showReset.set(false));
  }

  emptyForm(): CriarUsuarioRequest { return { nome: '', email: '', senha: '', perfil: 'Cliente' }; }
}
