# TEACH ME WRONG

> Learn to think. Learn to code. Learn to be right.

An AI-powered programming education platform built around critical thinking.
Instead of memorizing correct answers, learners find mistakes in explanations
and code, fix them, and explain why they are wrong, then prove their skills on
real projects.

## Repository layout

- `src/TeachMeWrong.Api`: ASP.NET Core API, PostgreSQL persistence, auth, curriculum, exercises, AI teacher/examiner, projects, gamification, admin.
- `src/TeachMeWrong.Executor`: separate code execution service with Docker sandbox and explicit opt-in local development runner.
- `tests/TeachMeWrong.Executor.Tests`: execution runner tests.
- `docs/CODE_EXECUTION.md`: execution architecture, modes, limits, verification, and external dependencies.

The web client is a separate repository: `D:\Coding\TeachMeWrong.Web`.

Generated files (`bin/`, `obj/`, `.vs/`) and local `appsettings.Secrets.json` files stay local and are gitignored.

## Core idea

- Curated curriculum. Topics, order, prerequisites, and mastery criteria are defined by people. AI works inside the curriculum and never changes it.
- AI Teacher. Generates learning material for the current topic, adapted to completed work, following strict prompt rules.
- Teach Me Wrong challenges. Statements and code with deliberate mistakes. The learner finds the error and explains it.
- AI Examiner. A separate AI evaluates answers against criteria and returns structured feedback.
- Project review. Practical projects pass automated checks and AI review before any verdict or credit is awarded.
- Isolated execution. Learner code runs outside the API process. Every execution is persisted and tied to the authenticated user.

See [docs/CODE_EXECUTION.md](docs/CODE_EXECUTION.md) before enabling execution locally or in production.

## Local run

```powershell
powershell -ExecutionPolicy Bypass -File D:\Coding\TeachMeWrong\run-local.ps1 -OpenBrowser
```

The script builds both backends, checks frontend types, then starts executor (`5169`), API (`5015`), and web (`5173`). The local API secrets use `Search Path=tmw_dev`, so migrations write to a separate schema and the original `public` schema data stays untouched. Add or change `CodeExecutor:SharedSecret` in both ignored secrets files if execution returns `401`.

## License

Proprietary. All rights reserved. See [LICENSE](LICENSE).
