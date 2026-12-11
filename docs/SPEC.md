# SPEC.md

> Projeto: **Ordo** (nome sugerido — D-001) · Versão 1.0 · 2026-12-11
> Princípios: [CONSTITUTION.md](CONSTITUTION.md) · Decisões e itens em aberto: [DECISIONS.md](DECISIONS.md)

---

## Problema

O autor gerencia os projetos da empresa com Jira, ClickUp e Bitrix e considera essas ferramentas **caras**. A dor declarada é apenas o custo (D-002).

O Ordo é um sistema próprio de gestão de projetos, sem custo de licença, que cobre as funções que o autor usava nessas ferramentas para poder cancelá-las.

## Usuários

| Perfil | Descrição |
|---|---|
| Autor (único usuário) | Uso interno e individual. Cria e gerencia todos os projetos, tarefas, sprints e horas. |

- Não é SaaS e não será vendido.
- **Multiusuário está previsto para o futuro** (D-003), mas fora desta versão. O modelo de dados já registra o dono (`OwnerId`) de cada registro para não bloquear essa evolução.

## Funcionalidades

### Essenciais

Todas as funcionalidades abaixo são essenciais. A coluna **Fase** indica a ordem de entrega definida no [PLAN.md](PLAN.md).

| # | Funcionalidade | Módulo | Fase |
|---|---|---|---|
| E0 | Login (proteção dos dados) | Autenticação | 1 |
| E1 | Projetos: criar, editar, arquivar | Projetos | 1 |
| E2 | Tarefas dentro de projetos: título e descrição | Tarefas | 1 |
| E3 | Status da tarefa: A fazer / Fazendo / Feito (D-016) | Tarefas | 1 |
| E4 | Quadro Kanban com arrastar e soltar | Visualizações | 1 |
| E5 | Visualização em lista/tabela | Visualizações | 1 |
| E6 | Prazo (data de entrega) | Tarefas | 1 |
| E7 | Prioridade: Baixa / Média / Alta / Urgente (D-017) | Tarefas | 1 |
| E8 | Subtarefas como checklist dentro da tarefa (D-018) | Tarefas | 2 |
| E9 | Comentários/anotações na tarefa | Tarefas | 2 |
| E10 | Anexos de arquivos (até 10 MB cada, guardados no PostgreSQL) | Tarefas | 2 |
| E11 | Etiquetas/tags com cor | Tarefas | 2 |
| E12 | Busca e filtros | Busca e filtros | 2 |
| E13 | Calendário (tarefas por prazo) | Visualizações | 2 |
| E14 | Sprints | Sprints | 3 |
| E15 | Controle de horas (cronômetro e lançamento manual) | Horas | 3 |
| E16 | Dashboard/relatórios | Dashboard | 3 |
| E17 | Notificações/lembretes por e-mail | Notificações | 3 |

### Desejáveis (nice-to-have)

Entram na Fase 4. Cada item exige uma mini-spec com critérios de aceitação antes de ser implementado (CONSTITUTION VII.4).

| # | Funcionalidade |
|---|---|
| N1 | Gráfico de Gantt / linha do tempo |
| N2 | Dependências entre tarefas (uma bloqueia a outra) |
| N3 | Tarefas recorrentes |
| N4 | Templates de projeto/tarefa |
| N5 | Automações (ex.: ao mover para Feito, executar ação) |
| N6 | Importar dados do Jira/ClickUp/Bitrix |
| N7 | Exportar dados (CSV/JSON) |
| N8 | PWA (instalável no celular) |
| N9 | Modo escuro |
| N10 | Integração com e-mail, GitHub ou calendário externo (Google Calendar) |
| N11 | Recursos de IA (ex.: gerar tarefas a partir de um texto) |

### Fora do escopo

1. Vários usuários, times e permissões **nesta versão** (multiusuário futuro: D-003).
2. Venda como SaaS, planos ou cobrança.
3. Chat em tempo real.
4. Gestão financeira do projeto (orçamento, custos, faturamento).
5. Wiki/base de documentação.
6. Portal para clientes externos.
7. App mobile nativo (Android/iOS) — o PWA (N8) cobre o celular.
8. Multi-idioma — a interface é somente em português.

## Módulos

