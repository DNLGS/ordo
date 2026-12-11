# Ordo
> Sistema próprio de gestão de projetos que substitui Jira, ClickUp e Bitrix, eliminando o custo de licença dessas ferramentas.

## Stack
| Camada | Tecnologia |
|--------|------------|
| Frontend | Blazor Web App (.NET 10), Interactive Server, MudBlazor |
| Backend | ASP.NET Core (.NET 10 LTS), Application services em C# |
| Database | PostgreSQL 17 em Docker Compose (WSL), porta local 5433; EF Core + Npgsql |
| Autenticação | ASP.NET Core Identity (cookie) |
| E-mail | MailKit via SMTP do Gmail com senha de app |
| Tarefas agendadas | `BackgroundService` |
| Testes | xUnit |
| Arquitetura | DDD em camadas + Repository + Unit of Work |

## Estrutura de pastas
```
.
├─ docs/                          # documentos do Spec Driven Development
├─ src/
│  ├─ Ordo.Domain/                # agregados, regras e interfaces de repositório
│  ├─ Ordo.Application/           # casos de uso e DTOs
│  ├─ Ordo.Infrastructure/        # EF Core, repositórios, migrações, Identity
│  └─ Ordo.Web/                   # Blazor: composition root e interface
├─ tests/
│  ├─ Ordo.Domain.Tests/          # regras de negócio
│  ├─ Ordo.Application.Tests/     # casos de uso com persistência em memória
│  ├─ Ordo.Infrastructure.Tests/  # repositórios contra o PostgreSQL
│  ├─ Ordo.Web.Tests/             # /health e controle de acesso
│  └─ Ordo.Architecture.Tests/    # direção das dependências
├─ docker-compose.yml             # PostgreSQL local
└─ Ordo.slnx                      # solução
```

## Como rodar localmente
Banco (Windows + WSL; deixe um terminal WSL aberto, pois o WSL ocioso desliga o container):

```bash
cp .env.example .env                # defina ORDO_DB_PASSWORD
wsl -e docker compose up -d
```

Backend e frontend (Blazor, um único processo), em Git Bash:

```bash
pw=$(grep '^ORDO_DB_PASSWORD=' .env | cut -d= -f2-)
dotnet user-secrets set "ConnectionStrings:Ordo" "Host=127.0.0.1;Port=5433;Database=ordo;Username=ordo;Password=$pw" --project src/Ordo.Web
dotnet ef database update -p src/Ordo.Infrastructure -s src/Ordo.Web
dotnet run --project src/Ordo.Web   # http://localhost:5080
```

Verificação:

```bash
dotnet build
dotnet test
curl -i http://localhost:5080/health
```

## Padrões de código
- Nomenclatura de arquivos: nomes em inglês; convenção a definir
- Nomenclatura de variáveis e funções: nomes em inglês; convenção a definir
- Estrutura de endpoints: a definir
- Estrutura de componentes: componentes Blazor sem regra de negócio; acessam apenas serviços da Application
- Tipagem: C# com `Nullable` habilitado e `TreatWarningsAsErrors`

## TDD
- Framework backend: xUnit
- Framework frontend: a definir (componentes Blazor são conferidos pelos critérios de aceitação)
- Onde ficam os testes: `tests/`, um projeto por camada, com subpastas espelhando `src/`
- Regra: toda regra de negócio tem teste, escrito antes do código (Red → Green → Refactor) em Domain e Application
- Testes críticos deste projeto:
  - [ ] Sem login, qualquer página redireciona ao login; o registro só existe enquanto não há usuário (AC-AUTH-01 a 03)
  - [ ] Mover para "Feito" registra a data de conclusão; tirar de "Feito" limpa (AC-TSK-03)
  - [ ] Mudança de coluna e ordem no Kanban persiste após recarregar (AC-VIEW-01 e 02)

## Nunca fazer
- Nunca executar ação destrutiva sem confirmação na interface
- Nunca colocar regra de negócio fora do Domain
- Nunca expor a aplicação ou o banco fora de `localhost`
- Nunca introduzir serviço ou ferramenta paga
- Nunca escrever código em português nem texto de interface em outro idioma que não pt-BR

## Decisões em aberto
- [ ] Revisar D-016 e D-017: status fixos (A fazer / Fazendo / Feito) e prioridades (Baixa / Média / Alta / Urgente)
- [ ] Revisar D-018 e D-020: subtarefas como checklist; projetos arquivados, nunca excluídos
- [ ] Revisar D-021 a D-024: encerramento de sprint, cronômetro único, resumo diário e registro de conta
