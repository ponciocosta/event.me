import { Component, inject, signal, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { DecimalPipe, NgClass } from '@angular/common';
import { ApiService } from '../../core/services/api.service';
import {
  EventoDetalheDto, TarefaDto, FornecedorDto, UsuarioDto,
  AtualizarEventoRequest, STATUS_EVENTO, TIPOS_EVENTO, StatusEvento, TipoEvento,
  FASES_TAREFA, PRIORIDADES_TAREFA, FaseTarefa, CATEGORIAS_FORNECEDOR,
  CriarTarefaRequest, AtualizarTarefaRequest
} from '../../core/models/models';

@Component({
  selector: 'app-evento-detalhe',
  imports: [FormsModule, MatTabsModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatIconModule, MatCheckboxModule, DecimalPipe, NgClass],
  styles: [`
    .header-card {
      background: var(--white); border-radius: var(--radius); box-shadow: var(--card-shadow);
      padding: 20px 24px; margin-bottom: 20px; display: flex; align-items: flex-start; gap: 20px;
    }
    .header-info { flex: 1; }
    .header-info h2 { font-size: 30px; }
    .meta { display: flex; gap: 12px; flex-wrap: wrap; margin-top: 8px; font-size: 14px; color: var(--muted); }
    .progress-section { min-width: 180px; text-align: right; }
    .progress-pct { font-size: 22px; font-weight: 600; color: var(--rose); }
    .section-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; h3 { font-size: 20px; } }
    .table-wrap { background: var(--white); border-radius: var(--radius); box-shadow: var(--card-shadow); overflow: hidden; }
    .action-btn { background: none; border: none; cursor: pointer; color: var(--muted); padding: 3px; border-radius: 4px; mat-icon { font-size: 16px; } &:hover { color: var(--rose); } }
    .tarefa-row td { vertical-align: middle; }
    .concluida td { opacity: .55; }
    .concluida .tarefa-titulo { text-decoration: line-through; }
    .fase-badge { display: inline-block; font-size: 11px; padding: 2px 9px; border-radius: 10px; background: rgba(138,129,120,.18); color: var(--ink); font-weight: 500; }
    .prio-badge { display: inline-block; font-size: 11px; padding: 2px 9px; border-radius: 10px; font-weight: 500; }
    .dialog-form { display: flex; flex-direction: column; gap: 12px; }
    .dialog-row { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
    .dialog-actions { display: flex; justify-content: flex-end; gap: 10px; margin-top: 8px; }
    .btn-cancel { background: var(--surface); border: 1px solid var(--border); border-radius: 6px; padding: 8px 16px; cursor: pointer; color: var(--ink); }
    .fornecedor-cards { display: grid; grid-template-columns: repeat(auto-fill, minmax(240px, 1fr)); gap: 12px; }
    .forn-card { background: var(--white); border-radius: 8px; padding: 14px; box-shadow: var(--card-shadow); }
    .forn-card h4 { font-size: 15px; margin-bottom: 4px; }
    .forn-meta { font-size: 12px; color: var(--muted); }
    .forn-valor { font-size: 18px; font-weight: 600; margin: 8px 0 4px; }
    .usuario-chips { display: flex; flex-wrap: wrap; gap: 8px; }
    .usuario-chip { background: var(--surface); border: 1px solid var(--border); border-radius: 20px; padding: 4px 12px; font-size: 13px; color: var(--ink); display: flex; align-items: center; gap: 4px; }
    .chip-remove { background: none; border: none; cursor: pointer; color: var(--muted); padding: 0 2px; mat-icon { font-size: 14px; } }
  `],
  template: `
    @if (evento()) {
      <div class="header-card">
        <div class="header-info">
          <h2>{{ evento()!.nome }}</h2>
          <div class="meta">
            <span>{{ formatDate(evento()!.dataEvento) }} às {{ evento()!.horarioInicio }}</span>
            <span>·</span>
            <span>{{ evento()!.localNome }}</span>
            <span>·</span>
            <span>{{ evento()!.totalConvidados }} convidados</span>
            <span>·</span>
            <span>{{ evento()!.nomeCliente }}</span>
          </div>
          <div style="margin-top:10px; display:flex; gap:10px; align-items:center; flex-wrap:wrap">
            <span class="badge" [ngClass]="statusBadge(evento()!.status)">{{ evento()!.status }}</span>
            <mat-form-field appearance="outline" style="width:160px">
              <mat-label>Alterar Status</mat-label>
              <mat-select [(ngModel)]="novoStatus" (selectionChange)="atualizarStatus()">
                @for (s of statusOpts; track s) { <mat-option [value]="s">{{ s }}</mat-option> }
              </mat-select>
            </mat-form-field>
            <button class="btn-primary" style="font-size:13px;padding:6px 14px" (click)="openEditModal()">
              <mat-icon style="font-size:15px;vertical-align:middle;margin-right:4px">edit</mat-icon>Editar
            </button>
          </div>
        </div>
        <div class="progress-section">
          <div class="progress-pct">{{ evento()!.progressoChecklist | number:'1.0-0' }}%</div>
          <div style="font-size:12px;color:var(--muted);margin-bottom:6px">Tarefas concluídas</div>
          <div class="progress-bar-track" style="width:140px">
            <div class="progress-bar-fill" [style.width.%]="evento()!.progressoChecklist"></div>
          </div>
          <div style="font-size:12px;color:var(--muted);margin-top:4px">{{ evento()!.tarefasConcluidas }}/{{ evento()!.totalTarefas }}</div>
        </div>
      </div>

      <mat-tab-group>
        <!-- ── Tarefas ───────────────────────────────────────────────────── -->
        <mat-tab label="Tarefas">
          <div style="padding-top:20px">
            <div class="section-header">
              <h3>Tarefas</h3>
              <button class="btn-primary" (click)="openTarefaModal()">+ Tarefa</button>
            </div>
            <div class="table-wrap">
              <table class="data-table">
                <thead><tr><th></th><th>Título</th><th>Fase</th><th>Prioridade</th><th>Prazo</th><th></th></tr></thead>
                <tbody>
                  @for (t of tarefas(); track t.id) {
                    <tr class="tarefa-row" [class.concluida]="t.concluida">
                      <td><mat-checkbox [checked]="t.concluida" (change)="toggleTarefa(t)" /></td>
                      <td class="tarefa-titulo">{{ t.titulo }}</td>
                      <td><span class="fase-badge">{{ t.fase }}</span></td>
                      <td><span class="prio-badge" [ngClass]="prioBadge(t.prioridade)">{{ t.prioridade }}</span></td>
                      <td style="font-size:13px">{{ t.prazo ? formatDate(t.prazo) : '—' }}</td>
                      <td>
                        <button class="action-btn" (click)="openTarefaModal(t)"><mat-icon>edit</mat-icon></button>
                        <button class="action-btn" (click)="removerTarefa(t)"><mat-icon>delete</mat-icon></button>
                      </td>
                    </tr>
                  } @empty {
                    <tr><td colspan="6" style="text-align:center;color:var(--muted);padding:24px">Nenhuma tarefa.</td></tr>
                  }
                </tbody>
              </table>
            </div>
          </div>
        </mat-tab>

        <!-- ── Fornecedores ─────────────────────────────────────────────── -->
        <mat-tab label="Fornecedores">
          <div style="padding-top:20px">
            <div class="section-header">
              <h3>Fornecedores</h3>
              <button class="btn-primary" (click)="openFornModal()">+ Adicionar</button>
            </div>
            <div class="fornecedor-cards">
              @for (ef of evento()!.fornecedores; track ef.id) {
                <div class="forn-card">
                  <h4>{{ ef.nomeFornecedor }}</h4>
                  <div class="forn-meta">{{ ef.categoria }}</div>
                  <div class="forn-valor">R$ {{ ef.valorContratado | number:'1.2-2' }}</div>
                  <span class="badge" [class.badge-success]="ef.statusPagamento === 'Pago'" [class.badge-warn]="ef.statusPagamento === 'Pendente'">
                    {{ ef.statusPagamento }}
                  </span>
                  @if (ef.statusPagamento === 'Pendente') {
                    <button class="btn-primary" style="margin-top:10px;font-size:12px;padding:5px 12px" (click)="marcarPago(ef.fornecedorId)">
                      Marcar Pago
                    </button>
                  }
                </div>
              } @empty {
                <p class="text-muted">Nenhum fornecedor vinculado.</p>
              }
            </div>
          </div>
        </mat-tab>

        <!-- ── Usuários ────────────────────────────────────────────────── -->
        <mat-tab label="Equipe">
          <div style="padding-top:20px">
            <div class="section-header">
              <h3>Usuários Associados</h3>
            </div>
            <div class="usuario-chips">
              @for (uid of evento()!.usuariosAssociados; track uid) {
                <span class="usuario-chip">
                  {{ nomeUsuario(uid) }}
                  <button class="chip-remove" (click)="desassociar(uid)"><mat-icon>close</mat-icon></button>
                </span>
              }
            </div>
            <div style="margin-top:16px; display:flex; gap:10px; align-items:center">
              <mat-form-field appearance="outline" style="width:240px">
                <mat-label>Adicionar usuário</mat-label>
                <mat-select [(ngModel)]="novoUsuarioId">
                  @for (u of usuariosDisponiveis(); track u.id) { <mat-option [value]="u.id">{{ u.nome }}</mat-option> }
                </mat-select>
              </mat-form-field>
              <button class="btn-primary" (click)="associar()">Associar</button>
            </div>
          </div>
        </mat-tab>
      </mat-tab-group>
    } @else {
      <p class="text-muted">Carregando...</p>
    }

    <!-- Modal Editar Evento -->
    @if (showEditModal()) {
      <div class="modal-backdrop" (click)="closeEditModal()">
        <div class="modal-box" style="max-width:560px" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Editar Evento</h3>
            <button class="modal-close" (click)="closeEditModal()">✕</button>
          </div>
          <div class="dialog-form">
            <mat-form-field appearance="outline"><mat-label>Nome</mat-label>
              <input matInput [(ngModel)]="editForm.nome" /></mat-form-field>
            <div class="dialog-row">
              <mat-form-field appearance="outline">
                <mat-label>Tipo</mat-label>
                <mat-select [(ngModel)]="editForm.tipo">
                  @for (t of tiposOpts; track t) { <mat-option [value]="t">{{ t }}</mat-option> }
                </mat-select>
              </mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Total Convidados</mat-label>
                <input matInput type="number" [(ngModel)]="editForm.totalConvidados" /></mat-form-field>
            </div>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Data do Evento</mat-label>
                <input matInput type="date" [(ngModel)]="editForm.dataEvento" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Horário Início</mat-label>
                <input matInput type="time" [(ngModel)]="editForm.horarioInicio" /></mat-form-field>
            </div>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Local</mat-label>
                <input matInput [(ngModel)]="editForm.localNome" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Endereço</mat-label>
                <input matInput [(ngModel)]="editForm.localEndereco" /></mat-form-field>
            </div>
            <mat-form-field appearance="outline"><mat-label>Observações</mat-label>
              <textarea matInput [(ngModel)]="editForm.observacoes" rows="2"></textarea></mat-form-field>
            @if (editError()) { <div style="color:var(--danger);font-size:13px">{{ editError() }}</div> }
            <div class="dialog-actions">
              <button class="btn-cancel" (click)="closeEditModal()">Cancelar</button>
              <button class="btn-primary" (click)="salvarEdicao()">Salvar</button>
            </div>
          </div>
        </div>
      </div>
    }

    <!-- Modal Tarefa -->
    @if (showTarefaModal()) {
      <div class="modal-backdrop" (click)="closeTarefaModal()">
        <div class="modal-box" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>{{ editandoTarefa() ? 'Editar Tarefa' : 'Nova Tarefa' }}</h3>
            <button class="modal-close" (click)="closeTarefaModal()">✕</button>
          </div>
          <div class="dialog-form">
            <mat-form-field appearance="outline"><mat-label>Título</mat-label>
              <input matInput [(ngModel)]="tarefaForm.titulo" /></mat-form-field>
            <div class="dialog-row">
              <mat-form-field appearance="outline">
                <mat-label>Fase</mat-label>
                <mat-select [(ngModel)]="tarefaForm.fase">
                  @for (f of fasesOpts; track f) { <mat-option [value]="f">{{ f }}</mat-option> }
                </mat-select>
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Prioridade</mat-label>
                <mat-select [(ngModel)]="tarefaForm.prioridade">
                  @for (p of priosOpts; track p) { <mat-option [value]="p">{{ p }}</mat-option> }
                </mat-select>
              </mat-form-field>
            </div>
            <mat-form-field appearance="outline"><mat-label>Prazo</mat-label>
              <input matInput type="date" [(ngModel)]="tarefaForm.prazo" /></mat-form-field>
            @if (error()) { <div style="color:var(--danger);font-size:13px">{{ error() }}</div> }
            <div class="dialog-actions">
              <button class="btn-cancel" (click)="closeTarefaModal()">Cancelar</button>
              <button class="btn-primary" (click)="salvarTarefa()">Salvar</button>
            </div>
          </div>
        </div>
      </div>
    }

    <!-- Modal Fornecedor -->
    @if (showFornModal()) {
      <div class="modal-backdrop" (click)="closeFornModal()">
        <div class="modal-box" (click)="$event.stopPropagation()">
          <div class="modal-header">
            <h3>Adicionar Fornecedor</h3>
            <button class="modal-close" (click)="closeFornModal()">✕</button>
          </div>
          <div class="dialog-form">
            <mat-form-field appearance="outline">
              <mat-label>Fornecedor</mat-label>
              <mat-select [(ngModel)]="fornForm.fornecedorId">
                @for (f of todosForns(); track f.id) { <mat-option [value]="f.id">{{ f.nome }} ({{ f.categoria }})</mat-option> }
              </mat-select>
            </mat-form-field>
            <div class="dialog-row">
              <mat-form-field appearance="outline"><mat-label>Valor Contratado (R$)</mat-label>
                <input matInput type="number" [(ngModel)]="fornForm.valorContratado" /></mat-form-field>
              <mat-form-field appearance="outline"><mat-label>Data Contrato</mat-label>
                <input matInput type="date" [(ngModel)]="fornForm.dataContrato" /></mat-form-field>
            </div>
            @if (fornError()) { <div style="color:var(--danger);font-size:13px">{{ fornError() }}</div> }
            <div class="dialog-actions">
              <button class="btn-cancel" (click)="closeFornModal()">Cancelar</button>
              <button class="btn-primary" (click)="salvarForn()">Adicionar</button>
            </div>
          </div>
        </div>
      </div>
    }
  `
})
export class EventoDetalheComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private api = inject(ApiService);

  evento = signal<EventoDetalheDto | null>(null);
  tarefas = signal<TarefaDto[]>([]);
  todosForns = signal<FornecedorDto[]>([]);
  todosUsuarios = signal<UsuarioDto[]>([]);
  usuariosDisponiveis = signal<UsuarioDto[]>([]);

  novoStatus: StatusEvento = 'Planejamento';
  novoUsuarioId = '';
  statusOpts = STATUS_EVENTO;
  tiposOpts = TIPOS_EVENTO;
  fasesOpts = FASES_TAREFA;
  priosOpts = PRIORIDADES_TAREFA;

  showTarefaModal = signal(false);
  editandoTarefa = signal<TarefaDto | null>(null);
  error = signal('');
  tarefaForm: CriarTarefaRequest = this.emptyTarefa();

  showFornModal = signal(false);
  fornError = signal('');
  fornForm = { fornecedorId: '', valorContratado: 0, dataContrato: '' };

  showEditModal = signal(false);
  editError = signal('');
  editForm: AtualizarEventoRequest = this.emptyEditForm();

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.carregar(id);
    this.api.listarFornecedores(1, 200).subscribe(r => this.todosForns.set(r.items));
    this.api.listarUsuarios().subscribe(u => {
      this.todosUsuarios.set(u);
      this.recalcDisponiveis();
    });
  }

  carregar(id?: string) {
    const eid = id ?? this.route.snapshot.paramMap.get('id')!;
    this.api.obterEvento(eid).subscribe(e => {
      this.evento.set(e);
      this.novoStatus = e.status;
      this.recalcDisponiveis();
    });
    this.api.listarTarefas(eid).subscribe(t => this.tarefas.set(t));
  }

  recalcDisponiveis() {
    const associados = this.evento()?.usuariosAssociados ?? [];
    this.usuariosDisponiveis.set(this.todosUsuarios().filter(u => !associados.includes(u.id)));
  }

  atualizarStatus() {
    const e = this.evento()!;
    this.api.atualizarStatusEvento(e.id, this.novoStatus).subscribe(() => this.carregar());
  }

  // ── Tarefas ─────────────────────────────────────────────────────────────────
  openTarefaModal(t?: TarefaDto) {
    this.editandoTarefa.set(t ?? null);
    const eventoId = this.evento()!.id;
    this.tarefaForm = t
      ? { titulo: t.titulo, fase: t.fase, prioridade: t.prioridade, prazo: t.prazo ?? '', eventoId }
      : this.emptyTarefa();
    this.error.set('');
    this.showTarefaModal.set(true);
  }

  closeTarefaModal() { this.showTarefaModal.set(false); }

  salvarTarefa() {
    const et = this.editandoTarefa();
    const obs = et
      ? this.api.atualizarTarefa(et.id, { titulo: this.tarefaForm.titulo, fase: this.tarefaForm.fase, prioridade: this.tarefaForm.prioridade, prazo: this.tarefaForm.prazo || null })
      : this.api.criarTarefa(this.tarefaForm);
    obs.subscribe({ next: () => { this.closeTarefaModal(); this.carregar(); }, error: err => this.error.set(err.error?.mensagem ?? 'Erro.') });
  }

  toggleTarefa(t: TarefaDto) {
    const obs = t.concluida ? this.api.reabrirTarefa(t.id) : this.api.concluirTarefa(t.id);
    obs.subscribe(() => this.carregar());
  }

  removerTarefa(t: TarefaDto) {
    if (!confirm('Remover tarefa?')) return;
    this.api.removerTarefa(t.id).subscribe(() => this.carregar());
  }

  // ── Fornecedores ─────────────────────────────────────────────────────────────
  openFornModal() { this.fornForm = { fornecedorId: '', valorContratado: 0, dataContrato: '' }; this.fornError.set(''); this.showFornModal.set(true); }
  closeFornModal() { this.showFornModal.set(false); }

  salvarForn() {
    const e = this.evento()!;
    this.api.adicionarFornecedorEvento(e.id, { fornecedorId: this.fornForm.fornecedorId, valorContratado: this.fornForm.valorContratado, dataContrato: this.fornForm.dataContrato || null })
      .subscribe({ next: () => { this.closeFornModal(); this.carregar(); }, error: err => this.fornError.set(err.error?.mensagem ?? 'Erro.') });
  }

  marcarPago(fornecedorId: string) {
    this.api.marcarFornecedorPago(this.evento()!.id, fornecedorId).subscribe(() => this.carregar());
  }

  // ── Editar Evento ────────────────────────────────────────────────────────────
  openEditModal() {
    const e = this.evento()!;
    this.editForm = {
      nome: e.nome,
      tipo: e.tipo,
      dataEvento: e.dataEvento,
      horarioInicio: e.horarioInicio.substring(0, 5),
      localNome: e.localNome,
      localEndereco: e.localEndereco,
      totalConvidados: e.totalConvidados,
      observacoes: e.observacoes ?? ''
    };
    this.editError.set('');
    this.showEditModal.set(true);
  }

  closeEditModal() { this.showEditModal.set(false); }

  salvarEdicao() {
    this.api.atualizarEvento(this.evento()!.id, this.editForm).subscribe({
      next: () => { this.closeEditModal(); this.carregar(); },
      error: err => this.editError.set(err.error?.mensagem ?? 'Erro ao salvar.')
    });
  }

  emptyEditForm(): AtualizarEventoRequest {
    return { nome: '', tipo: 'Casamento', dataEvento: '', horarioInicio: '', localNome: '', localEndereco: '', totalConvidados: 0 };
  }

  // ── Equipe ───────────────────────────────────────────────────────────────────
  associar() {
    if (!this.novoUsuarioId) return;
    this.api.associarUsuarioEvento(this.evento()!.id, this.novoUsuarioId).subscribe(() => { this.novoUsuarioId = ''; this.carregar(); });
  }

  desassociar(uid: string) {
    this.api.desassociarUsuarioEvento(this.evento()!.id, uid).subscribe(() => this.carregar());
  }

  nomeUsuario(uid: string) {
    return this.todosUsuarios().find(u => u.id === uid)?.nome ?? uid.slice(0, 8);
  }

  // ── Helpers ──────────────────────────────────────────────────────────────────
  statusBadge(s: StatusEvento) {
    return { 'badge-sage': s === 'Confirmado', 'badge-gold': s === 'Realizado', 'badge-rose': s === 'Planejamento', 'badge-muted': s === 'Cancelado' };
  }

  prioBadge(p: string) {
    return { 'badge-danger': p === 'Urgente', 'badge-rose': p === 'Alta', 'badge-gold': p === 'Media', 'badge-muted': p === 'Baixa' };
  }

  formatDate(d: string) { return new Date(d + 'T00:00:00').toLocaleDateString('pt-BR'); }
  emptyTarefa(): CriarTarefaRequest { return { titulo: '', fase: 'PreEvento', prioridade: 'Media', prazo: '', eventoId: this.evento()?.id ?? '' }; }
}
