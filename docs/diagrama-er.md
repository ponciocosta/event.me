# Diagramas de Banco de Dados — Event.me

## MER — Modelo Entidade-Relacionamento (Conceitual)

```mermaid
erDiagram
    USUARIO {
        uuid id PK
        string nome
        string email
        string perfil
        bool ativo
        bool trocarSenha
    }

    CLIENTE {
        uuid id PK
        string nomeContratante
        string nomeConjuge
        string email
        string telefone
        date dataCasamento
        uuid usuarioResponsavelId FK
    }

    EVENTO {
        uuid id PK
        string nome
        enum tipo
        enum status
        date dataEvento
        time horarioInicio
        string localNome
        string localEndereco
        int totalConvidados
        text observacoes
        uuid clienteId FK
    }

    FORNECEDOR {
        uuid id PK
        string nome
        enum categoria
        string contatoNome
        string telefone
        string email
        decimal avaliacao
        text observacoes
    }

    EVENTO_FORNECEDOR {
        uuid id PK
        uuid eventoId FK
        uuid fornecedorId FK
        decimal valorContratado
        enum statusPagamento
        date dataContrato
        text observacoes
    }

    TAREFA {
        uuid id PK
        string titulo
        enum fase
        enum prioridade
        bool concluida
        date prazo
        uuid eventoId FK
    }

    USUARIO ||--o{ CLIENTE         : "é responsável por"
    CLIENTE  ||--o{ EVENTO         : "contrata"
    EVENTO   ||--o{ TAREFA         : "possui"
    EVENTO   ||--o{ EVENTO_FORNECEDOR : "contrata"
    FORNECEDOR ||--o{ EVENTO_FORNECEDOR : "é contratado em"
    USUARIO  }o--o{ EVENTO         : "integra equipe (JSON)"
```

---

## DER — Diagrama Entidade-Relacionamento (Físico / MySQL)

```mermaid
erDiagram
    usuarios {
        char(36)      Id           PK
        varchar(200)  Nome
        varchar(200)  Email        UK
        varchar(500)  SenhaHash
        varchar(50)   Perfil       "Administrador | Cliente"
        tinyint(1)    Ativo        "DEFAULT 1"
        tinyint(1)    TrocarSenha  "DEFAULT 0"
        datetime(6)   CriadoEm
        datetime(6)   AtualizadoEm
    }

    clientes {
        char(36)      Id                    PK
        varchar(200)  NomeContratante
        varchar(200)  NomeConjuge
        varchar(200)  Email
        varchar(50)   Telefone
        date          DataCasamento         "NULL"
        char(36)      UsuarioResponsavelId  FK "NULL → SET NULL"
        datetime(6)   CriadoEm
        datetime(6)   AtualizadoEm
    }

    eventos {
        char(36)      Id                  PK
        varchar(300)  Nome
        varchar(50)   Tipo                "Casamento | Debutante | ..."
        varchar(50)   Status              "Planejamento | Confirmado | ..."
        date          DataEvento
        time(6)       HorarioInicio
        varchar(300)  LocalNome
        varchar(500)  LocalEndereco
        int           TotalConvidados
        longtext      Observacoes         "NULL"
        char(36)      ClienteId           FK "CASCADE"
        json          UsuariosAssociados  "[ uuid, ... ]"
        datetime(6)   CriadoEm
        datetime(6)   AtualizadoEm
    }

    fornecedores {
        char(36)      Id           PK
        varchar(200)  Nome
        varchar(50)   Categoria    "Fotografia | Buffet | ..."
        varchar(200)  ContatoNome
        varchar(50)   Telefone
        varchar(200)  Email
        decimal(3_1)  Avaliacao    "0..5"
        longtext      Observacoes  "NULL"
        datetime(6)   CriadoEm
        datetime(6)   AtualizadoEm
    }

    evento_fornecedores {
        char(36)       Id               PK
        char(36)       EventoId         FK "CASCADE"
        char(36)       FornecedorId     FK "CASCADE"
        decimal(15_2)  ValorContratado
        varchar(50)    StatusPagamento  "Pendente | Pago"
        date           DataContrato     "NULL"
        longtext       Observacoes      "NULL"
        datetime(6)    CriadoEm
        datetime(6)    AtualizadoEm
    }

    tarefas {
        char(36)     Id           PK
        varchar(300) Titulo
        varchar(50)  Fase         "PreEvento | DiaDoEvento | PosEvento"
        varchar(50)  Prioridade   "Baixa | Media | Alta | Urgente"
        tinyint(1)   Concluida    "DEFAULT 0"
        date         Prazo        "NULL"
        char(36)     EventoId     FK "CASCADE"
        datetime(6)  CriadoEm
        datetime(6)  AtualizadoEm
    }

    usuarios          ||--o{ clientes              : "UsuarioResponsavelId → Id"
    clientes          ||--o{ eventos               : "ClienteId → Id"
    eventos           ||--o{ tarefas               : "EventoId → Id"
    eventos           ||--o{ evento_fornecedores   : "EventoId → Id"
    fornecedores      ||--o{ evento_fornecedores   : "FornecedorId → Id"
```

---

## Legenda de Cardinalidades

| Notação Mermaid | Significado                        |
|-----------------|------------------------------------|
| `\|\|`          | Exatamente um (obrigatório)        |
| `o\|`           | Zero ou um (opcional)              |
| `\|{`           | Um ou muitos                       |
| `o{`            | Zero ou muitos                     |

## Regras de Negócio Relevantes

| Relação                            | Cardinalidade | Comportamento FK     |
|------------------------------------|---------------|----------------------|
| Usuário → Cliente                  | 0..1 : 0..N   | SET NULL ao excluir  |
| Cliente → Evento                   | 1 : 0..N      | CASCADE ao excluir   |
| Evento → Tarefa                    | 1 : 0..N      | CASCADE ao excluir   |
| Evento → EventoFornecedor          | 1 : 0..N      | CASCADE ao excluir   |
| Fornecedor → EventoFornecedor      | 1 : 0..N      | CASCADE ao excluir   |
| Evento ↔ Usuário (equipe)          | N : N         | JSON — sem FK física |

> **Renderização:** abra este arquivo no VS Code com a extensão **Markdown Preview Mermaid Support**,
> no GitHub (renderiza nativamente) ou em [mermaid.live](https://mermaid.live).
