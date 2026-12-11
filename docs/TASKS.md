# TASKS — Ordo

> Versão 1.0 · 2026-12-11 · Deriva de [PLAN.md](PLAN.md)
> Legenda: `[ ]` pendente · `[x]` concluída · **[P]** pode rodar em paralelo com as outras [P] do mesmo bloco · **Dep** = depende de.
> Cada tarefa só é concluída quando cumpre a Definição de Pronto do [IMPLEMENT.md](IMPLEMENT.md).
> **TDD**: onde a tarefa diz "+ testes", os testes são escritos **antes** do código (CONSTITUTION III.6).

---

## Fase 0 — Fundação

- [x] **T001** Criar solução `Ordo.slnx` com `src/Ordo.Domain`, `src/Ordo.Application`, `src/Ordo.Infrastructure` (classlib) e `src/Ordo.Web` (Blazor Web App, Interactive Server global, auth Individual); projetos de teste `tests/Ordo.{Domain,Application,Infrastructure,Architecture}.Tests` (xUnit). Configurar referências conforme CONSTITUTION II.2.
  - Pronto: `dotnet build` verde.
- [x] **T002** [P] `Directory.Build.props` na raiz: `Nullable=enable`, `TreatWarningsAsErrors=true`, `ImplicitUsings=enable`. Dep: T001.
- [x] **T003** [P] `docker-compose.yml` com `postgres:17`, volume nomeado `ordo-data`, porta `127.0.0.1:5433:5432`. Dep: —.
  - Pronto: `docker compose up -d` e `pg_isready` OK.
- [x] **T004** Trocar o provedor do template (SQLite) por Npgsql; mover o `DbContext` para `Ordo.Infrastructure/Persistence/OrdoDbContext : IdentityDbContext<IdentityUser>`; usar `AddDbContextFactory`; connection string via user-secrets; Kestrel em `http://localhost:5080`. Dep: T001, T003.
  - Pronto: migração inicial do Identity aplicada no PostgreSQL.
- [x] **T005** [P] Instalar MudBlazor; tema com os tokens do DESIGN B2; `MainLayout` com barra superior e barra lateral (B3) vazias; textos em pt-BR. Dep: T001.
- [x] **T006** [P] Teste de arquitetura: Domain não referencia Application/Infrastructure/Web nem EF Core/ASP.NET; Application referencia só Domain. Dep: T001.
- [x] **T007** Rota `/health` anônima (200) e teste de smoke em `tests/Ordo.Web.Tests`. Dep: T004.

## Fase 1 — Núcleo usável (hoje)

### Autenticação
- [x] **T010** Configurar Identity com cookie e política de fallback `RequireAuthenticatedUser`; login/logout funcionando. Dep: T004.
- [x] **T011** Regra "registro só se não existe usuário" (D-024): bloquear página e endpoint de registro quando `AspNetUsers` não estiver vazia; redirecionar `/` para registro quando estiver vazia. Teste de integração. Dep: T010. → AC-AUTH-01, 02, 03
- [x] **T012** [P] Traduzir para pt-BR as páginas de conta usadas (login, registro, logout); remover páginas não usadas do template (2FA, e-mail externo etc.). Dep: T010.

### Projetos
- [x] **T013** Domain: `Project` (Create, Rename, ChangeDescription, Archive, Unarchive) + `IProjectRepository` + testes das invariantes (DATA-MODEL §5). Dep: T001.
- [x] **T014** Infrastructure: configuração EF, `ProjectRepository`, `UnitOfWork`/`UnitOfWorkFactory`, migração `AddProjects`. Teste de integração do filtro por dono. Dep: T004, T013.
- [x] **T015** Application: `ICurrentUser`, `ProjectService` (Create, Update, Archive, Unarchive, ListActive, ListArchived) + DTOs + testes com fakes. Dep: T013.
- [x] **T016** Web: projetos na barra lateral, diálogo criar/editar, arquivar com confirmação, página "Arquivados" com desarquivar. Implementar `CurrentUser`. Dep: T014, T015, T005. → AC-PRJ-01, 02, 03

### Tarefas
- [x] **T017** Domain: `TaskItem` com `TaskStatus`, `TaskPriority`, `DueDate`, `Position`; métodos Create, Rename, ChangeDescription, SetDueDate, SetPriority, MoveTo(status, position, now); regra `CompletedAt` + testes. Dep: T013.
- [x] **T018** Infrastructure: configuração EF, `TaskItemRepository` (inclui reordenação da coluna), migração `AddTasks`, índices. Dep: T014, T017.
- [x] **T019** Application: `TaskService` (Create, Update, Move, Delete, ListByProject, ListDueTodayAndOverdue) com bloqueio em projeto arquivado + testes. Dep: T015, T017.
- [x] **T020** Web: painel lateral da tarefa (criar/editar título, descrição, status, prioridade, prazo) e exclusão com confirmação. Dep: T018, T019, T016. → AC-TSK-01, 02, 03, 04

### Visualizações
- [x] **T021** [P] Web: Kanban com `MudDropContainer` (3 colunas), arrastar entre colunas e reordenar, persistência; menu "Mover para…" no cartão; guardar `LastOpenedProjectId`. Dep: T020. → AC-VIEW-01, 02, 03
- [x] **T022** [P] Web: visualização em lista (`MudTable`) com ordenação por prazo e prioridade e destaque de atrasadas; alternância Kanban/Lista. Dep: T020. → AC-VIEW-04
- [x] **T023** [P] Web: tela inicial com "Atrasadas" e "Hoje" (projetos ativos) + atalho para o último Kanban. Dep: T020. → AC-HOME-01

