# Project Rules & Standards (BMG) 🤖⚖️

This file contains the core principles and coding standards for this project. Any AI Agent (Antigravity, Cursor, Claude, etc.) working on this repository MUST follow these rules to ensure consistency across different development environments.

## 🏗️ Architecture Standards
- **Pattern:** Clean Architecture.
- **Backend:** .NET 10 (LTS) Web API. Follow CQRS with MediatR.
- **Frontend:** Next.js 16 (App Router) + React 19. Use Client/Server components appropriately.
- **Database:** PostgreSQL (Neon.tech). All schema changes must be done via EF Core Migrations.
- **State Management:** Use React Context for global auth, local state for UI.
- **Mobile-ready (see `docs/MOBILE.md`):** A native Expo app will consume the same API. Keep the API client-agnostic (Bearer auth everywhere; `X-Client: mobile` gets the refresh token in the body instead of a cookie), never put business rules only in the web UI, and write frontend logic/data transforms as pure TS in `src/lib` (no DOM/Next APIs) so it can move to a shared package.

## 💎 Coding Style
- **Naming:** PascalCase for C# files/classes, camelCase for JS/TS variables, kebab-case for CSS classes.
- **Validation:** Always implement client-side validation (regex/length) before calling API.
- **Security:** NEVER hardcode secrets. Always use `.env` or Environment Variables.
- **Components:** Use TailwindCSS and Lucide-React icons. Follow the existing "Glassmorphism" design system.

## 🔄 Workflow
- **Git:** Always use descriptive commit messages (e.g., `feat:`, `fix:`, `docs:`).
- **Docker:** The backend API runs via `docker-compose`; the database is Neon (remote PostgreSQL).
- **Documentation:** Keep `docs/DOCUMENTATION.md` updated when adding new modules.

## 🛠️ Tech Stack Specifics
- **Backend:** Npgsql for Postgres; request validation via DataAnnotations on DTOs.
- **Frontend:** Axios for API calls, Framer Motion for animations.

---
*By following these rules, we ensure that the project remains maintainable and consistent regardless of which machine or AI agent is performing the development.*

## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

When the user types `/graphify`, use the installed graphify skill or instructions before doing anything else.

Rules:
- When graphify-out/graph.json exists, run `graphify query "<question>"` before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. Read raw files only for lines the graph or an earlier read already located. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. When the answer is under a Markdown heading, `graphify section "<heading>"` prints that section's text, so the .md need not be opened. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- Dirty graphify-out/ files are expected after hooks or incremental updates; dirty graph files are not a reason to skip graphify. Only skip graphify if the task is about stale or incorrect graph output, or the user explicitly says not to use it.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- A committed graphify-out/graph.json is rewritten whole on every build, so a large diff to it in a pull request is expected. Do not flag it as churn or suggest skipping the graph rebuild or its hooks.

# graphify
- **graphify** (`.claude/skills/graphify/SKILL.md`) - any input to knowledge graph. Trigger: `/graphify`
When the user types `/graphify`, use the installed graphify skill or instructions before doing anything else.
