# PLAN — Ordo

> Versão 1.0 · 2026-12-11 · Deriva de [SPEC.md](SPEC.md), [DESIGN.md](DESIGN.md) e [DATA-MODEL.md](DATA-MODEL.md)
> Tarefas detalhadas em [TASKS.md](TASKS.md). Como executar em [IMPLEMENT.md](IMPLEMENT.md).

---

## 1. Resumo

Construir o Ordo — gestor de projetos pessoal em .NET 10 + Blazor + PostgreSQL — em quatro fases. A **Fase 1 entrega hoje** um núcleo usável (login, projetos, tarefas, Kanban, lista). As Fases 2 e 3 completam os 17 essenciais; ao fim da Fase 3 é possível cancelar Jira/ClickUp/Bitrix. A Fase 4 traz os nice-to-have, cada um com mini-spec própria.

## 2. Contexto técnico

| Item | Valor |
|---|---|
| Linguagem / runtime | C# / .NET 10 LTS |
| UI | Blazor Web App (Interactive Server) + MudBlazor |
| Persistência | EF Core + Npgsql, PostgreSQL 17 (Docker Compose em WSL) |
| Auth | ASP.NET Core Identity |
| E-mail | MailKit + Gmail SMTP |
| Testes | xUnit, PostgreSQL do Docker Compose |
| Plataforma | Windows + WSL, somente `localhost` |
| Volume | ~50 projetos, ~10 mil tarefas |
| Restrição principal | Fase 1 pronta hoje (2026-12-11) |

## 3. Verificação da Constitution (gate)

Antes de cada fase, confirmar:

- [ ] Camadas e direção de dependência respeitadas (teste de arquitetura verde) — Art. II
- [ ] Toda regra nova tem teste, escrito antes do código (TDD) — Art. III
- [ ] Código em inglês, UI em pt-BR — Art. IV
- [ ] Nenhum segredo commitado — Art. IV.5
- [ ] `OwnerId` em toda raiz nova e filtro em toda consulta — Art. VI.1
- [ ] Ações destrutivas com confirmação — Art. VI.5
- [ ] Nada fora do escopo do SPEC — Art. VII

## 4. Fases

### Fase 0 — Fundação (hoje)

**Objetivo**: solução compilando, banco no ar, layout vazio com tema, testes rodando.
**Entregas**: solução com 4 projetos + 5 de teste, `docker-compose.yml`, `Directory.Build.props`, tema MudBlazor e `MainLayout`, teste de arquitetura.
**Saída**: `dotnet build` e `dotnet test` verdes; página abre em `http://localhost:5080`.
**Tarefas**: T001–T006.

### Fase 1 — Núcleo usável (hoje)

**Objetivo**: substituir o uso diário básico: organizar tarefas de projetos em Kanban.
**Funcionalidades**: E0, E1, E2, E3, E4, E5, E6, E7 + tela inicial simples.
**Saída**: todos os critérios **Fase 1** e **Globais** do SPEC.
**Tarefas**: T010–T024.

### Fase 2 — Detalhamento de tarefas

**Objetivo**: tarefa completa e capacidade de encontrar qualquer coisa.
**Funcionalidades**: E8 checklist, E9 comentários, E10 anexos, E11 etiquetas, E12 busca/filtros, E13 calendário.
**Saída**: critérios **Fase 2**.
**Tarefas**: T030–T037.

### Fase 3 — Gestão e acompanhamento

**Objetivo**: planejar, medir e ser lembrado.
**Funcionalidades**: E14 sprints, E15 horas, E16 dashboard, E17 e-mail.
**Saída**: critérios **Fase 3** → pode cancelar as ferramentas pagas.
**Tarefas**: T040–T048.

### Fase 4 — Nice-to-have

Ordem sugerida (do maior ganho/menor esforço para o maior esforço), sujeita a revisão:

1. N9 Modo escuro — tema MudBlazor já suporta
2. N7 Exportar CSV/JSON
3. N3 Tarefas recorrentes
4. N4 Templates
5. N2 Dependências entre tarefas
6. N5 Automações
7. N8 PWA
8. N1 Gantt / linha do tempo
9. N6 Importar Jira/ClickUp/Bitrix
10. N10 Integrações (e-mail, GitHub, Google Calendar)
11. N11 IA

Cada item: mini-spec no SPEC → tarefas em TASKS → implementação.
**Tarefas**: T050–T060 (placeholders).

## 5. Sequência e dependências

```mermaid
flowchart LR
    F0[Fase 0<br/>Fundação] --> AUTH[Auth T010-T012]
    AUTH --> PRJ[Projetos T013-T016]
    PRJ --> TSK[Tarefas T017-T020]
    TSK --> KAN[Kanban T021]
    TSK --> LST[Lista T022]
    TSK --> HOME[Início T023]
    KAN & LST & HOME --> F1{Aceite Fase 1<br/>T024}
    F1 --> F2[Fase 2]
    F2 --> F3[Fase 3]
    F3 --> F4[Fase 4]
```

Dentro das Fases 2 e 3 os módulos são em boa parte independentes (marcados `[P]` em TASKS.md).

## 6. Estratégia de testes

**TDD** em Domain e Application: o teste falha antes de o código existir (CONSTITUTION III.6).

| Camada | Tipo | Ferramenta | Cobertura exigida |
|---|---|---|---|
| Domain | Unitário | xUnit | Toda invariante do DATA-MODEL §5 |
| Application | Unitário com fakes | xUnit + fakes em memória + `FakeTimeProvider` | Todo caso de uso: caminho feliz + regras (dono, arquivado, validação) |
| Infrastructure | Integração | xUnit + PostgreSQL do Compose | Índices únicos, filtros de busca, consulta do resumo diário, migrações aplicam do zero |
| Arquitetura | Estrutural | xUnit + reflexão sobre referências de assembly | Regra de dependências |
| UI | Manual | Checklist de critérios de aceitação | Critérios AC-* da fase |

## 7. Riscos

| Risco | Impacto | Mitigação |
|---|---|---|
| Escopo da Fase 1 não caber em um dia | Versão de hoje incompleta | Ordem fixa: auth → projetos → tarefas → Kanban → lista → início. O que não couber passa para amanhã sem cortar testes. |
| Sem backup (D-007) | Perda total de dados | Risco aceito. Volume Docker nomeado (sobrevive a `docker compose down`). Confirmação em toda ação destrutiva. |
| Anexos no banco aumentam o volume | Banco lento/grande | Limite de 10 MB, tabela separada para bytes. Revisar se o banco passar de ~5 GB. |
| Gmail exige 2FA para senha de app | Resumo não envia | Pré-requisito documentado no IMPLEMENT. |
| `DbContext` de vida longa no Blazor Server | Dados desatualizados/concorrência | `IUnitOfWorkFactory` com `IDbContextFactory` (D-026). |
| Docker no WSL e porta no Windows | App não conecta ao banco | WSL2 encaminha `localhost`; passo de diagnóstico no IMPLEMENT. |
| Busca com `ILIKE` fica lenta com volume maior | Busca lenta | Suficiente para 10 mil tarefas (D-029). Migrar para full-text se passar de ~100 mil. |
