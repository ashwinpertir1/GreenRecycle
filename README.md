# GreenCycle

Doorstep recycling with planned routes, a points ledger and fraud checks.

> Galgotias University · .NET Full Stack capstone · Build, Understand, Defend

## Contents

- [The problem](#the-problem)
- [What you will build](#what-you-will-build)
- [Why not just ask a chatbot?](#why-not-just-ask-a-chatbot)
- [AI in this project](#ai-in-this-project)
- [Tech stack](#tech-stack)
- [Quick start](#quick-start)
- [Solution structure](#solution-structure)
- [Your pod's variant](#your-pods-variant)
- [Explore ideas](#explore-ideas)
- [Documents](#documents)
- [Course coverage](#course-coverage)

---

## The problem

- Households in Indian cities have no easy way to recycle paper, plastic and e-waste.
- Collectors drive unplanned routes.
- Recyclers get no steady supply.
- GreenCycle books doorstep pickups, plans routes and pays households in reward points.

## What you will build

- **Pickup booking:** Households book a pickup in a time window. No collector gets more stops than they can handle.
- **Plain-language item entry:** "old Nokia phone, two chargers, newspapers" fills the categories and a points estimate.
- **Weighing and points:** Collectors weigh items at the door. Points go into a ledger that you can audit.
- **Route planning:** Each collector gets a planned route for the day.
- **Fraud checks:** A trained model flags weighings far above a household's usual amount. It shows the reason.
- **Recycler dashboard:** Forecast volumes by category and zone for the coming weeks.

## Why not just ask a chatbot?

- A chatbot cannot hold a pickup slot or plan a route with twenty stops.
- A chatbot cannot keep a ledger that balances to the last point.
- In GreenCycle, the database enforces the ledger rules.
- A solver plans the routes. Trained models classify and forecast.
- The LLM only helps households describe and prepare their items.

---

## AI in this project

| Feature | Approach | Why this approach |
|---|---|---|
| Item to category | Trained: ML.NET text classification | Short item names map well to categories |
| Pickup volume forecast | Trained: ML.NET time-series (SSA) per zone | Recyclers and collectors plan on it |
| Suspicious weighing | Trained: ML.NET anomaly detection per household | Catches inflated weights without blocking honest users |
| Route planning | Google OR-Tools solver (not machine learning) | Routes with capacity and time windows are a classic algorithm problem |
| Recycling helper | AI call: LLM answers from the project's category guide | LLMs explain steps in plain words |

- The LLM provider is a setting: Ollama (local and free), Azure OpenAI, OpenAI or a fake client.
- Tests and CI use the fake client. They need no key.
- Numbers come from the database or a trained model. The LLM never makes up a number.
- `AI_GUIDE.md` explains the models, the LLM calls and the AI-native UX rules.

## Tech stack

| Layer | Tools |
|---|---|
| Backend API | ASP.NET Core Web API on .NET 10 (LTS), controllers, Razor admin pages |
| Data | SQL Server 2022, EF Core, migrations, views, stored procedures |
| Validation and errors | FluentValidation, ProblemDetails, global exception middleware |
| Auth | JWT access tokens, refresh tokens, role and resource policies |
| Logging | Serilog with correlation ids |
| Messaging | RabbitMQ |
| Gateway | YARP reverse proxy |
| Machine learning | ML.NET, Microsoft.Extensions.ML |
| LLM | Microsoft.Extensions.AI (`IChatClient`) |
| Routing | Google OR-Tools for .NET |
| Frontend | Angular 22, TypeScript, RxJS, signals, Bootstrap 5 |
| Tests | xUnit, Moq, WebApplicationFactory, Testcontainers, Jasmine, Karma |
| Quality | dotnet format, SonarCloud or SonarQube, coverlet |
| DevOps | Docker, Docker Compose, GitHub Actions, GHCR, Kubernetes (kind or minikube) |
| Cloud (design only) | Azure |

---

## Quick start

```bash
git clone https://github.com/gu-code-dev/greencycle-pod-a.git
cd greencycle-pod-a
cp .env.example .env                    # set local passwords

docker compose --profile infra up -d    # SQL Server, RabbitMQ, Ollama
dotnet build
dotnet test

cd web/greencycle-web
npm ci
npx ng serve                            # http://localhost:4200
```

- The repo starts as a scaffold.
- Every project exists, builds and passes its first tests.
- The issues add the features, one milestone at a time.
- The Compose `full` profile works after you add the Dockerfiles.
- `DEVELOPMENT_GUIDE.md` has the full setup.

## Solution structure

```
GreenCycle.sln
src/
  GreenCycle.Domain/            entities, value objects, rules, events
  GreenCycle.Application/       services, DTOs, validators, interfaces
  GreenCycle.Infrastructure/    EF Core, repositories, RabbitMQ, ML and LLM clients
  GreenCycle.Api/               controllers, middleware, auth, Razor admin pages
  GreenCycle.RewardsService/rewards ledger service (reads events, writes points)
  GreenCycle.Gateway/           YARP gateway
  GreenCycle.ML/                model input and output classes
  GreenCycle.ML.Trainer/        console app that trains and checks models
tools/GreenCycle.DataGen/       data importer and generator
tests/
  GreenCycle.UnitTests/
  GreenCycle.IntegrationTests/
web/greencycle-web/          Angular app
models/                  trained model files
data/                    sample data
deploy/k8s/              Kubernetes manifests
docs/                    plans, reviews and logs
```

---

## Your pod's variant

- This repository belongs to **Pod A**.
- Your variant: **Society bulk drives**. Society-wide collection drives with a building leaderboard and a shared bonus.
- The other pod builds **Recycler marketplace** in its own repository.
- Both pods build the same core issues.

## Explore ideas

- **When:** Start only after faculty accept M6.
- **How many:** Pick at most two.

### Ideas

- Classify waste photos with a local ONNX model.
- Estimate the carbon saved per category, with sources.
- Build an offline collector app as a PWA.
- Add society leaderboards with fair-play rules.

## Documents

| File | Use it for |
|---|---|
| `MILESTONES.md` | Key output, acceptance criteria and defense questions for each milestone |
| `POD_GUIDE.md` | Roles, ways of working, timeline and Q&A rules |
| `ISSUES_TRACKER.md` | All issues at a glance |
| `GITHUB_ISSUES.md` | Full text of each issue |
| `AI_GUIDE.md` | Trained models, LLM calls and AI-native UX rules |
| `CONTRIBUTING.md` | Branches, commits, PRs and coding rules |
| `DEVELOPMENT_GUIDE.md` | Setup and daily workflow |

## Course coverage

| Course modules | Where you use them |
|---|---|
| 1 to 2: C#, modern .NET | M1 domain model, data generator, async, LINQ, configuration |
| 3 to 4: Git, tooling | M1 branches, PR flow, CI, debugging exercises |
| 5: SQL | M2 schema, constraints, views, procedures, transactions, indexes |
| 6: ASP.NET Core, EF Core | M3 REST API, DTOs, versioning, concurrency, Razor admin |
| 7, 9, 10: Security, logging, SOLID | M4 JWT, policies, Serilog, patterns |
| 8: Testing | M4 onward, coverage gate in CI |
| 11 to 15: HTML, CSS, JS, TS, Angular | M6 Angular app and tests |
| 16 to 17: Integration, microservices | M7 end-to-end flow, RewardsService, gateway |
| 18: Docker, CI/CD, Kubernetes | M1 Compose and CI, M8 images, CD and Kubernetes |
| 19: Cloud | M8 cloud plan and cost |
| 20: OWASP | M4 and M8 security review, including the LLM Top 10 |
| 21: AI | M5 model training, M7 LLM features and AI-native UX |
| 22: Agile | Board, standups, PR reviews and retros |
