# DATA-MODEL — Ordo

> Versão 1.0 · 2026-12-11 · Deriva de [SPEC.md](SPEC.md) e [DESIGN.md](DESIGN.md)
> Nomes de código em inglês (CONSTITUTION IV.1). PostgreSQL 17 via EF Core + Npgsql.

---

## 1. Agregados

| Raiz de agregado | Entidades internas | Repositório |
|---|---|---|
| `Project` | — | `IProjectRepository` |
| `TaskItem` | `ChecklistItem`, `Comment`, referências a `Tag` | `ITaskItemRepository` |
| `Tag` | — | `ITagRepository` |
| `Attachment` | `AttachmentContent` (bytes) | `IAttachmentRepository` |
| `Sprint` | — | `ISprintRepository` |
| `TimeEntry` | — | `ITimeEntryRepository` |
| `UserPreferences` | — | `IUserPreferencesRepository` |

- A entidade de tarefa se chama `TaskItem` para não conflitar com `System.Threading.Tasks.Task` (D-019).
- Agregados se referenciam apenas por **Id**, nunca por navegação de objeto entre agregados.
- Toda raiz tem `OwnerId` (CONSTITUTION VI.1).

## 2. Diagrama

```mermaid
erDiagram
    AspNetUsers ||--o{ Project : owns
    AspNetUsers ||--o| UserPreferences : has
    Project ||--o{ TaskItem : contains
    Project ||--o{ Sprint : plans
    Sprint |o--o{ TaskItem : includes
    TaskItem ||--o{ ChecklistItem : has
    TaskItem ||--o{ Comment : has
    TaskItem ||--o{ TaskItemTag : tagged
    Tag ||--o{ TaskItemTag : applied
    TaskItem ||--o{ Attachment : has
    Attachment ||--|| AttachmentContent : stores
    TaskItem ||--o{ TimeEntry : tracks
```

## 3. Enumerações

| Enum | Valores (int) | Rótulo na UI |
|---|---|---|
| `TaskStatus` | `ToDo = 0`, `InProgress = 1`, `Done = 2` | A fazer / Fazendo / Feito |
| `TaskPriority` | `Low = 0`, `Medium = 1`, `High = 2`, `Urgent = 3` | Baixa / Média / Alta / Urgente |
| `SprintStatus` | `Planned = 0`, `Active = 1`, `Closed = 2` | Planejada / Ativa / Encerrada |

> Nome `TaskStatus` também colide com `System.Threading.Tasks.TaskStatus`; usar `using` explícito ou nomear `TaskItemStatus` na implementação — escolher um e manter.

Enums persistidos como `smallint`.

## 4. Tabelas

Convenções: `Id` é `uuid` (gerado na aplicação com `Guid.CreateVersion7()`), datas/horas em `timestamptz` (UTC), datas sem hora em `date`. `OwnerId` é `text` (Id do `IdentityUser`).

### Project

| Coluna | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| OwnerId | text | obrigatório |
| Name | varchar(100) | obrigatório, sem espaços nas pontas |
| Description | varchar(2000) | opcional |
| IsArchived | boolean | padrão `false` |
| CreatedAt | timestamptz | |
| ArchivedAt | timestamptz null | preenchido ao arquivar, limpo ao desarquivar |

Índice: `(OwnerId, IsArchived)`.
Sem exclusão física (D-020).

### TaskItem

| Coluna | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| OwnerId | text | obrigatório |
| ProjectId | uuid FK → Project | obrigatório |
| SprintId | uuid FK → Sprint null | mesma `ProjectId` da tarefa; `null` = backlog |
| Title | varchar(200) | obrigatório |
| Description | varchar(10000) | opcional |
| Status | smallint | padrão `ToDo` |
| Priority | smallint | padrão `Medium` |
| DueDate | date null | |
| Position | int | ordem dentro da coluna (ProjectId + Status) |
| CreatedAt | timestamptz | |
| UpdatedAt | timestamptz | |
| CompletedAt | timestamptz null | definido ao entrar em `Done`, limpo ao sair |

Índices: `(ProjectId, Status, Position)`, `(OwnerId, DueDate)`, `(SprintId)`.
Exclusão em cascata: `ChecklistItem`, `Comment`, `TaskItemTag`, `Attachment` (+ conteúdo), `TimeEntry`.

### ChecklistItem (interna de TaskItem)