### Aceite
- [x] **T024** Executar todos os critérios Fase 1 + Globais do SPEC; `dotnet test` verde; reiniciar app e container e conferir persistência. Registrar resultado no fim deste arquivo. Dep: T021, T022, T023. → AC-GLB-01..04

## Fase 2 — Detalhamento de tarefas

Cada tarefa é uma fatia vertical: Domain + testes → Infrastructure + migração → Application + testes → Web.

- [ ] **T030** [P] Checklist (E8): `ChecklistItem` em `TaskItem` (Add, Toggle, Rename, Remove, Reorder); progresso no cartão. → AC-CHK-01
- [ ] **T031** [P] Comentários (E9): `Comment` em `TaskItem` (Add, Edit, Delete com confirmação). → AC-COM-01
- [ ] **T032** [P] Etiquetas (E11): agregado `Tag` (nome único case-insensitive, cor hex), `TaskItemTag`, aplicar/remover na tarefa, chips no cartão, gestão de etiquetas. Teste de integração do índice único. → AC-TAG-01
- [ ] **T033** [P] Anexos (E10): `Attachment` + `AttachmentContent`, limite 10 MB no Domain e no upload, endpoint autenticado de download filtrado por dono, exclusão com confirmação. Teste de integração do download byte a byte. → AC-ATT-01, 02, 03
- [ ] **T034** Busca e filtros (E12): consulta na Application/Infrastructure (`ILIKE` em título e descrição + filtros combináveis), campo de busca na barra superior, filtros no Kanban e na lista. Testes de integração das combinações. Dep: T032. → AC-SRC-01, 02
- [ ] **T035** [P] Calendário (E13): grade mensal própria (D-028), tarefas por `DueDate`, navegação entre meses, clique abre painel. → AC-CAL-01
- [ ] **T036** Contagens no cartão (anexos, comentários) e painel da tarefa com todas as seções. Dep: T030–T033.
- [ ] **T037** Aceite Fase 2: critérios Fase 2 + Globais. Dep: T030–T036.

## Fase 3 — Gestão e acompanhamento

- [ ] **T040** Domain Sprints (E14): `Sprint` (Create, Start, Close, datas), regra uma ativa por projeto, ao encerrar devolver não concluídas ao backlog (serviço) + testes.
- [ ] **T041** Sprints infra + app + web: índice único parcial, tela de sprints, planejamento backlog ↔ sprint, iniciar/encerrar, filtro "sprint ativa" no Kanban. Dep: T040. → AC-SPR-01..04
- [ ] **T042** [P] Domain Horas (E15): `TimeEntry` (Start, Stop, manual), regra um cronômetro por dono com parada automática do anterior + testes.
- [ ] **T043** Horas infra + app + web: índice único parcial, cronômetro na barra superior e no painel, lançamento manual, totais por tarefa e projeto. Dep: T042. → AC-TIME-01, 02
- [ ] **T044** Dashboard (E16): consultas agregadas (por status, atrasadas, hoje, horas da semana, progresso de sprints ativas) e cartões na tela inicial. Dep: T041, T043. → AC-DASH-01
- [ ] **T045** [P] Preferências: agregado `UserPreferences`, tela Configurações (e-mail, ativar resumo, horário) + testes.
- [ ] **T046** [P] E-mail: `IEmailSender` (Application), `MailKitEmailSender` + `SmtpOptions` (Infrastructure), segredos via user-secrets.
- [ ] **T047** Resumo diário (E17): `DigestService` (regras D-023, idempotência por `LastDigestSentOn`, falha não grava data) com testes usando `FakeTimeProvider` e sender falso; `DigestBackgroundService` com `PeriodicTimer`. Dep: T045, T046. → AC-NOT-01, 02, 03
- [ ] **T048** Aceite Fase 3: critérios Fase 3 + Globais → liberar cancelamento das ferramentas pagas. Dep: T041–T047.

## Fase 4 — Nice-to-have (placeholders)

Antes de cada tarefa: escrever a mini-spec no SPEC e quebrar em subtarefas aqui.

- [ ] **T050** N9 Modo escuro
- [ ] **T051** N7 Exportar CSV/JSON
- [ ] **T052** N3 Tarefas recorrentes
- [ ] **T053** N4 Templates de projeto/tarefa
- [ ] **T054** N2 Dependências entre tarefas
- [ ] **T055** N5 Automações
- [ ] **T056** N8 PWA
- [ ] **T057** N1 Gantt / linha do tempo
- [ ] **T058** N6 Importar Jira/ClickUp/Bitrix
- [ ] **T059** N10 Integrações (e-mail, GitHub, Google Calendar)
- [ ] **T060** N11 Recursos de IA

---

## Registro de aceite

| Fase | Data | Resultado | Observações |
|---|---|---|---|
| 1 | 2026-12-11 | Aprovada | `dotnet test`: 40 testes. Critérios conferidos no Edge com banco descartável; dados persistem após reiniciar o container. AC-TSK-03 conferido só por teste automatizado |
| 2 | | | |
| 3 | | | |
