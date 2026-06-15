# StudyFlow API — Roteiro da Aula-Teste (18 min + 2 min margem)

Tema: **Construindo uma API REST com ASP.NET Core: Controller, DTO, Service, Dependency Injection e persistência com EF Core**

Foco do live coding: `POST /api/courses`

---

## Ordem dos arquivos durante a aula

1. Swagger
2. `Entities/Course.cs`
3. `Data/AppDbContext.cs`
4. `Dtos/CreateCourseRequest.cs`
5. `Services/CourseService.cs`
6. `Controllers/CoursesController.cs`
7. `Program.cs`
8. Swagger novamente

> Evitar abrir arquivos não planejados durante a aula para não perder tempo.

---

## Status HTTP na aula

| Status | Nome | Quando aparece na aula |
|---|---|---|
| 200 | OK | Listar cursos |
| 201 | Created | Criar curso |
| 204 | No Content | Atualizar ou excluir |
| 400 | Bad Request | Dados inválidos, como título vazio |
| 404 | Not Found | Curso ou aula inexistente |
| 500 | Internal Server Error | Erro inesperado |

---

## Antes da aula (preparação)

```bash
git checkout aula-start
cd StudyFlow.Api
.\scripts\reset-db.ps1
dotnet run
```

- [ ] Swagger aberto em `http://localhost:5280/swagger`
- [ ] `docs/AULA_COLA.md` aberto em outra aba (cola pessoal)
- [ ] Plano B testado: `git checkout aula-final && dotnet run`

---

## 0–2 min — Abertura e objetivo

**Objetivo:** contextualizar a aula e apresentar o fluxo completo.

**Abrir:** estrutura de pastas + Swagger (sem executar ainda)

**O que falar:**
> "Hoje vamos construir juntos o endpoint que cria um curso. Vamos seguir o caminho de uma requisição HTTP até o banco SQLite."

**Demonstrar:** diagrama verbal ou slide com o fluxo:

```text
Cliente / Swagger → Endpoint → Controller → DTO → Service → AppDbContext → EF Core → SQLite → Resposta HTTP
```

**Pergunta para a turma:** "O que vocês acham que uma API REST faz?"

**Risco de tempo:** baixo | **Se atrasar:** pule a pergunta e vá direto ao fluxo.

---

## 2–4 min — O que é API REST, endpoint e Swagger

**Objetivo:** alinhar vocabulário básico.

**Abrir:** Swagger (`/swagger`)

**O que falar:**
> "API REST é um serviço que responde requisições HTTP. Endpoint é a URL + método. Swagger é nossa ferramenta para testar sem frontend."

**Demonstrar:** endpoints visíveis, expandir `POST /api/courses`

**Pergunta:** "Qual método HTTP usamos para criar um recurso?"

**Risco de tempo:** baixo | **Se atrasar:** não execute GET; apenas mostre a interface.

---

## 4–6 min — Entity, DbContext e EF Core

**Objetivo:** mostrar como o dado é modelado e persistido.

**Abrir:** `Entities/Course.cs` → `Data/AppDbContext.cs`

**O que falar:**
> "Entity representa a tabela. DbContext é a ponte com SQLite. EF Core traduz operações C# em SQL."

**Demonstrar:** propriedades de Course, `DbSet<Course>`, mencionar migration `InitialCreate`

**Pergunta:** "Por que o Id é um Guid?"

**Risco de tempo:** médio | **Se atrasar:** mostrar só Entity e DbSet.

---

## 6–8 min — DTO e contrato da API

**Objetivo:** explicar por que não usamos Entity na entrada/saída.

**Abrir:** `Dtos/CreateCourseRequest.cs` → `Dtos/CourseResponse.cs`

**O que falar:**
> "DTO define o contrato. CreateCourseRequest entra no POST. CourseResponse sai com Id e CreatedAt."

**Demonstrar:** `[Required]`, `[MaxLength(100)]`, diferença request vs response

**Pergunta:** "Por que não recebemos a Entity direto no Controller?"

**Risco de tempo:** baixo | **Se atrasar:** mostrar só CreateCourseRequest.

---

## 8–12 min — Live coding no Service

**Objetivo:** implementar `CourseService.CreateAsync`.

**Abrir:** `Services/CourseService.cs`

**Live coding (TODOs da branch aula-start):**
1. Criar `Course` a partir do DTO
2. `_context.Courses.Add(course)`
3. `await _context.SaveChangesAsync()`
4. Retornar `ToResponse(course)`

**Pergunta:** "Quem deve acessar o banco: Controller ou Service?"

**Risco de tempo:** alto | **Se atrasar:** implemente só CreateAsync.

---

## 12–15 min — Live coding no Controller

**Objetivo:** conectar HTTP ao Service.

**Abrir:** `Controllers/CoursesController.cs`

**Live coding (TODOs da branch aula-start):**
1. Validar `ModelState`
2. Chamar `_courseService.CreateAsync(request)`
3. Retornar `CreatedAtAction(...)`

**Pergunta:** "Qual status HTTP indica recurso criado?"

**Risco de tempo:** alto | **Se atrasar:** use plano B parcial da branch aula-final.

---

## 15–16:30 min — Dependency Injection no Program.cs

**Objetivo:** mostrar como o Service chega ao Controller.

**Abrir:** `Program.cs`

**Demonstrar:** `AddScoped<ICourseService, CourseService>()` e `AddDbContext`

**Pergunta:** "O que acontece se não registrarmos o Service?"

**Risco de tempo:** baixo | **Se atrasar:** aponte só a linha AddScoped.

---

## 16:30–18:30 min — Teste no Swagger

**Demonstrar (nesta ordem):**
1. `POST /api/courses` → 201 Created
2. `GET /api/courses` → curso na lista
3. `POST` com `"title": ""` → 400 Bad Request
4. (Opcional) GET id inexistente → 404 Not Found

**Risco de tempo:** médio | **Se atrasar:** faça só POST + GET.

---

## 18:30–20 min — Recapitulação e interação final

**Recapitular:**
```text
POST /api/courses → Controller → DTO → Service → DbContext → SQLite → 201 Created
```

**Pergunta final:** "Qual camada implementariam primeiro: Controller ou Service?"

---

## Plano B

```bash
git checkout aula-final
cd StudyFlow.Api
dotnet run
```

## Reset do banco

```bash
cd StudyFlow.Api
.\scripts\reset-db.ps1
dotnet run
```

## Apoio: StudyFlow.Api.http

Plano B se o Swagger falhar (REST Client no VS Code).