- **Módulo 1: Autenticação** - Login/logout e registro do único usuário. Regras: Registro só é permitido enquanto não existe nenhum usuário (D-024). Todas as páginas exigem login.
- **Módulo 2: Projetos** - Criar, editar, arquivar e desarquivar projetos. Regras: Nome obrigatório (até 100 caracteres). Projeto arquivado é somente leitura; projetos não são excluídos (D-020).
- **Módulo 3: Tarefas** - Tarefas com título, descrição, status, prazo, prioridade, checklist, comentários, anexos e etiquetas. Regras: Título obrigatório (até 200). Ao entrar em "Feito" registra data de conclusão; ao sair, limpa. Excluir exige confirmação.
- **Módulo 4: Visualizações** - Kanban (arrastar e soltar), lista/tabela, calendário. Regras: Arrastar no Kanban altera status e ordem e persiste. Mover também por menu (acessibilidade).
- **Módulo 5: Sprints** - Planejar, iniciar e encerrar sprints por projeto. Regras: Fim ≥ início. No máximo uma sprint ativa por projeto. Ao encerrar, tarefas não concluídas voltam ao backlog (D-021).
- **Módulo 6: Horas** - Registrar tempo por tarefa (cronômetro e lançamento manual). Regras: No máximo um cronômetro rodando; iniciar outro para o anterior (D-022). Duração > 0.
- **Módulo 7: Busca e filtros** - Busca textual e filtros combináveis. Regras: Busca em título e descrição, em todos os projetos ativos. Filtros: status, prioridade, etiqueta, prazo, projeto.
- **Módulo 8: Dashboard/Relatórios** - Visão geral e tela inicial. Regras: Contagem por status, atrasadas, vencendo hoje, horas da semana, progresso da sprint ativa.
- **Módulo 9: Notificações** - Resumo diário por e-mail. Regras: Um e-mail por dia no horário configurado com tarefas atrasadas, de hoje e de amanhã; nada é enviado se a lista estiver vazia; nunca duas vezes no mesmo dia (D-023).

## Stack

- **Frontend**: Blazor Web App (.NET 10), render mode Interactive Server, MudBlazor (D-004)
- **Backend**: ASP.NET Core (.NET 10 LTS), Application services em C#
- **Database**: PostgreSQL 17 em Docker Compose (WSL), porta local 5433 (D-032); EF Core + Npgsql
- **Autenticação**: ASP.NET Core Identity (cookie)
- **E-mail**: MailKit via SMTP do Gmail com senha de app (D-006)
- **Tarefas agendadas**: `BackgroundService` nativo do .NET
- **Testes**: xUnit; integração contra o PostgreSQL do Docker Compose (D-033)
- **Arquitetura**: DDD em camadas + Repository + Unit of Work (D-013)
- **Prática de desenvolvimento**: TDD: Red → Green → Refactor (D-031)

## Constraints técnicas

1. **Prazo**: primeira versão usável em 2026-12-11 (hoje) = Fase 1 do [PLAN.md](PLAN.md). As fases seguintes não têm data.
2. **Ambiente**: Windows + WSL + Docker. Execução apenas local (`localhost`).
3. **Orçamento zero**: somente ferramentas gratuitas (D-008).
4. **Anexos** armazenados no PostgreSQL (`bytea`), máximo de 10 MB por arquivo (D-005).
5. **Volume de referência**: ~50 projetos e ~10 mil tarefas (D-009). Consultas diretas, sem cache e sem busca full-text, são suficientes.
6. **Sem backup automático** (D-007) — risco aceito: perder o volume Docker significa perder todos os dados e anexos.
7. **Idioma**: interface em pt-BR; código em inglês.
8. **Dispositivos**: desktop primeiro; responsivo para uso no navegador do celular.
9. Todas as regras da [CONSTITUTION.md](CONSTITUTION.md).

## Critérios de aceitação

> Sugeridos durante a entrevista e aceitos pelo autor (D-012). Formato: **Dado** / **Quando** / **Então**.
> **Versão de hoje pronta** = todos os critérios da Fase 1 + Globais.
> **Cancelar Jira/ClickUp/Bitrix** = todos os critérios das Fases 1, 2 e 3.

### Fase 1 — núcleo

