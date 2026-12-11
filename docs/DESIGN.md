# DESIGN — Ordo

> Versão 1.0 · 2026-12-11 · Deriva de [SPEC.md](SPEC.md) e [CONSTITUTION.md](CONSTITUTION.md)
> Parte A: arquitetura técnica. Parte B: design visual e experiência. Modelo de dados em [DATA-MODEL.md](DATA-MODEL.md).

---

# Parte A — Arquitetura

## A1. Visão geral

```mermaid
flowchart LR
    Browser["Navegador<br/>(localhost)"] -- SignalR --> Web
    subgraph Solução Ordo
        Web["Ordo.Web<br/>Blazor Interactive Server<br/>MudBlazor · Identity"]
        App["Ordo.Application<br/>serviços de caso de uso<br/>DTOs · interfaces"]
        Dom["Ordo.Domain<br/>agregados · regras<br/>interfaces de repositório"]
        Inf["Ordo.Infrastructure<br/>EF Core · repositórios<br/>MailKit · BackgroundService"]
    end
    Web --> App --> Dom
    Inf --> App
    Inf --> Dom
    Web -. composition root .-> Inf
    Inf --> PG[("PostgreSQL 17<br/>Docker / WSL")]
    Inf --> SMTP["Gmail SMTP"]
```

## A2. Estrutura da solução

```
Ordo.slnx
├─ docker-compose.yml
├─ Directory.Build.props          # Nullable, TreatWarningsAsErrors, LangVersion
├─ src/
│  ├─ Ordo.Domain/
│  │  ├─ Common/                  # Entity base, DomainException
│  │  ├─ Projects/                # Project, IProjectRepository
│  │  ├─ Tasks/                   # TaskItem, ChecklistItem, Comment, enums, ITaskItemRepository
│  │  ├─ Tags/
│  │  ├─ Attachments/
│  │  ├─ Sprints/
│  │  ├─ TimeTracking/
│  │  └─ Preferences/
│  ├─ Ordo.Application/
│  │  ├─ Abstractions/            # IUnitOfWork, IUnitOfWorkFactory, ICurrentUser, IEmailSender
│  │  ├─ Projects/                # ProjectService + DTOs (records)
│  │  ├─ Tasks/
│  │  ├─ Search/
│  │  ├─ Sprints/
│  │  ├─ TimeTracking/
│  │  ├─ Dashboard/
│  │  └─ Notifications/           # DigestService (monta e envia o resumo)
│  ├─ Ordo.Infrastructure/
│  │  ├─ Persistence/             # OrdoDbContext, Configurations/, Migrations/, Repositories/, UnitOfWork
│  │  ├─ Email/                   # MailKitEmailSender, SmtpOptions
│  │  ├─ BackgroundJobs/          # DigestBackgroundService
│  │  └─ DependencyInjection.cs   # AddInfrastructure(...)
│  └─ Ordo.Web/
│     ├─ Components/Layout/       # MainLayout, NavMenu
│     ├─ Components/Pages/        # Dashboard, Kanban, List, Calendar, Sprints, Settings
│     ├─ Components/Shared/       # TaskCard, TaskDrawer, ConfirmDialog...
│     ├─ Components/Account/      # páginas Identity (pt-BR)
│     ├─ Services/CurrentUser.cs  # implementa ICurrentUser
│     └─ Program.cs
└─ tests/
   ├─ Ordo.Domain.Tests/
   ├─ Ordo.Application.Tests/     # fakes em memória
   ├─ Ordo.Infrastructure.Tests/  # PostgreSQL do Docker Compose (D-033)
   ├─ Ordo.Web.Tests/             # /health e controle de acesso
   └─ Ordo.Architecture.Tests/    # regra de dependências entre camadas
```

## A3. Responsabilidade das camadas

| Camada | Contém | Não contém |
|---|---|---|
| Domain | Entidades, value objects, enums, invariantes, `DomainException`, interfaces de repositório | EF Core, ASP.NET, I/O, `DateTime.Now` (recebe a hora como parâmetro) |
| Application | Um serviço por módulo; cada método público = um caso de uso. DTOs como `record`. Validação de entrada. Verificação de dono e de projeto arquivado | Acesso direto ao `DbContext`, código de UI |
| Infrastructure | `OrdoDbContext`, configurações Fluent API, repositórios, Unit of Work, migrações, MailKit, `BackgroundService` | Regras de negócio |
| Web | Componentes Blazor, layout, páginas Identity, `ICurrentUser`, `Program.cs` | Regras de negócio, `DbContext` |

## A4. Padrões

**Agregados** — construtor/fábrica valida invariantes; estado muda por métodos (`Rename`, `Archive`, `MoveTo`, `Reorder`, `AddChecklistItem`...). Violação lança `DomainException` com código e mensagem em inglês; a Web traduz o código para pt-BR.

**Repository + Unit of Work** — interfaces de repositório no Domain (uma por raiz). `IUnitOfWork` expõe os repositórios e `SaveChangesAsync`. Para evitar o `DbContext` de vida longa do Blazor Server, a Application recebe `IUnitOfWorkFactory`; cada caso de uso faz:

