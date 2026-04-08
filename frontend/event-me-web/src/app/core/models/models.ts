// ── Enums ─────────────────────────────────────────────────────────────────────
export type PerfilUsuario = 'Administrador' | 'Cliente';
export type TipoEvento = 'Casamento' | 'Debutante' | 'Corporativo' | 'Aniversario' | 'Outro';
export type StatusEvento = 'Planejamento' | 'Confirmado' | 'Realizado' | 'Cancelado';
export type FaseTarefa = 'PreEvento' | 'DiaDoEvento' | 'PosEvento';
export type PrioridadeTarefa = 'Baixa' | 'Media' | 'Alta' | 'Urgente';
export type CategoriaFornecedor = 'Fotografia' | 'Video' | 'Buffet' | 'Decoracao' | 'Musica' |
  'Cerimonialista' | 'Vestido' | 'Beleza' | 'Convites' | 'Bolo' | 'Outro';
export type StatusPagamento = 'Pendente' | 'Pago';

export const TIPOS_EVENTO: TipoEvento[] = ['Casamento', 'Debutante', 'Corporativo', 'Aniversario', 'Outro'];
export const STATUS_EVENTO: StatusEvento[] = ['Planejamento', 'Confirmado', 'Realizado', 'Cancelado'];
export const FASES_TAREFA: FaseTarefa[] = ['PreEvento', 'DiaDoEvento', 'PosEvento'];
export const PRIORIDADES_TAREFA: PrioridadeTarefa[] = ['Baixa', 'Media', 'Alta', 'Urgente'];
export const CATEGORIAS_FORNECEDOR: CategoriaFornecedor[] = [
  'Fotografia', 'Video', 'Buffet', 'Decoracao', 'Musica',
  'Cerimonialista', 'Vestido', 'Beleza', 'Convites', 'Bolo', 'Outro'
];

// ── Auth ──────────────────────────────────────────────────────────────────────
export interface LoginRequest { email: string; senha: string; }
export interface UsuarioLogado { id: string; nome: string; email: string; perfil: PerfilUsuario; trocarSenha: boolean; }
export interface EsqueceuSenhaRequest { email: string; }
export interface TrocarSenhaObrigatorioRequest { novaSenha: string; }

// ── Paginação ─────────────────────────────────────────────────────────────────
export interface PagedResult<T> {
  items: T[];
  total: number;
  pagina: number;
  tamanhoPagina: number;
  totalPaginas: number;
}

// ── Usuário ───────────────────────────────────────────────────────────────────
export interface UsuarioDto {
  id: string;
  nome: string;
  email: string;
  perfil: PerfilUsuario;
  ativo: boolean;
  criadoEm: string;
}
export interface CriarUsuarioRequest { nome: string; email: string; senha: string; perfil: PerfilUsuario; }
export interface AtualizarUsuarioRequest { nome: string; email: string; perfil: PerfilUsuario; }
export interface AlterarSenhaRequest { senhaAtual: string; novaSenha: string; }

// ── Cliente ───────────────────────────────────────────────────────────────────
export interface ClienteDto {
  id: string;
  nomeContratante: string;
  nomeConjuge: string;
  nomeCompleto: string;
  email: string;
  telefone: string;
  dataCasamento: string;
  usuarioResponsavelId: string | null;
}
export interface CriarClienteRequest {
  nomeContratante: string;
  nomeConjuge: string;
  email: string;
  telefone: string;
  dataCasamento?: string | null;
  usuarioResponsavelId?: string | null;
}
export interface AtualizarClienteRequest {
  nomeContratante: string;
  nomeConjuge: string;
  email: string;
  telefone: string;
  dataCasamento?: string | null;
  usuarioResponsavelId?: string | null;
}

// ── Fornecedor ────────────────────────────────────────────────────────────────
export interface FornecedorDto {
  id: string;
  nome: string;
  categoria: CategoriaFornecedor;
  contatoNome: string;
  telefone: string;
  email: string;
  avaliacao: number;
  observacoes: string | null;
}
export interface CriarFornecedorRequest {
  nome: string;
  categoria: CategoriaFornecedor;
  contatoNome: string;
  telefone: string;
  email: string;
  observacoes?: string | null;
}
export interface AtualizarFornecedorRequest extends CriarFornecedorRequest { }

// ── Evento ────────────────────────────────────────────────────────────────────
export interface EventoFornecedorDto {
  id: string;
  fornecedorId: string;
  nomeFornecedor: string;
  categoria: string;
  valorContratado: number;
  statusPagamento: StatusPagamento;
  dataContrato: string | null;
}

export interface EventoResumoDto {
  id: string;
  nome: string;
  tipo: TipoEvento;
  status: StatusEvento;
  dataEvento: string;
  localNome: string;
  clienteId: string;
  nomeCliente: string;
  tarefasConcluidas: number;
  totalTarefas: number;
  progressoChecklist: number;
}

export interface EventoDetalheDto {
  id: string;
  nome: string;
  tipo: TipoEvento;
  status: StatusEvento;
  dataEvento: string;
  horarioInicio: string;
  localNome: string;
  localEndereco: string;
  totalConvidados: number;
  observacoes: string | null;
  clienteId: string;
  nomeCliente: string;
  usuariosAssociados: string[];
  fornecedores: EventoFornecedorDto[];
  tarefasConcluidas: number;
  totalTarefas: number;
  progressoChecklist: number;
}

export interface CriarEventoRequest {
  nome: string;
  tipo: TipoEvento;
  dataEvento: string;
  horarioInicio: string;
  localNome: string;
  localEndereco: string;
  totalConvidados: number;
  clienteId: string;
  observacoes?: string | null;
}
export interface AtualizarEventoRequest {
  nome: string;
  tipo: TipoEvento;
  dataEvento: string;
  horarioInicio: string;
  localNome: string;
  localEndereco: string;
  totalConvidados: number;
  observacoes?: string | null;
}
export interface AdicionarFornecedorRequest {
  fornecedorId: string;
  valorContratado: number;
  dataContrato?: string | null;
  observacoes?: string | null;
}

// ── Tarefa ────────────────────────────────────────────────────────────────────
export interface TarefaDto {
  id: string;
  titulo: string;
  fase: FaseTarefa;
  prioridade: PrioridadeTarefa;
  concluida: boolean;
  atrasada: boolean;
  prazo: string | null;
  eventoId: string;
}
export interface CriarTarefaRequest {
  titulo: string;
  fase: FaseTarefa;
  prioridade: PrioridadeTarefa;
  prazo?: string | null;
  eventoId: string;
}
export interface AtualizarTarefaRequest {
  titulo: string;
  fase: FaseTarefa;
  prioridade: PrioridadeTarefa;
  prazo?: string | null;
}