- [ ] **AC-AUTH-01**: Dado um banco sem usuários, quando acesso o sistema, então sou levado ao registro e crio minha conta.
- [ ] **AC-AUTH-02**: Dado que já existe um usuário, quando acesso a página de registro, então ela não está disponível.
- [ ] **AC-AUTH-03**: Dado que não estou logado, quando acesso qualquer página, então sou redirecionado ao login.
- [ ] **AC-PRJ-01**: Quando crio um projeto com nome, então ele aparece na barra lateral. Com nome vazio ou acima de 100 caracteres, vejo uma mensagem de erro e nada é salvo.
- [ ] **AC-PRJ-02**: Quando edito nome e descrição de um projeto, então as alterações persistem após recarregar a página.
- [ ] **AC-PRJ-03**: Quando arquivo um projeto, então ele sai da lista de ativos, aparece em "Arquivados" e suas tarefas ficam somente leitura. Ao desarquivar, volta ao normal.
- [ ] **AC-TSK-01**: Quando crio uma tarefa com título em um projeto, então ela nasce com status "A fazer" e prioridade "Média". Sem título, vejo erro.
- [ ] **AC-TSK-02**: Quando edito título, descrição, prazo e prioridade, então as alterações persistem.
- [ ] **AC-TSK-03**: Quando movo uma tarefa para "Feito", então a data de conclusão é registrada; quando a tiro de "Feito", a data é limpa.
- [ ] **AC-TSK-04**: Quando excluo uma tarefa, então o sistema pede confirmação; sem confirmar, nada é excluído.
- [ ] **AC-VIEW-01**: Dado o Kanban de um projeto com três colunas, quando arrasto um cartão para outra coluna, então o status muda e continua igual após recarregar (F5).
- [ ] **AC-VIEW-02**: Quando reordeno cartões dentro de uma coluna, então a ordem persiste após recarregar.
- [ ] **AC-VIEW-03**: Quando uso o menu "Mover para…" do cartão pelo teclado, então o status muda como no arrastar.
- [ ] **AC-VIEW-04**: Na visualização em lista, posso ordenar por prazo e por prioridade; tarefas atrasadas aparecem destacadas.
- [ ] **AC-HOME-01**: Quando faço login, então a tela inicial mostra as tarefas atrasadas e as que vencem hoje, de todos os projetos ativos.

### Fase 2 — detalhamento

- [ ] **AC-CHK-01**: Quando adiciono, marco e removo itens do checklist, então o cartão mostra o progresso (ex.: "2/5").
- [ ] **AC-COM-01**: Quando adiciono um comentário, então ele aparece com data e hora; posso editá-lo e excluí-lo (com confirmação).
- [ ] **AC-TAG-01**: Quando crio uma etiqueta com nome e cor, então posso aplicá-la a várias tarefas. Nome duplicado (ignorando maiúsculas) é rejeitado.
- [ ] **AC-ATT-01**: Quando envio um arquivo de até 10 MB, então ele aparece na tarefa e o download devolve o arquivo idêntico.
- [ ] **AC-ATT-02**: Quando envio um arquivo acima de 10 MB, então vejo uma mensagem de erro e nada é salvo.
- [ ] **AC-ATT-03**: Quando excluo um anexo, então o sistema pede confirmação.
- [ ] **AC-SRC-01**: Quando busco um texto, então vejo as tarefas cujo título ou descrição o contém, de todos os projetos ativos.
- [ ] **AC-SRC-02**: Quando combino filtros (status, prioridade, etiqueta, prazo: atrasadas/hoje/esta semana, projeto), então o resultado respeita todos ao mesmo tempo.
- [ ] **AC-CAL-01**: No calendário mensal, cada tarefa com prazo aparece no seu dia; clicar abre a tarefa; posso navegar entre meses.

### Fase 3 — gestão

- [ ] **AC-SPR-01**: Quando crio uma sprint com nome, início e fim, então ela aparece no projeto. Com fim antes do início, vejo erro.
- [ ] **AC-SPR-02**: Dado que um projeto já tem sprint ativa, quando tento iniciar outra, então vejo erro.
- [ ] **AC-SPR-03**: Quando encerro uma sprint, então as tarefas não concluídas voltam ao backlog e a sprint mostra concluídas/total.
- [ ] **AC-SPR-04**: O Kanban pode ser filtrado pela sprint ativa.
- [ ] **AC-TIME-01**: Quando inicio o cronômetro em uma tarefa, então ele roda; se outro estava rodando, o anterior é encerrado automaticamente.
- [ ] **AC-TIME-02**: Quando lanço horas manualmente, então a duração precisa ser maior que zero; vejo total de horas por tarefa e por projeto.
- [ ] **AC-DASH-01**: O dashboard mostra: quantidade por status, atrasadas, vencendo hoje, horas registradas na semana e progresso da sprint ativa de cada projeto.
- [ ] **AC-NOT-01**: Dado um e-mail configurado, quando chega o horário do resumo diário, então recebo um e-mail com tarefas atrasadas, de hoje e de amanhã que não estão em "Feito". Sem tarefas, nenhum e-mail é enviado.
- [ ] **AC-NOT-02**: O resumo nunca é enviado duas vezes no mesmo dia, mesmo se o sistema reiniciar.
- [ ] **AC-NOT-03**: Se o envio SMTP falhar, o erro é registrado em log, o sistema continua funcionando e tenta de novo no próximo ciclo.

### Globais

- [ ] **AC-GLB-01**: `dotnet test` passa sem falhas.
- [ ] **AC-GLB-02**: Os dados persistem após reiniciar a aplicação e o container do PostgreSQL.
- [ ] **AC-GLB-03**: Toda a interface está em português; todo o código está em inglês.
- [ ] **AC-GLB-04**: Nenhuma ação destrutiva acontece sem confirmação.