```csharp
await using var uow = _uowFactory.Create();      // novo DbContext via IDbContextFactory
var project = await uow.Projects.GetAsync(id, _currentUser.Id, ct);
project.Rename(name);
await uow.SaveChangesAsync(ct);
```

(D-026). Nos testes da Application, `IUnitOfWorkFactory` é substituída por fakes em memória.

**Sem MediatR/AutoMapper** (D-025) — serviços simples e mapeamento manual em `record`s.

**Tempo** — `TimeProvider` (nativo do .NET) injetado na Application; o Domain recebe instantes como parâmetro. Testes usam `FakeTimeProvider`.

**Usuário atual** — `ICurrentUser { Task<string> GetIdAsync() }` definido na Application, implementado na Web a partir do `AuthenticationStateProvider`. Todo repositório recebe `ownerId` e filtra por ele.

**Leituras** — consultas de tela (lista, busca, dashboard, calendário) podem usar métodos de consulta dedicados no repositório que retornam DTOs com `AsNoTracking`, sem carregar o agregado inteiro.

**TDD** — a construção segue Red → Green → Refactor (CONSTITUTION III.6), de dentro para fora:

| Passo | Camada | Teste escrito antes | Projeto de teste |
|---|---|---|---|
| 1 | Domain | Invariantes do agregado, sem mocks | `Ordo.Domain.Tests` |
| 2 | Application | Caso de uso com fakes em memória | `Ordo.Application.Tests` |
| 3 | Infrastructure | Integração com PostgreSQL (consultas, índices) | `Ordo.Infrastructure.Tests` |
| 4 | Web | Sem TDD; critérios AC-* conferidos na tela | — |

As interfaces (repositórios, `IUnitOfWorkFactory`, `ICurrentUser`, `TimeProvider`) são os pontos de substituição que permitem testar cada camada isolada.

## A5. Blazor

- Blazor Web App com render mode **Interactive Server** global (D-004). Uso local, latência irrelevante.
- Kanban com `MudDropContainer` / `MudDropZone` do MudBlazor.
- Upload: `InputFile` / `MudFileUpload` com `OpenReadStream(maxAllowedSize: 10 MB)`; o limite é validado também no Domain.
- Download de anexo: endpoint mínimo `GET /attachments/{id}` (autenticado, filtrado por dono) que devolve o arquivo.

## A6. Autenticação

- ASP.NET Core Identity com `OrdoDbContext : IdentityDbContext<IdentityUser>`, cookie de autenticação.
- Política de fallback `RequireAuthenticatedUser` — toda página exige login.
- Registro habilitado somente quando `AspNetUsers` está vazia (D-024). Sem confirmação de e-mail.
- Páginas de conta geradas pelo template, traduzidas para pt-BR.

## A7. Notificações

- `DigestBackgroundService` usa `PeriodicTimer` a cada 5 minutos e chama `DigestService.RunAsync()` em um escopo novo.
- `DigestService`: para cada `UserPreferences` com `DigestEnabled`, converte a hora atual para `TimeZoneId`; se `hora local ≥ DigestHour` e `LastDigestSentOn < hoje local`, monta a lista (atrasadas, hoje, amanhã, status ≠ Feito, projetos ativos). Lista vazia → só marca o dia. Senão envia via `IEmailSender` e grava `LastDigestSentOn` **após** o envio bem-sucedido.
- Falha SMTP: log de erro, não grava a data, tenta no próximo ciclo (AC-NOT-03).
- `MailKitEmailSender`: `smtp.gmail.com:587` com STARTTLS; usuário e senha de app via user-secrets.

## A8. Configuração e segredos

| Chave | Onde |
|---|---|
| `ConnectionStrings:Ordo` | user-secrets (dev) |
| `Smtp:Host`, `Smtp:Port`, `Smtp:User`, `Smtp:Password`, `Smtp:From` | user-secrets |
| `Kestrel` / `launchSettings` | `http://localhost:5080` |

## A9. Erros e logs

- `DomainException` e erros de validação → `MudSnackbar` com mensagem em pt-BR.
- Exceções inesperadas → página de erro padrão + log.
- Logs via `ILogger` no console (sem serviço externo).

---

# Parte B — Design visual e experiência

## B1. Princípios

1. **Clean**: muito espaço em branco, pouca borda, nenhum enfeite.
2. **Uma cor de destaque** — o azul indica ação e seleção; o resto é neutro.
3. **Cor com significado**: só prioridade, atraso e etiquetas usam cor além do destaque.
4. **Tudo a no máximo dois cliques** da barra lateral.
5. **Desktop primeiro**, responsivo para o celular.

## B2. Tokens (tema MudBlazor)

