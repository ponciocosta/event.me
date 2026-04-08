namespace EventMe.Domain.Enums;

public enum PerfilUsuario { Administrador, Cliente }
public enum TipoEvento { Casamento, Debutante, Corporativo, Aniversario, Outro }
public enum StatusEvento { Planejamento, Confirmado, Realizado, Cancelado }
public enum FaseTarefa { PreEvento, DiaDoEvento, PosEvento }
public enum PrioridadeTarefa { Baixa, Media, Alta, Urgente }
public enum CategoriaFornecedor
{
    Fotografia, Video, Buffet, Decoracao, Musica,
    Cerimonialista, Vestido, Beleza, Convites, Bolo, Outro
}
public enum StatusPagamento { Pendente, Pago }
