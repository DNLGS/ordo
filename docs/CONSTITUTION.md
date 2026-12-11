# CONSTITUTION — Ordo

> Versão 1.1.1 · 2026-12-11
> Princípios inegociáveis do projeto. Qualquer SPEC, PLAN, TASK ou código que contradiga este documento está errado — ou a Constitution precisa ser emendada antes (ver Governança).

---

## Artigo I — Propósito

1. O Ordo substitui Jira, ClickUp e Bitrix na gestão dos projetos do autor, **sem custo de licença**.
2. Toda decisão que introduza custo recorrente (serviço pago, licença, hospedagem) precisa ser registrada em [DECISIONS.md](DECISIONS.md) antes de ser adotada.

## Artigo II — Arquitetura: DDD em camadas

1. A solução tem quatro camadas: **Domain**, **Application**, **Infrastructure**, **Web**.
2. Dependências apontam para dentro:
   - `Domain` não referencia nenhum outro projeto da solução nem pacotes de infraestrutura (EF Core, ASP.NET Core, MailKit).
   - `Application` referencia apenas `Domain`.
   - `Infrastructure` implementa interfaces definidas em `Domain` e `Application`.
   - `Web` é a composition root: registra dependências e contém apenas UI.
3. **Regras de negócio vivem no Domain** (entidades, value objects, invariantes). A Application orquestra casos de uso. Nenhuma regra de negócio em componentes Blazor, repositórios ou configurações do EF.
4. Entidades alteram estado apenas por métodos com intenção (`task.MoveTo(status)`), nunca por setters públicos.
5. **Repository**: um repositório por raiz de agregado; interface no `Domain`, implementação na `Infrastructure`. Proibido repositório genérico exposto (`IRepository<T>`). Persistência confirmada via Unit of Work.
6. Componentes Blazor não acessam `DbContext` nem repositórios — apenas serviços da `Application`.

## Artigo III — Testes

1. **Toda regra de negócio tem teste automatizado** (xUnit). Sem teste, a tarefa não está pronta.
2. Por camada:
   - `Domain`: testes unitários puros, sem banco e sem mocks de framework.
   - `Application`: testes com repositórios/Unit of Work falsos em memória.
   - `Infrastructure`: testes de integração contra PostgreSQL real (o do Docker Compose, D-033) para consultas não triviais (filtros, busca, índices únicos).
3. Bug corrigido = teste que reproduz o bug, escrito antes da correção.
4. A suíte inteira (`dotnet test`) passa antes de cada commit na `main`.
5. Um teste de arquitetura garante a regra de dependências do Artigo II.
6. **TDD (Test-Driven Development)** é obrigatório para regras de negócio e casos de uso (`Domain` e `Application`), no ciclo **Red → Green → Refactor**:
   - **Red**: escrever um teste que falha pelo motivo esperado;
   - **Green**: escrever o mínimo de código para ele passar;
   - **Refactor**: melhorar o código mantendo os testes verdes.
   Nenhum código de regra é escrito antes do teste que o exige. Em `Infrastructure`, o teste de integração também vem antes quando houver comportamento a verificar (consultas, índices). Componentes Blazor são validados pelos critérios de aceitação, sem TDD.

## Artigo IV — Código

1. **Código 100% em inglês**: nomes, comentários, mensagens de commit, logs e mensagens de exceção técnicas.
2. **Interface 100% em português (pt-BR)**: todo texto visível ao usuário.
3. `Nullable` habilitado e `TreatWarningsAsErrors` ligado em todos os projetos.
4. Simplicidade primeiro: não adicionar pacote para o que a plataforma .NET já oferece; sem abstrações "para o futuro" — a única exceção aprovada é o `OwnerId` (Artigo VI.1).
5. Nenhum segredo no repositório (senhas, connection strings com senha, senha de app SMTP). Usar `dotnet user-secrets` ou variáveis de ambiente.

## Artigo V — Git

1. Mensagens no padrão **Conventional Commits**: `feat`, `fix`, `refactor`, `test`, `docs`, `chore`, `build`.
2. **Trunk-based**: commits pequenos direto na `main`. Branch curta é opcional para trabalho experimental.
3. Todo commit na `main` compila e passa nos testes.
4. Cada commit referencia a tarefa quando houver: `feat(tasks): add kanban drag and drop (T021)`.

## Artigo VI — Dados e segurança

1. **Toda raiz de agregado tem `OwnerId`** e toda consulta filtra pelo usuário autenticado. Isso prepara o multiusuário futuro (D-003) sem implementá-lo.
2. Toda página exige autenticação, exceto login e o registro inicial.
3. A aplicação escuta apenas em `localhost`; o PostgreSQL é publicado apenas em `127.0.0.1`.
4. Validação de entrada na fronteira (Application); invariantes garantidas no Domain.
5. Não há backup automático — risco aceito (D-007). Por isso, **nenhuma ação destrutiva acontece sem confirmação explícita na interface**.

## Artigo VII — Spec Driven Development

1. Fluxo obrigatório: `CONSTITUTION → SPEC → DESIGN / DATA-MODEL → PLAN → TASKS → IMPLEMENT`.
2. Mudança de requisito começa no [SPEC.md](SPEC.md), nunca no código.
3. Código sem tarefa correspondente em [TASKS.md](TASKS.md) não entra na `main`.
4. Cada funcionalidade nice-to-have recebe uma mini-spec (seção nova no SPEC, com critérios de aceitação) antes de virar tarefa.
5. Informação ausente ou ambígua vira entrada em [DECISIONS.md](DECISIONS.md) — nunca suposição silenciosa.

## Governança

1. Emendas: editar este arquivo, incrementar a versão e registrar a mudança em [DECISIONS.md](DECISIONS.md).
2. Versionamento semântico: **MAJOR** remove ou altera um princípio; **MINOR** adiciona um princípio; **PATCH** ajusta redação.
3. Em conflito entre documentos, vale a ordem: CONSTITUTION > SPEC > DESIGN/DATA-MODEL > PLAN > TASKS.