| Token | Valor | Uso |
|---|---|---|
| `primary` | `#2563EB` | botões principais, links, item selecionado |
| `background` | `#FFFFFF` | fundo das páginas |
| `surface-muted` | `#F8FAFC` | colunas do Kanban, barra lateral |
| `border` | `#E2E8F0` | divisórias e cartões |
| `text-primary` | `#0F172A` | texto |
| `text-secondary` | `#64748B` | metadados (datas, contadores) |
| `danger` | `#DC2626` | atrasada, exclusão, prioridade Urgente |
| `warning` | `#D97706` | prioridade Alta, vence hoje |
| `success` | `#16A34A` | Feito, checklist completo |
| Prioridade Baixa / Média | `#94A3B8` / `#2563EB` | indicador no cartão |
| Fonte | `"Segoe UI", system-ui, sans-serif` | fonte do sistema, sem download externo |
| Tamanhos | 12 / 14 (base) / 16 / 20 / 24 px | |
| Espaçamento | múltiplos de 4 px | |
| Raio de borda | 6 px | |
| Sombra | apenas no cartão em arraste e em diálogos | |

Contraste mínimo WCAG AA (4,5:1) para texto.

## B3. Layout

```
┌───────────────────────────────────────────────────────────────────┐
│ Ordo          [ 🔍 Buscar tarefas…              ]   ⏱ 00:42  [JD] │  ← barra superior
├──────────────┬────────────────────────────────────────────────────┤
│ Dashboard    │  Projeto X  ·  [Kanban] [Lista] [Calendário] [Sprints]│
│ Calendário   │  Filtros: status ▾ prioridade ▾ etiqueta ▾ prazo ▾   │
│              │ ┌─A fazer (4)─┐ ┌─Fazendo (2)─┐ ┌─Feito (7)───┐    │
│ PROJETOS     │ │ ▌Título     │ │ ▌Título     │ │ ▌Título     │    │
│ ● Projeto X  │ │  📅 12/12 ⚑ │ │  ☑ 2/5      │ │             │    │
│ ● Projeto Y  │ │ + Nova      │ │             │ │             │    │
│ + Novo       │ └─────────────┘ └─────────────┘ └─────────────┘    │
│              │                                                    │
│ Arquivados   │                     [painel lateral da tarefa →]   │
│ Configurações│                                                    │
└──────────────┴────────────────────────────────────────────────────┘
```

- **Barra lateral** fixa no desktop; vira menu (hambúrguer) abaixo de 960 px.
- **Cronômetro ativo** sempre visível na barra superior (Fase 3).
- **Detalhe da tarefa** abre em painel lateral (`MudDrawer` à direita), sem sair do Kanban.

## B4. Telas

| Tela | Conteúdo | Fase |
|---|---|---|
| Login / Registro inicial | Formulário centralizado, só e-mail e senha | 1 |
| Dashboard (inicial) | Fase 1: listas "Atrasadas" e "Hoje" + atalho para o último Kanban. Fase 3: cartões de números (por status, atrasadas, hoje, horas da semana) e progresso das sprints ativas | 1 / 3 |
| Kanban do projeto | Três colunas; cartão com faixa de prioridade, título, prazo, progresso do checklist, etiquetas, contagem de anexos/comentários; menu "Mover para…" | 1 |
| Lista do projeto | `MudTable` com título, status, prioridade, prazo, etiquetas; ordenação; atrasadas em vermelho | 1 |
| Painel da tarefa | Título editável inline, descrição, status, prioridade, prazo, etiquetas, checklist, anexos, comentários, horas | 1 → 3 |
| Busca | Resultado na própria lista com filtros combináveis, todos os projetos ativos | 2 |
| Calendário | Grade mensal própria (MudBlazor não tem calendário — D-028); tarefa como chip colorido pela prioridade | 2 |
| Sprints | Lista de sprints; planejamento (backlog ↔ sprint); iniciar/encerrar; concluídas/total | 3 |
| Arquivados | Projetos arquivados, somente leitura, botão desarquivar | 1 |
| Configurações | E-mail de notificação, ativar resumo, horário | 3 |

## B5. Estados e feedback

- **Vazio**: frase curta + ação principal ("Nenhuma tarefa ainda. + Nova tarefa").
- **Carregando**: `MudProgressLinear` fino no topo; sem spinners de tela cheia.
- **Sucesso**: snackbar discreto, 3 s.
- **Erro**: snackbar vermelho com a mensagem em pt-BR, permanece até fechar.
- **Destrutivo**: diálogo de confirmação com o nome do item e botão vermelho "Excluir".

## B6. Acessibilidade

- Todas as ações do Kanban também por teclado (menu "Mover para…" e atalhos de ordem).
- Foco visível em todos os elementos interativos.
- Cor nunca é o único indicador: prioridade tem ícone/texto, atraso tem texto "Atrasada".
- Rótulos (`aria-label`) em botões só com ícone.

## B7. Responsivo

| Largura | Comportamento |
|---|---|
| ≥ 1280 px | Barra lateral + Kanban com colunas lado a lado + painel da tarefa sobreposto |
| 960–1279 px | Barra lateral recolhível |
| < 960 px | Menu hambúrguer; Kanban com rolagem horizontal; painel da tarefa em tela cheia |