| Coluna | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| TaskItemId | uuid FK | |
| Text | varchar(200) | obrigatório |
| IsDone | boolean | |
| Position | int | |

### Comment (interna de TaskItem)

| Coluna | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| TaskItemId | uuid FK | |
| Body | varchar(5000) | obrigatório |
| CreatedAt | timestamptz | |
| EditedAt | timestamptz null | |

### Tag

| Coluna | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| OwnerId | text | |
| Name | varchar(50) | obrigatório; único por dono ignorando maiúsculas |
| Color | char(7) | hex `#RRGGBB` |

Índice único: `(OwnerId, lower(Name))`.

### TaskItemTag

| Coluna | Tipo |
|---|---|
| TaskItemId | uuid FK, PK composta |
| TagId | uuid FK, PK composta |

### Attachment / AttachmentContent

Metadados e bytes em tabelas separadas para que listar anexos nunca carregue o conteúdo (D-005).

| Attachment | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| OwnerId | text | |
| TaskItemId | uuid FK | |
| FileName | varchar(255) | obrigatório, sem caminho |
| ContentType | varchar(100) | |
| SizeBytes | int | `1 ≤ SizeBytes ≤ 10_485_760` |
| UploadedAt | timestamptz | |

| AttachmentContent | Tipo |
|---|---|
| AttachmentId | uuid PK/FK → Attachment (cascata) |
| Data | bytea |

### Sprint

| Coluna | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| OwnerId | text | |
| ProjectId | uuid FK | |
| Name | varchar(100) | obrigatório |
| Goal | varchar(1000) null | |
| StartDate | date | |
| EndDate | date | `EndDate ≥ StartDate` |
| Status | smallint | `Planned → Active → Closed` (sem volta) |
| ClosedAt | timestamptz null | |

Índice único parcial: `(ProjectId) WHERE Status = 1` — uma sprint ativa por projeto.

### TimeEntry

| Coluna | Tipo | Regra |
|---|---|---|
| Id | uuid PK | |
| OwnerId | text | |
| TaskItemId | uuid FK | |
| StartedAt | timestamptz | |
| EndedAt | timestamptz null | `null` = cronômetro rodando; `EndedAt > StartedAt` |
| Note | varchar(500) null | |
| IsManual | boolean | |

Índice único parcial: `(OwnerId) WHERE EndedAt IS NULL` — um cronômetro rodando por usuário.
Duração é calculada (`EndedAt - StartedAt`), não armazenada.

### UserPreferences

| Coluna | Tipo | Regra |
|---|---|---|
| OwnerId | text PK | |
| NotificationEmail | varchar(256) null | e-mail válido |
| DigestEnabled | boolean | padrão `false` até configurar e-mail |
| DigestHour | smallint | 0–23, padrão 8 |
| TimeZoneId | varchar(64) | padrão `America/Sao_Paulo` (D-023) |
| LastDigestSentOn | date null | garante no máximo um envio por dia |
| LastOpenedProjectId | uuid null | atalho do dashboard para o último Kanban |

### Identity

Tabelas padrão do ASP.NET Core Identity (`AspNetUsers`, `AspNetRoles` etc.) no mesmo banco e no mesmo `DbContext` (`OrdoDbContext : IdentityDbContext`).

## 5. Invariantes por agregado (devem ter teste — CONSTITUTION III)

| Agregado | Invariante |
|---|---|
| Project | Nome 1–100 caracteres após trim. Arquivado não aceita edição (exceto desarquivar). |
| TaskItem | Título 1–200. `CompletedAt` existe se e somente se `Status = Done`. Tarefa de projeto arquivado não aceita alteração (verificado no serviço de aplicação). `SprintId` pertence ao mesmo projeto. |
| ChecklistItem | Texto 1–200. |
| Comment | Corpo 1–5000. |
| Tag | Nome 1–50, único por dono (case-insensitive). Cor no formato `#RRGGBB`. |
| Attachment | Tamanho 1 byte a 10 MB. Nome de arquivo sem diretório. |
| Sprint | `EndDate ≥ StartDate`. Transições só `Planned→Active→Closed`. Uma ativa por projeto. Encerrar devolve não concluídas ao backlog. |
| TimeEntry | `EndedAt > StartedAt` quando encerrada. Um cronômetro rodando por dono; iniciar outro encerra o anterior. |
| UserPreferences | `DigestHour` 0–23. Resumo no máximo uma vez por data local. |
