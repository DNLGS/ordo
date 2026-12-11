# IMPLEMENT — Ordo

> Versão 1.0 · 2026-12-11
> Como executar as tarefas de [TASKS.md](TASKS.md) respeitando a [CONSTITUTION.md](CONSTITUTION.md). Vale para você e para qualquer agente de IA.

---

## 1. Pré-requisitos

| Item | Verificação |
|---|---|
| .NET 10 SDK | `dotnet --version` → `10.x` |
| WSL 2 + Docker | `docker compose version` (dentro do WSL ou via Docker Desktop) |
| EF Core CLI | `dotnet tool install --global dotnet-ef` → `dotnet ef --version` |
| Git | `git --version` |
| Gmail com verificação em duas etapas (Fase 3) | Necessário para gerar a senha de app |

## 2. Primeira configuração

### 2.1 Banco de dados (T003)

`docker-compose.yml` na raiz:

```yaml
services:
  postgres:
    image: postgres:17
    container_name: ordo-postgres
    environment:
      POSTGRES_DB: ordo
      POSTGRES_USER: ordo
      POSTGRES_PASSWORD: ${ORDO_DB_PASSWORD:?defina ORDO_DB_PASSWORD no .env}
    ports:
      - "127.0.0.1:5432:5432"
    volumes:
      - ordo-data:/var/lib/postgresql/data
    restart: unless-stopped
volumes:
  ordo-data:
```

`.env` na raiz (no `.gitignore`): `ORDO_DB_PASSWORD=<senha>`.

```bash
docker compose up -d
docker exec ordo-postgres pg_isready -U ordo
```

> Nunca use `docker compose down -v` — o `-v` apaga o volume e, sem backup (D-007), todos os dados.

### 2.2 Solução (T001)

```bash
dotnet new sln -n Ordo
dotnet new classlib -n Ordo.Domain -o src/Ordo.Domain
dotnet new classlib -n Ordo.Application -o src/Ordo.Application
dotnet new classlib -n Ordo.Infrastructure -o src/Ordo.Infrastructure
dotnet new blazor -n Ordo.Web -o src/Ordo.Web --auth Individual --interactivity Server --all-interactive
dotnet new xunit -n Ordo.Domain.Tests -o tests/Ordo.Domain.Tests
dotnet new xunit -n Ordo.Application.Tests -o tests/Ordo.Application.Tests
dotnet new xunit -n Ordo.Infrastructure.Tests -o tests/Ordo.Infrastructure.Tests
dotnet new xunit -n Ordo.Architecture.Tests -o tests/Ordo.Architecture.Tests
dotnet sln add src/*/*.csproj tests/*/*.csproj
```

Referências (CONSTITUTION II.2):

```bash
dotnet add src/Ordo.Application reference src/Ordo.Domain
dotnet add src/Ordo.Infrastructure reference src/Ordo.Application src/Ordo.Domain
dotnet add src/Ordo.Web reference src/Ordo.Application src/Ordo.Infrastructure
dotnet add tests/Ordo.Domain.Tests reference src/Ordo.Domain
dotnet add tests/Ordo.Application.Tests reference src/Ordo.Application
dotnet add tests/Ordo.Infrastructure.Tests reference src/Ordo.Infrastructure
dotnet add tests/Ordo.Architecture.Tests reference src/Ordo.Web
```

Pacotes:

```bash
dotnet add src/Ordo.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add src/Ordo.Infrastructure package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add src/Ordo.Infrastructure package MailKit                 # Fase 3
dotnet add src/Ordo.Web package MudBlazor
dotnet add src/Ordo.Web package Microsoft.EntityFrameworkCore.Design
dotnet add tests/Ordo.Infrastructure.Tests package Testcontainers.PostgreSql
dotnet add tests/Ordo.Application.Tests package Microsoft.Extensions.TimeProvider.Testing
```

Usar a versão estável mais recente compatível com .NET 10. Remover o pacote SQLite que o template adiciona.

### 2.3 Segredos

```bash
cd src/Ordo.Web
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Ordo" "Host=localhost;Port=5432;Database=ordo;Username=ordo;Password=<senha>"
# Fase 3:
dotnet user-secrets set "Smtp:Host" "smtp.gmail.com"
dotnet user-secrets set "Smtp:Port" "587"
dotnet user-secrets set "Smtp:User" "<seu-gmail>"
dotnet user-secrets set "Smtp:Password" "<senha-de-app>"
dotnet user-secrets set "Smtp:From" "<seu-gmail>"
```

### 2.4 Rodar

