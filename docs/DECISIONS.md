# DECISIONS — Ordo

> Registro de decisões (CONSTITUTION VII.5). Iniciado em 2026-12-11 a partir da entrevista de requisitos.
> **Status**: `Decidida` (resposta direta do autor) · `Aceita` (sugerida pelo Claude e aceita pelo autor) · `Proposta` (tomada durante a escrita dos documentos — **revisar**) · `Em aberto`.

---

## Decisões da entrevista

| ID | Tema | Decisão | Status |
|---|---|---|---|
| D-001 | Nome do projeto | **Ordo** (latim para "ordem"; curto, funciona em namespaces `Ordo.*`) | Aceita |
| D-002 | Dores além do custo | Apenas o custo, por enquanto | Decidida |
| D-003 | Multiusuário | Previsto para o futuro. V1 tem um único usuário; `OwnerId` em toda raiz de agregado para não bloquear a evolução. Times e permissões continuam fora do escopo | Decidida |
| D-004 | Frontend | Blazor Web App (Interactive Server) + MudBlazor | Decidida |
| D-005 | Anexos | Guardados no PostgreSQL (`bytea`), em tabela separada dos metadados; máximo de 10 MB por arquivo | Decidida (local) / Aceita (limite) |
| D-006 | Provedor de e-mail | Gmail SMTP com senha de app, via MailKit | Aceita |
| D-007 | Backup | Não haverá backup automático. Risco de perda total aceito | Decidida |
| D-008 | Orçamento | Zero — apenas ferramentas gratuitas | Aceita |
| D-009 | Volume esperado | ~50 projetos e ~10 mil tarefas | Aceita |
| D-010 | Visual e tela inicial | Clean; neutros + azul `#2563EB`; fonte do sistema; dashboard como tela inicial; desktop primeiro e responsivo | Decidida (clean) / Aceita (detalhes) |
| D-011 | Git | Conventional Commits; trunk-based direto na `main` | Decidida (commits) / Aceita (branches) |
| D-012 | Critérios de aceitação | Conforme SPEC; versão de hoje = Fase 1 | Aceita |
| D-013 | Arquitetura | DDD em camadas (Domain / Application / Infrastructure / Web) com padrão Repository | Decidida |
| D-014 | Idioma | Código 100% em inglês; interface 100% em pt-BR | Decidida |
| D-015 | Stack restante | .NET 10 LTS, ASP.NET Core, EF Core + Npgsql, Identity, xUnit, PostgreSQL 17 em Docker Compose (WSL), execução local | Decidida (.NET, PostgreSQL, local) / Aceita (resto) |
| D-031 | TDD | Obrigatório (Red → Green → Refactor) em Domain e Application; Infrastructure testa antes quando houver comportamento; UI sem TDD | Decidida (usar TDD) / Proposta (alcance por camada) |

## Decisões propostas durante a escrita — revisar

Surgiram ao detalhar os documentos e não foram discutidas na entrevista. Valem até serem revistas.

| ID | Tema | Proposta | Motivo |
|---|---|---|---|
| D-016 | Status das tarefas | Três status fixos: A fazer / Fazendo / Feito. Sem colunas personalizáveis | Foi o exemplo aceito na entrevista; colunas personalizadas não foram pedidas |
| D-017 | Níveis de prioridade | Baixa / Média / Alta / Urgente; padrão Média | Prioridade foi pedida sem definir níveis |
| D-018 | Subtarefas | Implementadas como checklist dentro da tarefa (não tarefas filhas completas) | A opção da entrevista era "subtarefas ou checklist"; checklist é o mais simples que cobre o uso |
| D-019 | Nome da entidade | `TaskItem` em vez de `Task` | Evita conflito com `System.Threading.Tasks.Task` em C# |
| D-020 | Arquivar e excluir projetos | Projeto arquivado é somente leitura; projetos não são excluídos | A entrevista pediu criar, editar e arquivar — não excluir. Sem backup, não excluir é mais seguro |
| D-021 | Encerrar sprint | Tarefas não concluídas voltam ao backlog | Comportamento não definido na entrevista |
| D-022 | Cronômetro | Um rodando por vez; iniciar outro encerra o anterior | Comportamento não definido na entrevista |
| D-023 | Resumo diário | Um e-mail por dia às 08:00 (`America/Sao_Paulo`), com atrasadas, hoje e amanhã; nada se vazio; horário configurável | Forma de "notificação por e-mail" não detalhada; fuso presumido |
| D-024 | Registro de conta | Registro aberto só enquanto não existe nenhum usuário | Uso individual com login |
| D-025 | Bibliotecas de apoio | Sem MediatR e sem AutoMapper; serviços de aplicação simples + `record`s | Simplicidade (CONSTITUTION IV.4) |
| D-026 | Ciclo de vida do `DbContext` | `IUnitOfWorkFactory` sobre `IDbContextFactory`, um contexto por caso de uso | Recomendação para Blazor Server (circuito de vida longa) |
| D-027 | Escopo de hoje | Fase 1 = login, projetos, tarefas (status, prazo, prioridade), Kanban, lista, início simples | Os 17 essenciais não cabem em um dia |
| D-028 | Calendário | Grade mensal própria, sem pacote extra | MudBlazor não tem componente de calendário |
| D-029 | Busca | `ILIKE` em título e descrição, sem full-text | Suficiente para ~10 mil tarefas; revisar acima de ~100 mil |
| D-030 | Testes de integração | Testcontainers com PostgreSQL real | Índices parciais e `ILIKE` são específicos do PostgreSQL |
| D-032 | Porta do banco | PostgreSQL do Compose publicado em `127.0.0.1:5433`, porque a máquina já tem um PostgreSQL do Windows na 5432 | Proposta |
| D-033 | Testes de integração (substitui D-030) | Banco temporário no PostgreSQL do Compose, sem Testcontainers: o Docker só existe dentro do WSL e os testes rodam no Windows | Proposta |

## Em aberto

| ID | Tema | Observação |
|---|---|---|
| — | Nenhum no momento | Novas dúvidas entram aqui antes de virar código |

## Histórico de emendas da Constitution

| Versão | Data | Mudança |
|---|---|---|
| 1.0.0 | 2026-12-11 | Versão inicial |
| 1.1.0 | 2026-12-11 | Artigo III.6: TDD obrigatório em Domain e Application (D-031) |
| 1.1.1 | 2026-12-11 | Artigo III.2: integração usa o PostgreSQL do Compose em vez de Testcontainers (D-033) |
