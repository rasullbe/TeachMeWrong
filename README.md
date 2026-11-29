# TEACH ME WRONG

> Learn to think. Learn to code. Learn to be right.

An AI-powered programming education platform built around critical thinking.
Instead of memorizing correct answers, learners find mistakes in explanations
and code, fix them, and explain why they are wrong, then prove their skills on
real projects.

## Repository layout

- `src/TeachMeWrong.Api`: ASP.NET Core API, PostgreSQL persistence, auth, curriculum, exercises, AI teacher/examiner, projects, gamification, admin.
- `src/TeachMeWrong.Executor`: separate code execution service with Docker sandbox and explicit opt-in local development runner.
- `src/TeachMeWrong.Api/LearningPath/{pathId}/{locale}.json`: 15 complete curricula (five paths × `ru`/`en`/`uz`).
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

## Learning-path catalog

The catalog is 15 standalone JSON files under
`src/TeachMeWrong.Api/LearningPath/{pathId}/{locale}.json`: five directions ×
three locales. Russian is the source of truth. Every locale keeps identical
topic IDs, module IDs, order, prerequisites, and counts: C# 221/21, Python
291/21, JavaScript 364/23, Java 413/24, Go 380/23 (1,669 topics, 112 modules).

`LearningPathCatalog` loads and validates all files at startup, then serves
`GetAll(locale)`, `FindById(id, locale)`, and `FindTopic(id, order, locale)`.
An explicit `?locale=` wins over `Accept-Language`; unsupported values fall back
to Russian, never silently to English. The database is seeded from the Russian
catalog only, localized names are read from the catalog at request time, and AI
Teacher/Examiner receive the selected locale explicitly on every request. AI
context excludes later topic titles and prompts forbid previews of later topics.

Validation runs in `dotnet test TeachMeWrong.slnx` and in the web build via
`npm run check:curriculum`. Missing files, malformed JSON, duplicate or
reordered IDs, empty titles, or structural drift fail the build. Deployment
must include all 15 JSON files; API startup fails fast if the catalog is
incomplete or inconsistent.

## Local run

```powershell
powershell -ExecutionPolicy Bypass -File D:\Coding\TeachMeWrong\run-local.ps1 -OpenBrowser
```

The script builds both backends, checks frontend types, then starts executor (`5169`), API (`5015`), and web (`5173`). The local API secrets use `Search Path=tmw_dev`, so migrations write to a separate schema and the original `public` schema data stays untouched. Add or change `CodeExecutor:SharedSecret` in both ignored secrets files if execution returns `401`.

## License

Proprietary. All rights reserved. See [LICENSE](LICENSE).
