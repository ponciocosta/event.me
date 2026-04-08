import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  LoginRequest, UsuarioLogado, UsuarioDto, CriarUsuarioRequest, AtualizarUsuarioRequest, AlterarSenhaRequest,
  EsqueceuSenhaRequest, TrocarSenhaObrigatorioRequest,
  ClienteDto, CriarClienteRequest, AtualizarClienteRequest,
  FornecedorDto, CriarFornecedorRequest, AtualizarFornecedorRequest,
  EventoResumoDto, EventoDetalheDto, CriarEventoRequest, AtualizarEventoRequest, AdicionarFornecedorRequest,
  TarefaDto, CriarTarefaRequest, AtualizarTarefaRequest,
  PagedResult, StatusEvento
} from '../models/models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private base = '/api';

  // ── Auth ────────────────────────────────────────────────────────────────────
  login(body: LoginRequest): Observable<UsuarioLogado> {
    return this.http.post<UsuarioLogado>(`${this.base}/auth/login`, body);
  }
  logout(): Observable<void> {
    return this.http.post<void>(`${this.base}/auth/logout`, {});
  }
  esqueceuSenha(body: EsqueceuSenhaRequest): Observable<{ mensagem: string }> {
    return this.http.post<{ mensagem: string }>(`${this.base}/auth/esqueceu-senha`, body);
  }
  trocarSenhaObrigatorio(body: TrocarSenhaObrigatorioRequest): Observable<void> {
    return this.http.patch<void>(`${this.base}/auth/trocar-senha-obrigatorio`, body);
  }
  me(): Observable<UsuarioLogado> {
    return this.http.get<UsuarioLogado>(`${this.base}/usuarios/me`);
  }

  // ── Usuários ────────────────────────────────────────────────────────────────
  listarUsuarios(): Observable<UsuarioDto[]> {
    return this.http.get<UsuarioDto[]>(`${this.base}/usuarios`);
  }
  obterUsuario(id: string): Observable<UsuarioDto> {
    return this.http.get<UsuarioDto>(`${this.base}/usuarios/${id}`);
  }
  criarUsuario(body: CriarUsuarioRequest): Observable<UsuarioDto> {
    return this.http.post<UsuarioDto>(`${this.base}/usuarios`, body);
  }
  atualizarUsuario(id: string, body: AtualizarUsuarioRequest): Observable<UsuarioDto> {
    return this.http.put<UsuarioDto>(`${this.base}/usuarios/${id}`, body);
  }
  atualizarAtivoUsuario(id: string, ativo: boolean): Observable<void> {
    return this.http.patch<void>(`${this.base}/usuarios/${id}/ativo`, JSON.stringify(ativo), {
      headers: { 'Content-Type': 'application/json' }
    });
  }
  resetSenhaAdmin(id: string, novaSenha: string): Observable<void> {
    return this.http.patch<void>(`${this.base}/usuarios/${id}/senha-reset`, JSON.stringify(novaSenha), {
      headers: { 'Content-Type': 'application/json' }
    });
  }
  alterarSenha(body: AlterarSenhaRequest): Observable<void> {
    return this.http.patch<void>(`${this.base}/usuarios/me/senha`, body);
  }

  // ── Clientes ────────────────────────────────────────────────────────────────
  listarClientes(pagina = 1, tamanho = 20): Observable<PagedResult<ClienteDto>> {
    const params = new HttpParams().set('pagina', pagina).set('tamanhoPagina', tamanho);
    return this.http.get<PagedResult<ClienteDto>>(`${this.base}/clientes`, { params });
  }
  obterCliente(id: string): Observable<ClienteDto> {
    return this.http.get<ClienteDto>(`${this.base}/clientes/${id}`);
  }
  criarCliente(body: CriarClienteRequest): Observable<ClienteDto> {
    return this.http.post<ClienteDto>(`${this.base}/clientes`, body);
  }
  atualizarCliente(id: string, body: AtualizarClienteRequest): Observable<ClienteDto> {
    return this.http.put<ClienteDto>(`${this.base}/clientes/${id}`, body);
  }
  removerCliente(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/clientes/${id}`);
  }

  // ── Fornecedores ────────────────────────────────────────────────────────────
  listarFornecedores(pagina = 1, tamanho = 20): Observable<PagedResult<FornecedorDto>> {
    const params = new HttpParams().set('pagina', pagina).set('tamanhoPagina', tamanho);
    return this.http.get<PagedResult<FornecedorDto>>(`${this.base}/fornecedores`, { params });
  }
  obterFornecedor(id: string): Observable<FornecedorDto> {
    return this.http.get<FornecedorDto>(`${this.base}/fornecedores/${id}`);
  }
  criarFornecedor(body: CriarFornecedorRequest): Observable<FornecedorDto> {
    return this.http.post<FornecedorDto>(`${this.base}/fornecedores`, body);
  }
  atualizarFornecedor(id: string, body: AtualizarFornecedorRequest): Observable<FornecedorDto> {
    return this.http.put<FornecedorDto>(`${this.base}/fornecedores/${id}`, body);
  }
  atualizarAvaliacaoFornecedor(id: string, avaliacao: number): Observable<void> {
    return this.http.patch<void>(`${this.base}/fornecedores/${id}/avaliacao`, { avaliacao });
  }
  removerFornecedor(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/fornecedores/${id}`);
  }

  // ── Eventos ─────────────────────────────────────────────────────────────────
  listarEventos(status?: StatusEvento, clienteId?: string, usuarioId?: string, pagina = 1, tamanho = 20): Observable<PagedResult<EventoResumoDto>> {
    let params = new HttpParams().set('pagina', pagina).set('tamanhoPagina', tamanho);
    if (status) params = params.set('status', status);
    if (clienteId) params = params.set('clienteId', clienteId);
    if (usuarioId) params = params.set('usuarioId', usuarioId);
    return this.http.get<PagedResult<EventoResumoDto>>(`${this.base}/eventos`, { params });
  }
  listarProximosEventos(dias = 90): Observable<EventoResumoDto[]> {
    return this.http.get<EventoResumoDto[]>(`${this.base}/eventos/proximos`, { params: new HttpParams().set('dias', dias) });
  }
  obterEvento(id: string): Observable<EventoDetalheDto> {
    return this.http.get<EventoDetalheDto>(`${this.base}/eventos/${id}`);
  }
  criarEvento(body: CriarEventoRequest): Observable<EventoDetalheDto> {
    return this.http.post<EventoDetalheDto>(`${this.base}/eventos`, body);
  }
  atualizarEvento(id: string, body: AtualizarEventoRequest): Observable<EventoDetalheDto> {
    return this.http.put<EventoDetalheDto>(`${this.base}/eventos/${id}`, body);
  }
  atualizarStatusEvento(id: string, novoStatus: StatusEvento): Observable<void> {
    return this.http.patch<void>(`${this.base}/eventos/${id}/status`, JSON.stringify(novoStatus), {
      headers: { 'Content-Type': 'application/json' }
    });
  }
  adicionarFornecedorEvento(eventoId: string, body: AdicionarFornecedorRequest): Observable<void> {
    return this.http.post<void>(`${this.base}/eventos/${eventoId}/fornecedores`, body);
  }
  marcarFornecedorPago(eventoId: string, fornecedorId: string): Observable<void> {
    return this.http.patch<void>(`${this.base}/eventos/${eventoId}/fornecedores/${fornecedorId}/pagamento`, {});
  }
  associarUsuarioEvento(eventoId: string, usuarioId: string): Observable<void> {
    return this.http.post<void>(`${this.base}/eventos/${eventoId}/usuarios/${usuarioId}`, {});
  }
  desassociarUsuarioEvento(eventoId: string, usuarioId: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/eventos/${eventoId}/usuarios/${usuarioId}`);
  }

  // ── Tarefas ─────────────────────────────────────────────────────────────────
  listarTarefas(eventoId?: string): Observable<TarefaDto[]> {
    let params = new HttpParams();
    if (eventoId) params = params.set('eventoId', eventoId);
    return this.http.get<TarefaDto[]>(`${this.base}/tarefas`, { params });
  }
  criarTarefa(body: CriarTarefaRequest): Observable<TarefaDto> {
    return this.http.post<TarefaDto>(`${this.base}/tarefas`, body);
  }
  atualizarTarefa(id: string, body: AtualizarTarefaRequest): Observable<TarefaDto> {
    return this.http.put<TarefaDto>(`${this.base}/tarefas/${id}`, body);
  }
  concluirTarefa(id: string): Observable<void> {
    return this.http.patch<void>(`${this.base}/tarefas/${id}/concluir`, {});
  }
  reabrirTarefa(id: string): Observable<void> {
    return this.http.patch<void>(`${this.base}/tarefas/${id}/reabrir`, {});
  }
  removerTarefa(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/tarefas/${id}`);
  }
}
