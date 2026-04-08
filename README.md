# Event.me

Sistema de gestão de eventos desenvolvido com Clean Architecture, CQRS e Angular.

---

## Visão Geral

O **Event.me** é uma aplicação web fullstack para gerenciamento de eventos (casamentos, debutantes, corporativos, entre outros). Permite que administradores gerenciem clientes, eventos, fornecedores e tarefas, enquanto clientes acompanham o andamento do próprio evento.

---

## Arquitetura

A aplicação segue os princípios de **Clean Architecture** com separação em 4 camadas no backend e uma SPA no frontend.

```
Event.me/
├── src/
│   ├── EventMe.API              # Camada de apresentação — controllers e middlewares
│   ├── EventMe.Application      # Camada de aplicação — CQRS, handlers, validators, DTOs
│   ├── EventMe.Domain           # Camada de domínio — entidades, enums, eventos de domínio
│   └── EventMe.Infrastructure   # Camada de infraestrutura — EF Core, repositórios, DbContext
├── tests/
│   └── EventMe.UnitTests        # Testes unitários com xUnit
├── frontend/
│   └── event-me-web/            # SPA Angular 21
└── docker-compose.yml           # Infraestrutura local (MySQL)
```

### Padrões utilizados

- **CQRS + MediatR** — separação entre comandos e consultas, com behaviors de validação e logging no pipeline
- **Domain-Driven Design (DDD)** — entidades com fábricas (`Criar(...)`), métodos de negócio encapsulados e eventos de domínio
- **Repository Pattern** — repositórios genéricos (`EfRepository<T>`) com extensões por entidade
- **Pipeline Behaviors** — `ValidationBehavior` (FluentValidation) e `LoggingBehavior` executados automaticamente em toda requisição
- **Domain Events** — `EventoCriadoEvent` dispara criação automática de 13 tarefas padrão ao criar um evento

---

## Stack Tecnológica

### Backend

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 10.0 | Runtime e SDK |
| ASP.NET Core | 10.0 | Web API |
| Entity Framework Core | 9.0.4 | ORM |
| Pomelo MySQL | 9.0.0 | Provider MySQL para EF Core |
| MediatR | 12.4.1 | CQRS e eventos de domínio |
| FluentValidation | 11.11.0 | Validação de comandos e queries |
| BCrypt.Net-Next | 4.0.3 | Hash de senhas (fator 12) |
| Swashbuckle (Swagger) | 10.1.5 | Documentação da API |

### Frontend

| Tecnologia | Versão | Uso |
|---|---|---|
| Angular | 21.2.0 | Framework SPA (standalone components) |
| Angular Material | 21.2.5 | Componentes de UI |
| RxJS | 7.8.0 | Programação reativa |
| TypeScript | 5.9.2 | Linguagem |

### Infraestrutura

| Tecnologia | Versão | Uso |
|---|---|---|
| MySQL | 8.0 | Banco de dados relacional |
| Docker Compose | — | Orquestração do banco em ambiente local |

---

## Banco de Dados

### Configuração Docker

```yaml
Container:  eventme_mysql
Imagem:     mysql:8.0
Porta:      3307 → 3306
Database:   eventme_db
Usuário:    usr_eventme / pwd_eventme
Root:       root / root_eventme
Charset:    utf8mb4_unicode_ci
```

### Tabelas

| Tabela | Descrição |
|---|---|
| `usuarios` | Usuários do sistema com perfil (Administrador / Cliente) |
| `clientes` | Clientes contratantes (suporta casais com dois nomes) |
| `eventos` | Eventos com tipo, status, local e progresso de checklist |
| `fornecedores` | Fornecedores por categoria com avaliação de 0 a 5 |
| `evento_fornecedores` | Vínculo N:N entre eventos e fornecedores com valor e status de pagamento |
| `tarefas` | Tarefas por evento organizadas em fases e prioridades |

---

## Domínio

### Entidades

Todas as entidades herdam de `BaseEntity` com `Id (Guid)`, `CriadoEm` e `AtualizadoEm`.

**Usuario** — autenticação e perfil de acesso  
**Cliente** — contratante do evento, com nome composto calculado (`NomeCompleto`)  
**Evento** — entidade central com `ProgressoChecklist` calculado a partir das tarefas  
**Fornecedor** — prestador de serviço com categoria e avaliação  
**EventoFornecedor** — contrato entre evento e fornecedor com controle de pagamento  
**Tarefa** — item de checklist com fase, prioridade, prazo e flag `Atrasada` (calculada)

### Enums

```
PerfilUsuario:      Administrador | Cliente
TipoEvento:         Casamento | Debutante | Corporativo | Aniversario | Outro
StatusEvento:       Planejamento | Confirmado | Realizado | Cancelado
FaseTarefa:         PreEvento | DiaDoEvento | PosEvento
PrioridadeTarefa:   Baixa | Media | Alta | Urgente
CategoriaFornecedor: Fotografia | Video | Buffet | Decoracao | Musica | Cerimonialista | Vestido | Beleza | Convites | Bolo | Outro
StatusPagamento:    Pendente | Pago
```

