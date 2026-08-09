# DevForge 🚀

![.NET](https://img.shields.io/badge/.NET-10.0-blue?logo=dotnet)
![Build Status](https://img.shields.io/github/actions/workflow/status/alessandro-a11y/DevForge/ci.yml?branch=main&label=CI&logo=github)
![License](https://img.shields.io/github/license/alessandro-a11y/DevForge?color=brightgreen)
![Status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow)

> ⚠️ **Projeto em desenvolvimento ativo.** Este README reflete o estado real do código a cada momento — nada aqui descreve funcionalidade planejada como se já existisse. Veja o [roadmap completo](docs/sprints/SPRINTS.md) para o que está pronto e o que vem a seguir.

---

## 📖 O que é o DevForge

**DevForge** é uma API backend-only, open source, que modela a evolução técnica e profissional de um desenvolvedor como **fatos e regras**, não como tarefas. Registros de estudo, projetos e certificados alimentam um motor de regras que decide sozinho: libera conquistas, recalcula scores, gera notificações — tudo baseado em `Rule`s e `Metric`s configuráveis via API, sem precisar de deploy pra mudar uma regra de negócio.

Sem frontend. Toda a superfície de uso é a API, consumida via Swagger/Postman/Insomnia.

📚 Documentação completa:
- [`docs/specs/SPEC.md`](docs/specs/SPEC.md) — produto, domínio, regras de negócio
- [`docs/specs/RULE_ENGINE.md`](docs/specs/RULE_ENGINE.md) — ciclo de vida do motor de regras
- [`docs/specs/EXPRESSION_LANGUAGE.md`](docs/specs/EXPRESSION_LANGUAGE.md) — gramática da linguagem de expressão
- [`docs/sprints/SPRINTS.md`](docs/sprints/SPRINTS.md) — roadmap de desenvolvimento, sprint por sprint

---

## ✅ Status atual — Sprint 0 (Foundation)

| Item | Status |
|---|---|
| Solution + 5 projetos (Clean Architecture) | ✅ |
| Testes de arquitetura (NetArchTest) protegendo as camadas | ✅ |
| Docker (API + PostgreSQL) | ✅ |
| Swagger UI | ✅ |
| Health Check (`/health`) | ✅ |
| Versionamento de API (`/api/v1/...`) | ✅ |
| Serilog estruturado | ✅ |
| CI (GitHub Actions: build + testes) | ✅ |
| Domínio, Rule Engine, Expression Language, endpoints reais | 🔜 Sprints 1–9 |

Nenhum endpoint de negócio existe ainda — o Swagger sobe vazio de propósito. O que está pronto é a fundação técnica.

---

## 🏗️ Arquitetura

Clean Architecture com 5 projetos, dependência estritamente unidirecional (validada em CI a cada push):

```
DevForge.Api            → controllers, versionamento, Swagger
DevForge.Application     → casos de uso (CQRS/MediatR), orquestração do Rule/Metric Engine
DevForge.Domain          → Rule, Metric, Achievement, StudySession, Project, etc.
DevForge.Infrastructure  → EF Core, PostgreSQL, repositórios
DevForge.SharedKernel    → Entity, AggregateRoot, ValueObject, Result<T>, ExpressionContext
```

`Domain` não referencia `Application`/`Infrastructure`/`Api`. `Application` não referencia `Infrastructure`/`Api`. Essas regras são testadas em `tests/DevForge.ArchitectureTests`, não são só convenção.

O motor de regras (`Rule`/`Metric` como dado, interpretados por uma linguagem de expressão estilo NCalc) é o diferencial arquitetural do projeto — detalhes completos em [`RULE_ENGINE.md`](docs/specs/RULE_ENGINE.md) e [`EXPRESSION_LANGUAGE.md`](docs/specs/EXPRESSION_LANGUAGE.md).

---

## ⚙️ Rodando localmente

### Pré-requisitos
- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (com WSL2 no Windows)

### Opção A — via Docker Compose (API + Postgres, tudo em container)

```bash
git clone https://github.com/alessandro-a11y/DevForge.git
cd DevForge
docker compose -f docker/docker-compose.yml up -d --build
```
API disponível em `http://localhost:5000`, Swagger em `http://localhost:5000/swagger`.

### Opção B — API local + Postgres em container

Sobe só o banco:
```bash
docker compose -f docker/docker-compose.yml up -d postgres
```

Configura a connection string via [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) (nunca commitada):
```bash
cd src/DevForge.Api
dotnet user-secrets set "ConnectionStrings:DevForge" "Host=localhost;Port=5432;Database=devforge;Username=devforge;Password=devforge"
```

Roda a API:
```bash
dotnet run
```
API disponível na porta que aparecer no console (ex.: `http://localhost:5272`), Swagger em `/swagger`.

### Verificando que subiu

```bash
curl http://localhost:5272/health   # ou :5000 se via Docker
```
Deve responder `Healthy`.

### Rodando os testes

```bash
dotnet test
```

---

## 🗺️ Roadmap

O projeto é construído deliberadamente **motor primeiro, CRUD depois** — a linguagem de expressão e o pipeline do Rule Engine nascem antes de qualquer entidade de domínio "comum" (User, Study, Project), porque são eles o diferencial técnico do projeto. Ordem completa e justificativa de cada sprint em [`docs/sprints/SPRINTS.md`](docs/sprints/SPRINTS.md).

| Sprint | Entregável |
|---|---|
| 0 | Foundation ✅ |
| 1 | Shared Kernel |
| 2 | Expression Language (Lexer/Parser/AST) |
| 3 | Expression Evaluator |
| 4 | Domain Foundation (Rule, Metric, Achievement) |
| 4.5 | Fact System |
| 5 | Rule Engine |
| 6 | Core Domain (Study, Project, Skill...) |
| 7 | Persistence |
| 8 | Application (CQRS) |
| 9 | API |

---

## 🤝 Contribuindo

Projeto aberto a contribuições. Antes de abrir um PR:
1. Rode `dotnet test` — testes de arquitetura incluídos, um PR que quebra a direção de dependência entre camadas não passa.
2. Siga [Conventional Commits](https://www.conventionalcommits.org/) nas mensagens.
3. Se a mudança envolve uma decisão arquitetural relevante, documente em `docs/adr/`.

Guia de contribuição detalhado ainda será escrito (`CONTRIBUTING.md`) — por enquanto, abra uma issue antes de PRs grandes pra alinhar escopo.

---

## 📜 Licença

*A definir.* Projeto pensado para ser open source; a licença específica (MIT, Apache 2.0, etc.) será escolhida e adicionada em breve.
