# StudyFlow API — Cola da Aula

Referência rápida para a aula-teste. Formato: explicação curta + resposta se perguntarem + exemplo na aula.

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

## API REST

**Explicação curta:**
Conjunto de regras para expor recursos via HTTP. O cliente envia requisições; o servidor responde com JSON e um status code.

**Se perguntarem mais:**
REST não é uma tecnologia — é um estilo arquitetural. Usamos verbos HTTP (GET, POST, PUT, DELETE) sobre URLs que representam recursos.

**Exemplo na aula:**
`GET /api/courses` lista cursos. `POST /api/courses` cria um curso.

---

## Endpoint

**Explicação curta:**
Combinação de URL + método HTTP. É o "ponto de acesso" da API.

**Se perguntarem mais:**
Um endpoint pode ter métodos diferentes na mesma URL. Ex.: `GET /api/courses` lista; `POST /api/courses` cria.

**Exemplo na aula:**
`POST /api/courses` é o endpoint que implementamos ao vivo.

---

## Método HTTP

**Explicação curta:**
Indica a intenção da requisição: GET (ler), POST (criar), PUT (atualizar), DELETE (remover).

**Se perguntarem mais:**
Na aula usamos GET para listar e POST para criar. PUT e DELETE existem no projeto mas não são o foco do live coding.

**Exemplo na aula:**
"Para criar um curso, usamos POST — não GET."

---

## Swagger

**Explicação curta:**
Interface web que documenta e testa a API sem frontend.

**Se perguntarem mais:**
Gerado automaticamente pelo Swashbuckle. Em Development, acessível em `/swagger`.

**Exemplo na aula:**
Abrir Swagger, expandir `POST /api/courses`, preencher JSON e clicar Execute.

---

## Controller

**Explicação curta:**
Camada HTTP. Recebe requisições, valida DTOs, chama o Service e retorna status + JSON.

**Se perguntarem mais:**
Controllers não devem conter regra de negócio nem acessar o banco diretamente.

**Exemplo na aula:**
`CoursesController.Create` recebe `CreateCourseRequest` e retorna `201 Created`.

---

## DTO

**Explicação curta:**
Objeto que define o contrato de entrada ou saída da API.

**Se perguntarem mais:**
DTO = Data Transfer Object. Separa o que entra/sai da API do modelo interno (Entity).

**Exemplo na aula:**
`CreateCourseRequest` entra no POST. `CourseResponse` sai com Id e CreatedAt.

---

## Entity

**Explicação curta:**
Classe que representa uma tabela no banco de dados.

**Se perguntarem mais:**
Mapeada pelo EF Core. Não é exposta diretamente na API — usamos DTOs na fronteira HTTP.

**Exemplo na aula:**
`Course` com Id, Title, Description, CreatedAt.

---

## DbContext

**Explicação curta:**
Classe que centraliza o acesso ao banco via EF Core.

**Se perguntarem mais:**
Cada `DbSet<T>` representa uma tabela. `SaveChangesAsync()` persiste alterações.

**Exemplo na aula:**
`AppDbContext` com `DbSet<Course> Courses`.

---

## EF Core

**Explicação curta:**
ORM (Object-Relational Mapper) que traduz classes C# em tabelas SQL.

**Se perguntarem mais:**
Evita escrever SQL manual. Migrations versionam o schema do banco.

**Exemplo na aula:**
`_context.Courses.Add(course)` + `SaveChangesAsync()` grava no SQLite.

---

## Migration

**Explicação curta:**
Arquivo que versiona mudanças no schema do banco.

**Se perguntarem mais:**
`dotnet ef migrations add` cria. `dotnet ef database update` aplica. Já temos `InitialCreate` no projeto.

**Exemplo na aula:**
"Mentionar que a migration já existe — não precisamos rodar ao vivo."

---

## Service

**Explicação curta:**
Camada de regra de aplicação. Orquestra DTO ↔ Entity e usa o DbContext.

**Se perguntarem mais:**
Mantém o Controller fino. Concentra lógica como preencher CreatedAt automaticamente.

**Exemplo na aula:**
`CourseService.CreateAsync` — foco do live coding.

---

## Dependency Injection

**Explicação curta:**
O framework cria e entrega dependências automaticamente.

**Se perguntarem mais:**
Registramos `ICourseService → CourseService` no `Program.cs`. O Controller recebe via construtor.

**Exemplo na aula:**
```csharp
builder.Services.AddScoped<ICourseService, CourseService>();
```

---

## SQLite

**Explicação curta:**
Banco relacional em arquivo local, sem servidor externo.