---

## API — Endpoints

### Autenticação
```
POST   /api/auth/login           Login e geração de cookie de sessão
POST   /api/auth/logout          Logout (limpa o cookie)
```

### Usuários
```
GET    /api/usuarios             Listar todos [ApenasAdmin]
GET    /api/usuarios/me          Usuário autenticado atual
POST   /api/usuarios             Criar usuário [ApenasAdmin]
PUT    /api/usuarios/{id}        Atualizar usuário [ApenasAdmin]
PATCH  /api/usuarios/{id}/ativo  Ativar / desativar [ApenasAdmin]
PATCH  /api/usuarios/{id}/senha-reset   Resetar senha [ApenasAdmin]
PATCH  /api/usuarios/me/senha    Alterar própria senha
```

### Clientes
```
GET    /api/clientes             Listar com paginação e busca
GET    /api/clientes/{id}        Detalhe
POST   /api/clientes             Criar [ApenasAdmin]
PUT    /api/clientes/{id}        Atualizar [ApenasAdmin]
DELETE /api/clientes/{id}        Remover [ApenasAdmin]
```

### Eventos
```
GET    /api/eventos              Listar por status/cliente (cliente vê apenas os próprios)
GET    /api/eventos/proximos     Próximos N dias
GET    /api/eventos/{id}         Detalhe
POST   /api/eventos              Criar — gera 13 tarefas automaticamente [ApenasAdmin]
PUT    /api/eventos/{id}         Atualizar [ApenasAdmin]
PATCH  /api/eventos/{id}/status  Alterar status [ApenasAdmin]
POST   /api/eventos/{id}/fornecedores                          Adicionar fornecedor [ApenasAdmin]
PATCH  /api/eventos/{id}/fornecedores/{fornecedorId}/pagamento Marcar pagamento [ApenasAdmin]
POST   /api/eventos/{id}/usuarios/{usuarioId}                  Associar usuário [ApenasAdmin]
DELETE /api/eventos/{id}/usuarios/{usuarioId}                  Desassociar usuário [ApenasAdmin]
```

### Fornecedores
```
GET    /api/fornecedores               Listar com filtro por categoria e busca
GET    /api/fornecedores/{id}          Detalhe
POST   /api/fornecedores               Criar [ApenasAdmin]
PUT    /api/fornecedores/{id}          Atualizar [ApenasAdmin]
PATCH  /api/fornecedores/{id}/avaliacao Avaliar (0–5) [ApenasAdmin]
DELETE /api/fornecedores/{id}          Remover [ApenasAdmin]
```

### Tarefas
```
GET    /api/tarefas              Listar por evento / concluídas / atrasadas
POST   /api/tarefas              Criar [ApenasAdmin]
PUT    /api/tarefas/{id}         Atualizar [ApenasAdmin]
PATCH  /api/tarefas/{id}/concluir   Concluir tarefa
PATCH  /api/tarefas/{id}/reabrir    Reabrir tarefa [ApenasAdmin]
DELETE /api/tarefas/{id}         Remover [ApenasAdmin]
```

### Sistema
```
GET    /health    Health check
GET    /swagger   Documentação da API (apenas em desenvolvimento)
```

---

## Autenticação e Autorização

- **Mecanismo**: Cookie HTTP-Only, Secure, SameSite=Lax com expiração de **8 horas** (sliding)
- **Claims**: `sub` (userId), `Name`, `Email`, `Role`, `perfil`
- **Política "ApenasAdmin"**: exige perfil `Administrador`
- **Guards Angular**: `AuthGuard` (autenticação) e `AdminGuard` (perfil Administrador)
- **Interceptor**: adiciona `withCredentials: true` em todas as requisições HTTP

---

## Fluxo de Criação de Evento

```
Admin preenche formulário
  → POST /api/eventos
  → CriarEventoHandler valida cliente
  → Cria entidade Evento
  → Evento.Criar() publica EventoCriadoEvent
  → EventoEfRepository.SalvarAsync() despacha o evento via MediatR
  → EventoCriadoHandler cria 13 tarefas padrão automaticamente
```

---

## Executando o Projeto

### Pré-requisitos

- .NET 10 SDK
- Node.js 20+
- Docker Desktop

### Backend

```bash
# Subir o banco de dados
docker compose up -d

# Executar a API
cd src/EventMe.API
dotnet run
```

A API estará disponível em `https://localhost:7XXX` e o Swagger em `/swagger`.

> Na primeira execução, o sistema cria automaticamente o usuário admin:  
> **Email**: admin@eventme.com.br | **Senha**: EventMe@2026

### Frontend

```bash
cd frontend/event-me-web
npm install
npm start
```

A aplicação estará disponível em `http://localhost:4200`.

---

## Testes

```bash
cd tests/EventMe.UnitTests
dotnet test
```