```bash
dotnet ef database update -p src/Ordo.Infrastructure -s src/Ordo.Web
dotnet run --project src/Ordo.Web          # http://localhost:5080
dotnet watch --project src/Ordo.Web         # com hot reload
```

## 3. Ciclo de cada tarefa

1. **Escolher** a próxima tarefa `[ ]` em TASKS.md cujas dependências estão `[x]`.
2. **Ler** os trechos do SPEC (critérios AC-* citados), DATA-MODEL e DESIGN que ela toca.
3. **TDD**, uma regra por vez, em Domain e depois Application:
   - **Red**: escrever o teste, rodar `dotnet test` e vê-lo falhar pelo motivo esperado;
   - **Green**: escrever o mínimo de código para passar;
   - **Refactor**: limpar mantendo tudo verde.
4. **Completar** de dentro para fora: Infrastructure (teste de integração antes, quando houver consulta ou índice; + migração) → Web.
5. **Migração** quando o modelo mudar:
   ```bash
   dotnet ef migrations add <NomeEmIngles> -p src/Ordo.Infrastructure -s src/Ordo.Web -o Persistence/Migrations
   dotnet ef database update -p src/Ordo.Infrastructure -s src/Ordo.Web
   ```
6. **Verificar**: `dotnet build` e `dotnet test` verdes; conferir na tela os critérios AC-* da tarefa.
7. **Marcar** `[x]` em TASKS.md.
8. **Commit** (Conventional Commits, inglês, com o id da tarefa):
   ```
   feat(projects): add archive and unarchive (T016)
   ```

Se surgir dúvida de requisito durante a tarefa: **parar**, registrar em DECISIONS.md e decidir antes de codificar (CONSTITUTION VII.5).

## 4. Definição de Pronto

Uma tarefa só é `[x]` quando:

- [ ] Compila sem warnings (`TreatWarningsAsErrors`).
- [ ] Toda regra de negócio nova tem teste, escrito antes do código (TDD), e `dotnet test` passa inteiro.
- [ ] Teste de arquitetura verde.
- [ ] Consultas novas filtram por `OwnerId`.
- [ ] Texto visível em pt-BR; código, logs e commits em inglês.
- [ ] Ação destrutiva nova tem diálogo de confirmação.
- [ ] Critérios AC-* da tarefa conferidos na tela.
- [ ] Nenhum segredo no diff.
- [ ] Migração criada e aplicada, se o modelo mudou.

## 5. Usando um agente de IA

Prompt sugerido por tarefa:

```
Leia docs/CONSTITUTION.md, docs/SPEC.md, docs/DESIGN.md, docs/DATA-MODEL.md e docs/IMPLEMENT.md.
Implemente a tarefa T0xx de docs/TASKS.md seguindo o ciclo da seção 3 e a Definição de Pronto.
Não implemente nada fora da tarefa. Se algo estiver ambíguo, pare e me pergunte.
```

Uma tarefa por vez; revisar o diff antes do commit.

## 6. Comandos úteis

| Objetivo | Comando |
|---|---|
| Subir banco | `docker compose up -d` |
| Parar banco (mantém dados) | `docker compose stop` |
| Todos os testes | `dotnet test` |
| Só testes de domínio | `dotnet test tests/Ordo.Domain.Tests` |
| Lista de migrações | `dotnet ef migrations list -p src/Ordo.Infrastructure -s src/Ordo.Web` |
| Desfazer última migração (não aplicada) | `dotnet ef migrations remove -p src/Ordo.Infrastructure -s src/Ordo.Web` |
| psql no container | `docker exec -it ordo-postgres psql -U ordo -d ordo` |

## 7. Problemas comuns

| Sintoma | Causa provável | Solução |
|---|---|---|
| App no Windows não conecta em `localhost:5432` | Docker roda só dentro do WSL sem encaminhamento | Verificar `localhostForwarding=true` em `%UserProfile%\.wslconfig` e reiniciar com `wsl --shutdown`; ou rodar o `dotnet` dentro do WSL |
| Testcontainers não encontra Docker | Testes rodando no Windows sem acesso ao daemon do WSL | Rodar `dotnet test` dentro do WSL ou expor o daemon via Docker Desktop |
| Upload falha acima de ~500 KB | Limite padrão do `OpenReadStream` | Passar `maxAllowedSize: 10 * 1024 * 1024` |
| E-mail não envia | Senha normal no lugar da senha de app / 2FA desligado | Gerar senha de app no Google e atualizar user-secrets |
| Dados "somem" depois de editar em outra aba | `DbContext` reaproveitado no circuito | Garantir uso de `IUnitOfWorkFactory` (D-026) |
