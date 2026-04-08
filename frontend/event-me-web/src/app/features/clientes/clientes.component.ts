import { Component, inject, signal, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { ApiService } from '../../core/services/api.service';
import { ClienteDto, CriarClienteRequest, AtualizarClienteRequest, UsuarioDto } from '../../core/models/models';

@Component({
  selector: 'app-clientes',
  imports: [FormsModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatIconModule, MatSelectModule],
  styles: [`
    .actions { display: flex; gap: 8px; }
    .search-bar { margin-bottom: 20px; display: flex; gap: 12px; align-items: center; }
    .search-bar input {
      flex: 1; padding: 9px 14px; border: 1px solid var(--border);
      border-radius: 8px; background: var(--white); color: var(--ink); font-size: 14px;
    }
    .table-wrap { background: var(--white); border-radius: var(--radius); box-shadow: var(--card-shadow); overflow: hidden; }
    .action-btn {
      background: none; border: none; cursor: pointer; color: var(--muted); padding: 4px;
      border-radius: 4px; transition: color .15s;
      mat-icon { font-size: 18px; }
      &:hover { color: var(--rose); }
    }
    .dialog-form { display: flex; flex-direction: column; gap: 12px; padding: 0 2px; }
    .dialog-row { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .dialog-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 8px; }
    .btn-cancel { background: var(--surface); border: 1px solid var(--border); border-radius: 6px; padding: 8px 16px; cursor: pointer; color: var(--ink); }
    .hint { font-size: 12px; color: var(--muted); margin-top: -6px; }
  `],
  template: `
    <div class="page-header">
      <h2>Clientes</h2>
      <button class="btn-primary" (click)="openDialog()">+ Novo Cliente</button>
    </div>

    <div class="search-bar">
      <input placeholder="Buscar por nome..." [(ngModel)]="busca" (input)="filtrar()" />
    </div>

    <div class="table-wrap">
      <table class="data-table">
        <thead>
          <tr>
            <th>Nome</th>
            <th>E-mail</th>
            <th>Telefone</th>
            <th>Data Casamento</th>
            <th>Usuário</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          @for (c of filtrados(); track c.id) {
            <tr>
              <td><strong>{{ c.nomeCompleto }}</strong></td>
              <td>{{ c.email }}</td>
              <td>{{ c.telefone }}</td>
              <td>{{ formatDate(c.dataCasamento) }}</td>
              <td>
                @if (c.usuarioResponsavelId) {
                  <span style="font-size:13px;color:var(--sage)">{{ nomeUsuario(c.usuarioResponsavelId) }}</span>
                } @else {
                  <span style="font-size:12px;color:var(--muted)">— sem vínculo</span>
                }
              </td>
              <td>
                <div class="actions">
                  <button class="action-btn" (click)="openDialog(c)"><mat-icon>edit</mat-icon></button>
                  <button class="action-btn" (click)="remover(c)"><mat-icon>delete</mat-icon></button>
                </div>
              </td>
            </tr>
          } @empty {
            <tr><td colspan="6" style="text-align:center;color:var(--muted);padding:32px">Nenhum cliente encontrado.</td></tr>
          }
        </tbody>
      </table>
    </div>

    @if (showModal()) {
      <div class="modal-backdrop" (click)="closeModal()">
        <div class="modal-box" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>{{ editando() ? 'Editar Cliente' : 'Novo Cliente' }}</h3>
            <button class="modal-close" (click)="closeModal()">✕</button>
          </div>
          <div class="dialog-form">
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Nome Contratante</mat-label>
                <input matInput [(ngModel)]="form.nomeContratante" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Nome Cônjuge</mat-label>
                <input matInput [(ngModel)]="form.nomeConjuge" /></mat-form-field>
            </div>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>E-mail</mat-label>
                <input matInput type="email" [(ngModel)]="form.email" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Telefone</mat-label>
                <input matInput [(ngModel)]="form.telefone" /></mat-form-field>
            </div>
            <mat-form-field appearance="outline">
              <mat-label>Usuário vinculado</mat-label>
              <mat-select [(ngModel)]="form.usuarioResponsavelId">
                <mat-option [value]="null">— Nenhum —</mat-option>
                @for (u of usuariosCliente(); track u.id) {
                  <mat-option [value]="u.id">{{ u.nome }}</mat-option>
                }
              </mat-select>
            </mat-form-field>
            <p class="hint">O usuário vinculado poderá acessar o portal e acompanhar o evento.</p>
            @if (error()) { <div style="color:var(--danger);font-size:13px">{{ error() }}</div> }
            <div class="dialog-actions">
              <button class="btn-cancel" (click)="closeModal()">Cancelar</button>
              <button class="btn-primary" (click)="salvar()">Salvar</button>
            </div>
          </div>
        </div>
      </div>
    }
  `
})
export class ClientesComponent implements OnInit {
  private api = inject(ApiService);

  clientes = signal<ClienteDto[]>([]);
  filtrados = signal<ClienteDto[]>([]);
  usuarios = signal<UsuarioDto[]>([]);
  usuariosCliente = signal<UsuarioDto[]>([]);
  busca = '';
  showModal = signal(false);
  editando = signal<ClienteDto | null>(null);
  error = signal('');
  form: { nomeContratante: string; nomeConjuge: string; email: string; telefone: string; usuarioResponsavelId: string | null } = this.emptyForm();

  ngOnInit() {
    this.carregar();
    this.api.listarUsuarios().subscribe(us => {
      this.usuarios.set(us);
      this.usuariosCliente.set(us.filter(u => u.perfil === 'Cliente' && u.ativo));
    });
  }

  carregar() {
    this.api.listarClientes(1, 200).subscribe(r => {
      this.clientes.set(r.items);
      this.filtrar();
    });
  }

  filtrar() {
    const q = this.busca.toLowerCase();
    this.filtrados.set(q ? this.clientes().filter(c =>
      c.nomeCompleto.toLowerCase().includes(q) || c.email.toLowerCase().includes(q)
    ) : this.clientes());
  }

  openDialog(c?: ClienteDto) {
    this.editando.set(c ?? null);
    this.form = c ? {
      nomeContratante: c.nomeContratante,
      nomeConjuge: c.nomeConjuge,
      email: c.email,
      telefone: c.telefone,
      usuarioResponsavelId: c.usuarioResponsavelId ?? null
    } : this.emptyForm();
    this.error.set('');
    this.showModal.set(true);
  }

  closeModal() { this.showModal.set(false); }

  salvar() {
    const e = this.editando();
    const obs = e
      ? this.api.atualizarCliente(e.id, {
          nomeContratante: this.form.nomeContratante,
          nomeConjuge: this.form.nomeConjuge,
          email: this.form.email,
          telefone: this.form.telefone,
          usuarioResponsavelId: this.form.usuarioResponsavelId
        })
      : this.api.criarCliente({
          nomeContratante: this.form.nomeContratante,
          nomeConjuge: this.form.nomeConjuge,
          email: this.form.email,
          telefone: this.form.telefone,
          usuarioResponsavelId: this.form.usuarioResponsavelId ?? ''
        });

    obs.subscribe({
      next: () => { this.closeModal(); this.carregar(); },
      error: err => this.error.set(err.error?.mensagem ?? 'Erro ao salvar.')
    });
  }

  remover(c: ClienteDto) {
    if (!confirm(`Remover ${c.nomeCompleto}?`)) return;
    this.api.removerCliente(c.id).subscribe(() => this.carregar());
  }

  nomeUsuario(id: string) {
    return this.usuarios().find(u => u.id === id)?.nome ?? '—';
  }

  formatDate(d: string) {
    if (!d) return '—';
    return new Date(d + 'T00:00:00').toLocaleDateString('pt-BR');
  }

  emptyForm() {
    return { nomeContratante: '', nomeConjuge: '', email: '', telefone: '', usuarioResponsavelId: null as string | null };
  }
}
