import { Component, inject, signal, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { ApiService } from '../../core/services/api.service';
import { FornecedorDto, CriarFornecedorRequest, CATEGORIAS_FORNECEDOR, CategoriaFornecedor } from '../../core/models/models';

@Component({
  selector: 'app-fornecedores',
  imports: [FormsModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatIconModule],
  styles: [`
    .search-bar { margin-bottom: 20px; display: flex; gap: 12px; align-items: center; }
    .search-bar input {
      flex: 1; padding: 9px 14px; border: 1px solid var(--border);
      border-radius: 8px; background: var(--white); color: var(--ink); font-size: 14px;
    }
    .table-wrap { background: var(--white); border-radius: var(--radius); box-shadow: var(--card-shadow); overflow: hidden; }
    .action-btn {
      background: none; border: none; cursor: pointer; color: var(--muted); padding: 4px; border-radius: 4px;
      mat-icon { font-size: 18px; } &:hover { color: var(--rose); }
    }
    .stars { color: var(--gold); font-size: 13px; }
    .dialog-form { display: flex; flex-direction: column; gap: 12px; padding: 0 2px; }
    .dialog-row { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .dialog-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 8px; }
    .btn-cancel { background: var(--surface); border: 1px solid var(--border); border-radius: 6px; padding: 8px 16px; cursor: pointer; color: var(--ink); }
  `],
  template: `
    <div class="page-header">
      <h2>Fornecedores</h2>
      <button class="btn-primary" (click)="openModal()">+ Novo Fornecedor</button>
    </div>

    <div class="search-bar">
      <input placeholder="Buscar por nome..." [(ngModel)]="busca" (input)="filtrar()" />
    </div>

    <div class="table-wrap">
      <table class="data-table">
        <thead>
          <tr>
            <th>Nome</th>
            <th>Categoria</th>
            <th>Contato</th>
            <th>Telefone</th>
            <th>Avaliação</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          @for (f of filtrados(); track f.id) {
            <tr>
              <td><strong>{{ f.nome }}</strong></td>
              <td>{{ f.categoria }}</td>
              <td>{{ f.contatoNome }}</td>
              <td>{{ f.telefone }}</td>
              <td><span class="stars">{{ stars(f.avaliacao) }}</span></td>
              <td>
                <button class="action-btn" (click)="openModal(f)"><mat-icon>edit</mat-icon></button>
                <button class="action-btn" (click)="remover(f)"><mat-icon>delete</mat-icon></button>
              </td>
            </tr>
          } @empty {
            <tr><td colspan="6" style="text-align:center;color:var(--muted);padding:32px">Nenhum fornecedor.</td></tr>
          }
        </tbody>
      </table>
    </div>

    @if (showModal()) {
      <div class="modal-backdrop" (click)="closeModal()">
        <div class="modal-box" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>{{ editando() ? 'Editar Fornecedor' : 'Novo Fornecedor' }}</h3>
            <button class="modal-close" (click)="closeModal()">✕</button>
          </div>
          <div class="dialog-form">
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Nome</mat-label>
                <input matInput [(ngModel)]="form.nome" /></mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Categoria</mat-label>
                <mat-select [(ngModel)]="form.categoria">
                  @for (c of categorias; track c) { <mat-option [value]="c">{{ c }}</mat-option> }
                </mat-select>
              </mat-form-field>
            </div>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Contato</mat-label>
                <input matInput [(ngModel)]="form.contatoNome" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Telefone</mat-label>
                <input matInput [(ngModel)]="form.telefone" /></mat-form-field>
            </div>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>E-mail</mat-label>
                <input matInput type="email" [(ngModel)]="form.email" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Observações</mat-label>
                <input matInput [(ngModel)]="form.observacoes" /></mat-form-field>
            </div>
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
export class FornecedoresComponent implements OnInit {
  private api = inject(ApiService);

  fornecedores = signal<FornecedorDto[]>([]);
  filtrados = signal<FornecedorDto[]>([]);
  busca = '';
  showModal = signal(false);
  editando = signal<FornecedorDto | null>(null);
  error = signal('');
  categorias = CATEGORIAS_FORNECEDOR;
  form: CriarFornecedorRequest = this.emptyForm();

  ngOnInit() { this.carregar(); }

  carregar() {
    this.api.listarFornecedores(1, 200).subscribe(r => {
      this.fornecedores.set(r.items);
      this.filtrar();
    });
  }

  filtrar() {
    const q = this.busca.toLowerCase();
    this.filtrados.set(q ? this.fornecedores().filter(f =>
      f.nome.toLowerCase().includes(q) || f.categoria.toLowerCase().includes(q)
    ) : this.fornecedores());
  }

  openModal(f?: FornecedorDto) {
    this.editando.set(f ?? null);
    this.form = f ? { nome: f.nome, categoria: f.categoria, contatoNome: f.contatoNome, telefone: f.telefone, email: f.email, observacoes: f.observacoes } : this.emptyForm();
    this.error.set('');
    this.showModal.set(true);
  }

  closeModal() { this.showModal.set(false); }

  salvar() {
    const e = this.editando();
    const obs = e ? this.api.atualizarFornecedor(e.id, this.form) : this.api.criarFornecedor(this.form);
    obs.subscribe({ next: () => { this.closeModal(); this.carregar(); }, error: err => this.error.set(err.error?.mensagem ?? 'Erro.') });
  }

  remover(f: FornecedorDto) {
    if (!confirm(`Remover ${f.nome}?`)) return;
    this.api.removerFornecedor(f.id).subscribe(() => this.carregar());
  }

  stars(n: number) { return '★'.repeat(Math.round(n)) + '☆'.repeat(5 - Math.round(n)); }
  emptyForm(): CriarFornecedorRequest { return { nome: '', categoria: 'Fotografia', contatoNome: '', telefone: '', email: '' }; }
}
