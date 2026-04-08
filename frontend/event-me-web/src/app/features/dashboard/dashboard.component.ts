import { Component, inject, signal, OnInit } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/services/api.service';
import { EventoResumoDto } from '../../core/models/models';

@Component({
  selector: 'app-dashboard',
  imports: [MatCardModule, MatIconModule, RouterLink],
  styles: [`
    .stats { display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 16px; margin-bottom: 28px; }
    .stat-card {
      background: var(--white);
      border-radius: var(--radius);
      box-shadow: var(--card-shadow);
      padding: 20px;
      display: flex; align-items: center; gap: 16px;
    }
    .stat-icon {
      width: 48px; height: 48px; border-radius: 12px;
      display: flex; align-items: center; justify-content: center;
      mat-icon { font-size: 24px; color: #fff; }
    }
    .stat-info { h3 { font-size: 26px; } p { color: var(--muted); font-size: 13px; } }
    .proximos-section h3 { font-family: 'Cormorant Garamond', serif; font-size: 22px; margin-bottom: 14px; }
    .evento-row {
      background: var(--white);
      border-radius: 8px;
      padding: 14px 16px;
      margin-bottom: 8px;
      display: flex; align-items: center; gap: 12px;
      box-shadow: var(--card-shadow);
      text-decoration: none; color: var(--ink);
      transition: box-shadow .15s;
      &:hover { box-shadow: 0 4px 16px rgba(0,0,0,.12); }
    }
    .evento-data { font-size: 13px; color: var(--muted); min-width: 90px; }
    .evento-nome { flex: 1; font-weight: 500; }
    .evento-cliente { font-size: 13px; color: var(--muted); }
  `],
  template: `
    <div class="page-header">
      <h2>Dashboard</h2>
    </div>

    <div class="stats">
      <div class="stat-card">
        <div class="stat-icon" style="background: var(--rose)"><mat-icon>event</mat-icon></div>
        <div class="stat-info"><h3>{{ stats().planejamento }}</h3><p>Em Planejamento</p></div>
      </div>
      <div class="stat-card">
        <div class="stat-icon" style="background: var(--sage)"><mat-icon>check_circle</mat-icon></div>
        <div class="stat-info"><h3>{{ stats().confirmado }}</h3><p>Confirmados</p></div>
      </div>
      <div class="stat-card">
        <div class="stat-icon" style="background: var(--gold)"><mat-icon>celebration</mat-icon></div>
        <div class="stat-info"><h3>{{ stats().realizado }}</h3><p>Realizados</p></div>
      </div>
      <div class="stat-card">
        <div class="stat-icon" style="background: var(--muted)"><mat-icon>cancel</mat-icon></div>
        <div class="stat-info"><h3>{{ stats().cancelado }}</h3><p>Cancelados</p></div>
      </div>
    </div>

    <div class="proximos-section">
      <h3>Próximos Eventos (90 dias)</h3>
      @for (e of proximos(); track e.id) {
        <a class="evento-row" [routerLink]="['/eventos', e.id]">
          <span class="evento-data">{{ formatDate(e.dataEvento) }}</span>
          <span class="evento-nome">{{ e.nome }}</span>
          <span class="evento-cliente">{{ e.nomeCliente }}</span>
        </a>
      } @empty {
        <p class="text-muted">Nenhum evento nos próximos 90 dias.</p>
      }
    </div>
  `
})
export class DashboardComponent implements OnInit {
  private api = inject(ApiService);

  proximos = signal<EventoResumoDto[]>([]);
  stats = signal({ planejamento: 0, confirmado: 0, realizado: 0, cancelado: 0 });

  ngOnInit() {
    this.api.listarProximosEventos().subscribe(e => this.proximos.set(e));
    this.api.listarEventos(undefined, undefined, undefined, 1, 200).subscribe(r => {
      this.stats.set({
        planejamento: r.items.filter(e => e.status === 'Planejamento').length,
        confirmado: r.items.filter(e => e.status === 'Confirmado').length,
        realizado: r.items.filter(e => e.status === 'Realizado').length,
        cancelado: r.items.filter(e => e.status === 'Cancelado').length,
      });
    });
  }

  formatDate(d: string) {
    return new Date(d + 'T00:00:00').toLocaleDateString('pt-BR');
  }
}
