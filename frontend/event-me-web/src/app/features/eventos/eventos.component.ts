import { Component, inject, signal, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { NgClass, DecimalPipe } from '@angular/common';
import { ApiService } from '../../core/services/api.service';
import {
  EventoResumoDto, CriarEventoRequest, ClienteDto,
  TIPOS_EVENTO, STATUS_EVENTO, StatusEvento
} from '../../core/models/models';

@Component({
  selector: 'app-eventos',
  imports: [FormsModule, RouterLink, MatFormFieldModule, MatInputModule, MatSelectModule, MatIconModule, NgClass, DecimalPipe],
  styles: [`
    .filter-bar { display: flex; gap: 12px; margin-bottom: 20px; align-items: center; flex-wrap: wrap; }
    .filter-bar input { padding: 9px 14px; border: 1px solid var(--border); border-radius: 8px; background: var(--white); color: var(--ink); font-size: 14px; flex: 1; min-width: 180px; }
    .table-wrap { background: var(--white); border-radius: var(--radius); box-shadow: var(--card-shadow); overflow: hidden; }
    .progress-mini { display: flex; align-items: center; gap: 8px; font-size: 12px; }
    .dialog-form { display: flex; flex-direction: column; gap: 12px; }
    .dialog-row { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .dialog-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 8px; }
    .btn-cancel { background: var(--surface); border: 1px solid var(--border); border-radius: 6px; padding: 8px 16px; cursor: pointer; color: var(--ink); }
    a.evento-link { color: var(--rose); font-weight: 500; text-decoration: none; &:hover { text-decoration: underline; } }
  `],
  template: `
    <div class="page-header">
      <h2>Eventos</h2>
      <button class="btn-primary" (click)="openModal()">+ Novo Evento</button>
    </div>

    <div class="filter-bar">
      <input placeholder="Buscar..." [(ngModel)]="busca" (input)="filtrar()" />
      <mat-form-field appearance="outline" style="min-width:160px">
        <mat-label>Status</mat-label>
        <mat-select [(ngModel)]="filtroStatus" (selectionChange)="carregarComFiltro()">
          <mat-option value="">Todos</mat-option>
          @for (s of statusOpts; track s) { <mat-option [value]="s">{{ s }}</mat-option> }
        </mat-select>
      </mat-form-field>
    </div>

    <div class="table-wrap">
      <table class="data-table">
        <thead>
          <tr><th>Nome</th><th>Cliente</th><th>Data</th><th>Status</th><th>Progresso</th><th></th></tr>
        </thead>
        <tbody>
          @for (e of filtrados(); track e.id) {
            <tr>
              <td><a class="evento-link" [routerLink]="['/eventos', e.id]">{{ e.nome }}</a></td>
              <td>{{ e.nomeCliente }}</td>
              <td>{{ formatDate(e.dataEvento) }}</td>
              <td><span class="badge" [ngClass]="statusBadge(e.status)">{{ e.status }}</span></td>
              <td>
                <div class="progress-mini">
                  <div class="progress-bar-track" style="width:80px">
                    <div class="progress-bar-fill" [style.width.%]="e.progressoChecklist"></div>
                  </div>
                  <span>{{ e.progressoChecklist | number:'1.0-0' }}%</span>
                </div>
              </td>
              <td><a [routerLink]="['/eventos', e.id]" style="color:var(--muted)"><mat-icon style="font-size:18px;vertical-align:middle">open_in_new</mat-icon></a></td>
            </tr>
          } @empty {
            <tr><td colspan="6" style="text-align:center;color:var(--muted);padding:32px">Nenhum evento encontrado.</td></tr>
          }
        </tbody>
      </table>
    </div>

    @if (showModal()) {
      <div class="modal-backdrop" (click)="closeModal()">
        <div class="modal-box" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Novo Evento</h3>
            <button class="modal-close" (click)="closeModal()">✕</button>
          </div>
          <div class="dialog-form">
            <mat-form-field appearance="outline"><mat-label>Nome</mat-label>
              <input matInput [(ngModel)]="form.nome" /></mat-form-field>
            <div class="dialog-row">
              <mat-form-field appearance="outline">
                <mat-label>Tipo</mat-label>
                <mat-select [(ngModel)]="form.tipo">
                  @for (t of tiposOpts; track t) { <mat-option [value]="t">{{ t }}</mat-option> }
                </mat-select>
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Cliente</mat-label>
                <mat-select [(ngModel)]="form.clienteId">
                  @for (c of clientes(); track c.id) { <mat-option [value]="c.id">{{ c.nomeCompleto }}</mat-option> }
                </mat-select>
              </mat-form-field>
            </div>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Data do Evento</mat-label>
                <input matInput type="date" [(ngModel)]="form.dataEvento" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Horário Início</mat-label>
                <input matInput type="time" [(ngModel)]="form.horarioInicio" /></mat-form-field>
            </div>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Local</mat-label>
                <input matInput [(ngModel)]="form.localNome" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Total Convidados</mat-label>
                <input matInput type="number" [(ngModel)]="form.totalConvidados" /></mat-form-field>
            </div>
            <mat-form-field appearance="outline"><mat-label>Endereço</mat-label>
              <input matInput [(ngModel)]="form.localEndereco" /></mat-form-field>
            <mat-form-field appearance="outline"><mat-label>Observações</mat-label>
              <textarea matInput [(ngModel)]="form.observacoes" rows="2"></textarea></mat-form-field>
            @if (error()) { <div style="color:var(--danger);font-size:13px">{{ error() }}</div> }
            <div class="dialog-actions">
              <button class="btn-cancel" (click)="closeModal()">Cancelar</button>
              <button class="btn-primary" (click)="salvar()">Criar Evento</button>
            </div>
          </div>
        </div>
      </div>
    }
  `
})
export class EventosComponent implements OnInit {
  private api = inject(ApiService);

  eventos = signal<EventoResumoDto[]>([]);
  filtrados = signal<EventoResumoDto[]>([]);
  clientes = signal<ClienteDto[]>([]);
  busca = '';
  filtroStatus: StatusEvento | '' = '';
  showModal = signal(false);
  error = signal('');
  tiposOpts = TIPOS_EVENTO;
  statusOpts = STATUS_EVENTO;
  form: CriarEventoRequest = this.emptyForm();

  ngOnInit() {
    this.carregarComFiltro();
    this.api.listarClientes(1, 200).subscribe(r => this.clientes.set(r.items));
  }

  carregarComFiltro() {
    this.api.listarEventos(this.filtroStatus || undefined, undefined, undefined, 1, 200).subscribe(r => {
      this.eventos.set(r.items);
      this.filtrar();
    });
  }

  filtrar() {
    const q = this.busca.toLowerCase();
    this.filtrados.set(q ? this.eventos().filter(e =>
      e.nome.toLowerCase().includes(q) || e.nomeCliente.toLowerCase().includes(q)
    ) : this.eventos());
  }

  openModal() { this.form = this.emptyForm(); this.error.set(''); this.showModal.set(true); }
  closeModal() { this.showModal.set(false); }

  salvar() {
    this.api.criarEvento(this.form).subscribe({
      next: () => { this.closeModal(); this.carregarComFiltro(); },
      error: err => this.error.set(err.error?.mensagem ?? 'Erro ao criar.')
    });
  }

  statusBadge(s: StatusEvento) {
    return { 'badge-sage': s === 'Confirmado', 'badge-gold': s === 'Realizado', 'badge-rose': s === 'Planejamento', 'badge-muted': s === 'Cancelado' };
  }

  formatDate(d: string) { return new Date(d + 'T00:00:00').toLocaleDateString('pt-BR'); }
  emptyForm(): CriarEventoRequest {
    return { nome: '', tipo: 'Casamento', dataEvento: '', horarioInicio: '16:00', localNome: '', localEndereco: '', totalConvidados: 0, clienteId: '' };
  }
}
