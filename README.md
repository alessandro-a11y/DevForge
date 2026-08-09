# DevForge 🚀

![License](https://img.shields.io/github/license/your-org/DevForge?color=brightgreen) ![Version](https://img.shields.io/github/v/tag/your-org/DevForge?label=version&color=blue) ![Build Status](https://img.shields.io/github/actions/workflow/status/your-org/DevForge/.github/workflows/ci.yml?branch=main&label=CI&logo=github) ![Docker Pulls](https://img.shields.io/docker/pulls/your-org/devforge?label=Docker%20Pulls&logo=docker) ![.NET](https://img.shields.io/badge/.NET-8.0-blue?logo=dotnet) ![Platform](https://img.shields.io/badge/Platform-Windows%20|%20Linux%20|%20macOS-lightgrey)

---  

## 📖 Visão de Negócio  

**DevForge** é uma plataforma **end‑to‑end** para gerenciamento inteligente de aprendizado e performance profissional. Ela permite que organizações e profissionais:

* **Definam regras de negócio** (achievements, métricas, notificações) por meio de uma linguagem de expressão declarativa.
* **Coletem e avaliem fatos** (estudos, projetos, habilidades) em tempo real.
* **Automatizem fluxos de recompensa** (badges, scores, alerts) sem código adicional.

A solução combina **Clean Architecture**, **CQRS** e **Event‑Driven** para garantir alta escalabilidade, rastreabilidade completa e facilidade de manutenção.

---  

## 🏗️ Diagrama de Arquitetura  

```mermaid
graph TD
    subgraph API
        A[DevForge.Api] --> B[Controllers]
        B --> C[Jwt Auth]
    end

    subgraph Application
        D[DevForge.Application] --> E[Commands & Queries]
        E --> F[MediatR]
        F --> G[Behaviors (Validation, Logging, Transaction)]
    end

    subgraph Domain
        H[DevForge.Domain] --> I[Aggregates]
        I --> J[Domain Events]
        H --> K[FactSystem (FactRegistry, FactTemplate)]
    end

    subgraph SharedKernel
        L[DevForge.SharedKernel] --> M[Result<T>, Guard, Specification, ExpressionEngine]
    end

    subgraph Infrastructure
        N[DevForge.Infrastructure] --> O[EF Core / PostgreSQL]
        N --> P[Repositories (in‑memory ↔ PostgreSQL)]
        N --> Q[Outbox & Event Bus]
    end

    subgraph RuleEngine
        R[DevForge.RuleEngine] --> S[RuleCatalog]
        S --> T[Pipeline (Filter → FactCollector → Evaluator → Consequence)]
    end

    subgraph Tests
        U[DevForge.Tests] --> V[Unit Tests]
        U --> W[ArchitectureTests (NetArchTest)]
        U --> X[Integration Tests (Testcontainers)]
    end

    A --> D
    D --> H
    H --> R
    R --> N
    N --> O
    O --> A
```

---  

## ⚙️ Guia de Instalação & Deploy  

### Pré‑requisitos  

| Ferramenta | Versão mínima |
|------------|----------------|
| **Git** | 2.40+ |
| **Docker Desktop** | 24.0+ |
| **.NET SDK** | 8.0 |
| **Node (opcional – Swagger UI)** | 20.x |
| **WSL (Windows)** | Ubuntu 22.04 (para scripts de build) |

### Passo a passo  

1. **Clonar o repositório**  
   ```bash
   git clone https://github.com/<YOUR_ORG>/DevForge.git
   cd DevForge
   ```

2. **Restaurar dependências**  
   ```bash
   dotnet restore
   ```

3. **Compilar a solução**  
   ```bash
   dotnet build -c Release
   ```

4. **Criar variáveis de ambiente** *(exemplo)*
   ```bash
   export ConnectionStrings__Postgres="Host=localhost;Port=5432;Database=devforge;Username=dev;Password=secret"
   export JwtSettings__Key="YourSuperSecretKey"
   ```

5. **Iniciar os serviços com Docker Compose**  
   ```bash
   docker compose -f docker/docker-compose.yml up -d
   ```

6. **Aplicar migrações**  
   ```bash
   dotnet ef database update --project src/DevForge.Infrastructure
   ```

7. **Executar a API**  
   ```bash
   dotnet run --project src/DevForge.Api
   ```

8. **Acessar o Swagger**  
   <http://localhost:5000/swagger>

### Deploy em Produção  

| Ambiente | Estratégia |
|----------|------------|
| **Docker Swarm / Kubernetes** | Use o `Dockerfile` em `src/DevForge.Api` + `helm` chart (disponível em `charts/devforge`) |
| **CI/CD** | GitHub Actions (`.github/workflows/ci.yml`) executa build, testes, análise estática e publica a imagem Docker no GitHub Container Registry |
| **Observability** | OpenTelemetry + Jaeger (docker‑compose já inclui `jaeger`) |
| **Escalabilidade** | Horizontal pod autoscaling baseado em métricas de CPU/Memory |

---  

## 🧪 Estratégia de Testes & Boas Práticas  

| Tipo | Ferramenta | Cobertura |
|------|------------|-----------|
| **Unit Tests** | xUnit, Moq | 80 %+ |
| **Arquitetura** | NetArchTest | Validação de dependências entre `Api → Application → Domain → Infrastructure` |
| **Integração** | Testcontainers (PostgreSQL) | Verifica pipeline completa do Rule Engine |
| **Static Analysis** | SonarQube, Roslyn Analyzers | Qualidade de código |
| **Code Coverage** | coverlet + ReportGenerator | Relatório em `coverage/` |

**Práticas adotadas**  

* **Clean Architecture** – camadas bem definidas, dependência unidirecional.  
* **Domain‑Driven Design** – Aggregates, Value Objects, Domain Events.  
* **ADR (Architecture Decision Records)** – todas as decisões críticas documentadas (`docs/adr/`).  
* **CQRS + Mediatr** – separação clara de comandos e consultas.  
* **Idempotência** – garantida nas escrituras de `UserAchievement`, `ScoreSnapshot` e `Notification`.  
* **Versionamento de regras** – cada `Rule`/`Metric` possui `Version` e `Key`.  
* **Eventual Consistency** – Outbox pattern para entrega confiável de eventos.  

---  

## 🤝 Contribuindo  

1. **Fork** o repositório e crie um branch `feature/<nome>`  
2. **Siga** o padrão de commits Conventional Commits  
3. **Rode** todos os testes (`dotnet test`) antes de abrir o Pull Request  
4. **Atualize** a documentação (`docs/`) e o **Changelog** (`CHANGELOG.md`)  

Consulte `CONTRIBUTING.md` para detalhes sobre linting, versionamento semântico e revisões de código.

---  

## 📜 Licença  

Distribuído sob a licença **MIT**. Veja o arquivo `LICENSE` para mais detalhes.

---  

*Construído com paixão, pensado para performance e preparado para o futuro.*
