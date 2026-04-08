import { Component, inject, signal, OnInit } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { DecimalPipe } from '@angular/common';
import { ApiService } from '../../core/services/api.service';
import { AuthService } from '../../core/services/auth.service';
import { ThemeService } from '../../core/services/theme.service';
import { EventoDetalheDto, TarefaDto } from '../../core/models/models';

@Component({
  selector: 'app-portal',
  imports: [MatIconModule, MatCheckboxModule, DecimalPipe],
  styles: [`
    .portal { min-height: 100vh; background: var(--surface); }
    .portal-header {
      background: var(--rose); color: #fff; padding: 28px 32px 60px;
      position: relative;
    }
    .portal-header h1 { font-family: 'Cormorant Garamond', serif; font-size: 36px; color: #fff; }
    .portal-header p { opacity: .85; margin-top: 4px; }
    .header-actions { position: absolute; top: 20px; right: 24px; display: flex; gap: 8px; }
    .hdr-btn { background: rgba(255,255,255,.2); border: none; border-radius: 8px; color: #fff; padding: 6px 12px; cursor: pointer; display: flex; align-items: center; gap: 4px; font-size: 13px; mat-icon { font-size: 16px; } }
    .portal-content { max-width: 860px; margin: -40px auto 40px; padding: 0 20px; }
    .info-card { background: var(--white); border-radius: var(--radius); box-shadow: var(--card-shadow); padding: 20px 24px; margin-bottom: 16px; }
    .info-card h3 { font-size: 20px; margin-bottom: 12px; }
    .info-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 10px; }
    .info-item label { font-size: 11px; text-transform: uppercase; color: var(--muted); display: block; }
    .info-item span { font-size: 15px; }
    .progress-row { display: flex; align-items: center; gap: 12px; margin-top: 12px; }
    .progress-pct { font-size: 24px; font-weight: 600; color: var(--rose); }
    .tarefa-list { display: flex; flex-direction: column; gap: 6px; }
    .tarefa-item { display: flex; align-items: center; gap: 8px; padding: 8px 0; border-bottom: 1px solid var(--border); font-size: 14px; }
    .tarefa-item:last-child { border-bottom: none; }
    .concluida-label { text-decoration: line-through; opacity: .6; }
    .fase-label { font-size: 11px; color: var(--muted); flex: 1; text-align: right; }
    .fase-group { margin-bottom: 20px; }
    .fase-group h4 { font-size: 14px; font-weight: 600; color: var(--muted); text-transform: uppercase; letter-spacing: .06em; margin-bottom: 8px; }
  `],
  template: `
    <div class="portal">
      <div class="portal-header">
        <div class="header-actions">
          <button class="hdr-btn" (click)="theme.toggle()">
            <mat-icon>{{ theme.dark() ? 'light_mode' : 'dark_mode' }}</mat-icon>
          </button>
          <button class="hdr-btn" (click)="logout()">
            <mat-icon>logout</mat-icon> Sair
          </button>
        </div>
        <h1>Event.me</h1>
        <p>{{ auth.user()?.nome }}</p>
      </div>

      <div class="portal-content">
        @if (evento()) {
          <div class="info-card">
            <h3>{{ evento()!.nome }}</h3>
            <div class="info-grid">
              <div class="info-item"><label>Data</label><span>{{ formatDate(evento()!.dataEvento) }}</span></div>
              <div class="info-item"><label>Horário</label><span>{{ evento()!.horarioInicio }}</span></div>
              <div class="info-item"><label>Local</label><span>{{ evento()!.localNome }}</span></div>
              <div class="info-item"><label>Endereço</label><span>{{ evento()!.localEndereco }}</span></div>
              <div class="info-item"><label>Convidados</label><span>{{ evento()!.totalConvidados }}</span></div>
              <div class="info-item"><label>Status</label><span>{{ evento()!.status }}</span></div>
            </div>
            <div class="progress-row">
              <div>
                <div style="font-size:12px;color:var(--muted)">Progresso do checklist</div>
                <div class="progress-pct">{{ evento()!.progressoChecklist | number:'1.0-0' }}%</div>
              </div>
              <div class="progress-bar-track" style="flex:1">
                <div class="progress-bar-fill" [style.width.%]="evento()!.progressoChecklist"></div>
              </div>
              <div style="font-size:13px;color:var(--muted)">{{ evento()!.tarefasConcluidas }}/{{ evento()!.totalTarefas }}</div>
            </div>
          </div>

          <div class="info-card">
            <h3>Checklist</h3>
            @for (fase of ['PreEvento', 'DiaDoEvento', 'PosEvento']; track fase) {
              @let faseTarefas = tarefasPorFase(fase);
              @if (faseTarefas.length > 0) {
                <div class="fase-group">
                  <h4>{{ faseLabel(fase) }}</h4>
                  <div class="tarefa-list">
                    @for (t of faseTarefas; track t.id) {
                      <div class="tarefa-item">
                        <mat-checkbox [checked]="t.concluida" (change)="toggleTarefa(t)" />
                        <span [class.concluida-label]="t.concluida">{{ t.titulo }}</span>
                        @if (t.prazo) { <span class="fase-label">{{ formatDate(t.prazo) }}</span> }
                      </div>
                    }
                  </div>
                </div>
              }
            }
          </div>
        } @else {
          <div class="info-card">
            <p class="text-muted">Carregando informações do seu evento...</p>
          </div>
        }
      </div>
    </div>
  `
})
export class PortalComponent implements OnInit {
  auth = inject(AuthService);
  theme = inject(ThemeService);
  private api = inject(ApiService);

  evento = signal<EventoDetalheDto | null>(null);
  tarefas = signal<TarefaDto[]>([]);

  ngOnInit() {
    // O backend já filtra por clienteId quando o usuário tem perfil Cliente
    this.api.listarEventos(undefined, undefined, undefined, 1, 1).subscribe(r => {
      if (r.items.length > 0) {
        const id = r.items[0].id;
        this.api.obterEvento(id).subscribe(e => this.evento.set(e));
        this.api.listarTarefas(id).subscribe(t => this.tarefas.set(t));
      }
    });
  }

  tarefasPorFase(fase: string) {
    return this.tarefas().filter(t => t.fase === fase);
  }

  faseLabel(fase: string) {
    const map: Record<string, string> = { PreEvento: 'Pré-Evento', DiaDoEvento: 'Dia do Evento', PosEvento: 'Pós-Evento' };
    return map[fase] ?? fase;
  }

  toggleTarefa(t: TarefaDto) {
    const obs = t.concluida ? this.api.reabrirTarefa(t.id) : this.api.concluirTarefa(t.id);
    obs.subscribe(() => {
      if (this.evento()) {
        this.api.listarTarefas(this.evento()!.id).subscribe(ts => this.tarefas.set(ts));
        this.api.obterEvento(this.evento()!.id).subscribe(e => this.evento.set(e));
      }
    });
  }

  formatDate(d: string) { return new Date(d + 'T00:00:00').toLocaleDateString('pt-BR'); }

  logout() { this.auth.logout().subscribe(); }
}
