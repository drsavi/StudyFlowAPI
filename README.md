# StudyFlow API

API REST didática para gerenciar **cursos** e **aulas**. Projeto pensado como case de portfólio e base para aula-teste de back-end .NET com iniciantes.

## Objetivo didático

Demonstrar o fluxo de uma requisição HTTP até a persistência:

```text
Controller → DTO → Service → AppDbContext → EF Core → SQLite
```

> Sem Clean Architecture, sem Repository, sem autenticação — estrutura simples para ensino.

## Tecnologias

.NET 8 · ASP.NET Core Web API · Entity Framework Core 8 · SQLite · Swagger · C#

## Estrutura

```text
StudyFlow.Api/
├── Controllers/     → Endpoints HTTP
├── Dtos/            → Contratos de entrada e saída
├── Services/        → Regras de aplicação
├── Data/            → AppDbContext (EF Core)
├── Entities/        → Modelo de banco
├── Migrations/      → Schema versionado
├── scripts/         → Utilitários locais
└── Program.cs       → Configuração e DI
```

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/courses` | Lista cursos |
| POST | `/api/courses` | Cria curso |
| GET | `/api/courses/{id}` | Busca por ID |
| PUT | `/api/courses/{id}` | Atualiza curso |
| DELETE | `/api/courses/{id}` | Remove curso |
| GET | `/api/courses/{courseId}/lessons` | Lista aulas |
| POST | `/api/courses/{courseId}/lessons` | Cria aula |
| PUT | `/api/courses/{courseId}/lessons/{lessonId}/complete` | Conclui aula |

## Como executar

**Pré-requisito:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
cd StudyFlow.Api
dotnet ef database update
dotnet run
```

Swagger: `http://localhost:5280/swagger`

## Resetar o banco (ensaios)

```bash
cd StudyFlow.Api
.\scripts\reset-db.ps1
dotnet run
```

Ou manualmente:

```bash
del studyflow.db
dotnet ef database update
dotnet run
```

## Usar na aula-teste

O projeto possui branches preparadas:

| Branch | Uso |
|---|---|
| `aula-start` | Live coding — `POST /api/courses` com TODOs |
| `aula-final` | Plano B — versão completa funcional |
| `main` | Versão final de referência |

```bash
git checkout aula-start
cd StudyFlow.Api
.\scripts\reset-db.ps1
dotnet run
```

Roteiro completo: [`docs/AULA_TESTE.md`](docs/AULA_TESTE.md) · Cola pessoal: [`docs/AULA_COLA.md`](docs/AULA_COLA.md)

## Testar com .http

Arquivo `StudyFlow.Api/StudyFlow.Api.http` com fluxo numerado (plano B se o Swagger falhar).

## Licença

Projeto educacional — livre para uso em portfólio e demonstrações.