**Se perguntarem mais:**
Ideal para demo e aula. Em produção, PostgreSQL ou SQL Server são mais comuns.

**Exemplo na aula:**
Arquivo `studyflow.db` na pasta do projeto.

---

## 201 Created

**Explicação curta:**
Recurso criado com sucesso.

**Se perguntarem mais:**
Retornado com `CreatedAtAction`, inclui URL do recurso criado no header Location.

**Exemplo na aula:**
Resposta do `POST /api/courses` após live coding.

---

## 400 Bad Request

**Explicação curta:**
Dados enviados são inválidos.

**Se perguntarem mais:**
Disparado pela validação do DTO (`[Required]`, `[MaxLength]`).

**Exemplo na aula:**
POST com `"title": ""` no Swagger.

---

## 404 Not Found

**Explicação curta:**
Recurso não encontrado.

**Se perguntarem mais:**
Service retorna null; Controller traduz em 404.

**Exemplo na aula:**
`GET /api/courses/{id-inexistente}`.

---

## Diferença entre Controller e Service

**Explicação curta:**
Controller = HTTP (rotas, status codes). Service = regra de aplicação e persistência.

**Se perguntarem mais:**
Separação de responsabilidades. Facilita testes e manutenção.

**Exemplo na aula:**
Controller chama `_courseService.CreateAsync`. Service usa `_context`.

---

## Por que não receber Entity no Controller?

**Explicação curta:**
Entity é modelo interno. DTO controla exatamente o que entra e sai da API.

**Se perguntarem mais:**
Evita expor campos internos, permite validação na fronteira e desacopla API do banco.

**Exemplo na aula:**
Cliente envia `CreateCourseRequest`, não `Course`.

---

## Por que não usar Repository neste projeto?

**Explicação curta:**
Para manter a aula didática. O DbContext já abstrai persistência o suficiente para iniciantes.

**Se perguntarem mais:**
Neste projeto, optei por não usar Repository para manter a aula mais didática. O foco é Controller, DTO, Service, Dependency Injection e EF Core. O DbContext já oferece uma abstração adequada para persistência em um projeto introdutório. Em projetos maiores, como o TaskForge, uso uma separação mais robusta com arquitetura em camadas e Repository.

**Exemplo na aula:**
"Repository seria uma camada extra — aqui simplificamos de propósito."

---

## Por que SQLite?

**Explicação curta:**
Persistência real sem Docker, servidor externo ou configuração complexa.

**Se perguntarem mais:**
SQLite permite demonstrar persistência real sem depender de Docker, servidor externo ou configuração de banco. Para uma aula curta e introdutória, reduz a fricção e o risco operacional.

**Exemplo na aula:**
`studyflow.db` criado localmente após `dotnet ef database update`.

---

## Possíveis perguntas da banca

### Por que não usar Repository?

Neste projeto, optei por não usar Repository para manter a aula mais didática. O foco é Controller, DTO, Service, Dependency Injection e EF Core. O DbContext já oferece uma abstração adequada para persistência em um projeto introdutório. Em projetos maiores, como o TaskForge, uso uma separação mais robusta com arquitetura em camadas e Repository.

### Por que usar SQLite?

SQLite permite demonstrar persistência real sem depender de Docker, servidor externo ou configuração de banco. Para uma aula curta e introdutória, reduz a fricção e o risco operacional.

### Por que não receber a Entity direto no Controller?

Porque a Entity representa o modelo interno da aplicação. O DTO define o contrato da API e controla exatamente quais dados podem entrar e sair.

### Qual é o papel do Service?

O Service organiza a regra de aplicação. Ele evita que o Controller concentre regra de negócio ou detalhes de persistência.

### O que a injeção de dependência melhora?

Ela reduz acoplamento, facilita testes e permite que o ASP.NET Core forneça automaticamente as implementações configuradas.

### Por que não Clean Architecture?

Clean Architecture é valiosa em projetos grandes, mas adiciona camadas que dificultam uma aula de 20 minutos para iniciantes. Este projeto prioriza clareza.

### Como você garantiria qualidade em produção?

Testes automatizados, validação robusta, logs, tratamento de erros global e autenticação — tópicos para módulos avançados.

---

## Comandos rápidos

```bash
# Iniciar aula (live coding)
git checkout aula-start
cd StudyFlow.Api
.\scripts\reset-db.ps1
dotnet run

# Plano B
git checkout aula-final
cd StudyFlow.Api
dotnet run

# Reset manual do banco
del studyflow.db
dotnet ef database update
```
