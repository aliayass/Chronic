# Graph Report - problem  (2026-12-04)

## Corpus Check
- 247 files · ~63,324 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 4, .example 1, .toml 1)

## Summary
- 1889 nodes · 4935 edges · 94 communities (75 shown, 19 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 415 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `5bda215c`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- package.json
- IRequest
- CI Workflow Pipeline
- Dashboard UI & React Libs
- utils.ts
- Guid
- Chronic.Application.DTOs.Dictionary
- .NET Solution Projects
- NoteDto
- Projects/Tasks Controllers
- ProjectDto
- Landing Redesign Prompt
- DependencyInjection.AddPersistenceServices
- JournalDto
- Task
- AI Chat Sidebar
- api
- README Setup Guide
- AIDtos.cs
- Neon Postgres Skill
- AuthController.cs
- JournalsController.cs
- DictionaryController.Update
- Dashboard Page Actions
- Button
- AuthResult
- ApplicationDbContext
- Chronic.Application.Interfaces.Auth
- Dashboard Charts Query
- AI Note Commands
- Auth Commands & Handlers
- List
- Chronic - Teknik Dökümantasyon 📚
- TypeScript Config
- TasksController
- TaskRepository
- TaskItem
- Guid
- notes/page.tsx
- Journal
- Launch Settings
- tasks/page.tsx
- Project
- AIService
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- ResetPasswordCommand
- BaseEntity
- ProjectsController.Update
- Neon Branching
- Glassmorphism Design System
- Security Policy
- 🛠️ Kurulum
- Chronic.Persistence.Contexts
- Chronic.Domain.Common
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- Note
- AGENTS.md Sections
- AuthController
- Chronic.Application.DTOs.Notes
- updates
- NoteChatCommandHandler.Handle
- journal/page.tsx
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- ForgotPasswordCommand
- Frontend README
- ExtractJournalTagsCommand
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- IRequest
- AIServiceException
- SuggestTagsCommand
- LogoutCommand
- IActionResult
- ProducesResponseType
- Mobil Uygulama Stratejisi
- RefreshToken
- NotesController
- Persistence/DependencyInjection.cs
- DependencyInjection.AddInfrastructureServices
- ExceptionMiddleware
- TurkishMetadataProvider
- CurrentUserDto
- AuthDtos.cs
- Frontend Stack (Next.js 16, React 19, Tailwind 4)

## God Nodes (most connected - your core abstractions)
1. `ChronicApiFactory` - 41 edges
2. `cn()` - 39 edges
3. `TaskDto` - 36 edges
4. `react` - 33 edges
5. `ApplicationDbContext` - 31 edges
6. `SessionTests` - 31 edges
7. `lucide-react` - 30 edges
8. `NoteDto` - 28 edges
9. `Chronic.Application.DTOs.Projects` - 27 edges
10. `AuthService` - 25 edges

## Surprising Connections (you probably didn't know these)
- `2. Backend'in şimdiden uyduğu kurallar` --references--> `BaseEntity`  [INFERRED]
  docs/MOBILE.md → Backend/src/Core/Domain/Common/BaseEntity.cs
- `2. Yeni migration oluşturma` --references--> `ApplicationDbContext`  [INFERRED]
  docs/MIGRATIONS.md → Backend/src/Infrastructure/Persistence/Contexts/ApplicationDbContext.cs
- `1. Kararlar` --references--> `parseJournalContent()`  [INFERRED]
  docs/MOBILE.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 1 — Teknik temel` --references--> `parseJournalContent()`  [INFERRED]
  docs/ROADMAP.md → frontend/src/components/journal/JournalEditor.tsx
- `A. Core (Çekirdek)` --references--> `BaseEntity`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Domain/Common/BaseEntity.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (94 total, 19 thin omitted)

### Community 0 - "package.json"
Cohesion: 0.03
Nodes (78): eslintConfig, dependencies, axios@^1.20.0, class-variance-authority@^0.7.1, framer-motion@^14.14.0, geist@^1.9.2, lucide-react@^1.14.0, marked@^18.0.3 (+70 more)

### Community 1 - "IRequest"
Cohesion: 0.21
Nodes (7): AIResponseDto, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExplainCodeCommand, ExplainCodeCommandHandler, SummarizeCommand, SummarizeCommandHandler

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.12
Nodes (26): nextConfig, securityHeaders, CTASection(), Home(), HowItWorks(), metadata, sections, features (+18 more)

### Community 4 - "utils.ts"
Cohesion: 0.13
Nodes (15): clsx@^2.1.1, DragHandleMenu(), MenuItem(), ITEMS, SlashCommand, Divider(), MenuBtn(), RichTextEditor (+7 more)

### Community 5 - "Guid"
Cohesion: 0.15
Nodes (10): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler, UpdateTaskStatusCommand, UpdateTaskStatusCommandHandler, GetTasksByProjectQuery (+2 more)

### Community 6 - "Chronic.Application.DTOs.Dictionary"
Cohesion: 0.12
Nodes (8): CreateDictionaryTermDto, UpdateDictionaryTermDto, Chronic.Application.Features.Dictionary.Queries.GetAll, Chronic.Application.Features.Dictionary.Commands.Update, Chronic.Application.Features.Dictionary.Commands.Create, Chronic.Application.Interfaces.Dictionary, Chronic.Application.DTOs.Dictionary, Chronic.Application.Features.Dictionary.Commands.Delete

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "NoteDto"
Cohesion: 0.13
Nodes (10): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler, INoteRepository (+2 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.12
Nodes (12): Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Features.Tasks.Commands.Delete, Chronic.Application.Interfaces.Projects, Chronic.Application.Features.Tasks.Commands.Create (+4 more)

### Community 10 - "ProjectDto"
Cohesion: 0.16
Nodes (9): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler, IProjectRepository (+1 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "DependencyInjection.AddPersistenceServices"
Cohesion: 0.12
Nodes (10): DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, DeleteDictionaryTermCommand, DeleteDictionaryTermCommandHandler, UpdateDictionaryTermCommand, UpdateDictionaryTermCommandHandler, IDictionaryRepository (+2 more)

### Community 13 - "JournalDto"
Cohesion: 0.14
Nodes (12): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery, GetAllJournalsQueryHandler, GetJournalByIdQuery (+4 more)

### Community 14 - "Task"
Cohesion: 0.08
Nodes (19): AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, OwnershipFixture, Anonymous (+11 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.07
Nodes (42): RFC-7807, @tiptap/react@^3.35.1, Note, NoteEditPage(), handleSuggestTags(), parseContent(), AIChatSidebar(), applyProposal() (+34 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.13
Nodes (16): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, Backend, Chronic, Dashboard Module (Recharts activity charts), Frontend, Journal Module (mood entries), Notes Module (TipTap editor) (+8 more)

### Community 18 - "AIDtos.cs"
Cohesion: 0.13
Nodes (9): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AIExtractJournalTagsRequestDto, AISuggestTagsRequestDto, AISummarizeRequestDto, DailyRecapDto, DailyRecapItem, GetDailyRecapQuery (+1 more)

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 20 - "AuthController.cs"
Cohesion: 0.17
Nodes (6): ProblemTitles, RateLimitPolicies, Chronic.Application.Common, Chronic.WebAPI.Controllers, Chronic.WebAPI.Validation, Chronic.WebAPI.Middleware

### Community 21 - "JournalsController.cs"
Cohesion: 0.16
Nodes (7): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Interfaces.Journals, Chronic.Application.Features.Journals.Queries.GetById, Chronic.Application.Features.Journals.Commands.Create

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.08
Nodes (27): date-fns@^4.1.0, CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal() (+19 more)

### Community 24 - "Button"
Cohesion: 0.09
Nodes (30): EditJournalPage(), JournalEntry, NewJournalPage(), NewNotePage(), handleSuggestTags(), ForgotPasswordPage(), LoginPage(), handleLogin() (+22 more)

### Community 25 - "AuthResult"
Cohesion: 0.17
Nodes (10): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand, RegisterCommandHandler (+2 more)

### Community 26 - "ApplicationDbContext"
Cohesion: 0.20
Nodes (8): DictionaryTerm, Category, Definition, Term, UserId, ApplicationDbContext, DictionaryTerms, RefreshTokens

### Community 27 - "Chronic.Application.Interfaces.Auth"
Cohesion: 0.20
Nodes (4): Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.Features.Auth.Commands.Logout, Chronic.Application.Interfaces.Auth

### Community 28 - "Dashboard Charts Query"
Cohesion: 0.19
Nodes (8): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 29 - "AI Note Commands"
Cohesion: 0.13
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.24
Nodes (4): Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.DTOs.Auth

### Community 31 - "List"
Cohesion: 0.24
Nodes (6): GetAllDictionaryTermsQuery, GetAllDictionaryTermsQueryHandler, GetAllNotesQuery, GetAllNotesQueryHandler, GetAllTasksByUserQuery, GetAllTasksByUserQueryHandler

### Community 32 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.07
Nodes (25): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+17 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 35 - "TaskRepository"
Cohesion: 0.42
Nodes (3): TaskRepository, TaskRepositoryTests, TestDbContextFactory

### Community 36 - "TaskItem"
Cohesion: 0.22
Nodes (9): TaskItem, Description, DueDate, Priority, Project, ProjectId, Status, Title (+1 more)

### Community 37 - "Guid"
Cohesion: 0.23
Nodes (3): CreateTaskDto, UpdateTaskDto, UpdateTaskCommand

### Community 38 - "notes/page.tsx"
Cohesion: 0.13
Nodes (18): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DictionaryTerm, DashboardInner(), DashboardLayout(), isMobileViewport() (+10 more)

### Community 39 - "Journal"
Cohesion: 0.29
Nodes (7): Journal, Content, Mood, Tags, Title, UserId, Journals

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "tasks/page.tsx"
Cohesion: 0.12
Nodes (11): @dnd-kit/core@^6.3.1, COLUMNS, KanbanColumn(), PRIORITY_CONFIG, Project, Task, TaskCard(), TaskPriority (+3 more)

### Community 42 - "Project"
Cohesion: 0.29
Nodes (6): Project, Description, Name, Tasks, UserId, Projects

### Community 44 - "session.ts"
Cohesion: 0.10
Nodes (42): AuthContext, AuthContextType, AuthMessage, AuthProvider(), openAuthChannel(), Probe(), renderAuth(), router (+34 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (13): Connection Pooling (PgBouncer), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), IP Allow Lists, Logical Replication (+5 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.17
Nodes (10): POST /api/AI/chat, API Modules (Auth, Dashboard, Projects, Tasks, Notes, AI), Presentation Layer (WebAPI Controllers), AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist (+2 more)

### Community 48 - "BaseEntity"
Cohesion: 0.33
Nodes (5): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt

### Community 49 - "ProjectsController.Update"
Cohesion: 0.17
Nodes (3): CreateProjectDto, UpdateProjectDto, ProjectsController

### Community 50 - "Neon Branching"
Cohesion: 0.50
Nodes (3): Instant Restore / Time Travel, Neon Admin API (REST, TypeScript SDK, Python SDK), Neon CLI (neonctl)

### Community 51 - "Glassmorphism Design System"
Cohesion: 0.11
Nodes (18): Glassmorphism Design System, Redesign Color Palette (electric purple + mint), Framer Motion Patterns, Glassmorphism Spec, Landing Page Redesign (hero, bento, pricing), Micro-interactions, Chronic Premium Redesign Prompt, Typography (Instrument Serif, Geist, JetBrains Mono) (+10 more)

### Community 52 - "Security Policy"
Cohesion: 0.15
Nodes (8): AuthContext (Frontend), Frontend App Router Structure, JWT Auth, JWT Auth + Password Reset (Resend), Dependabot, gitleaks CI Secret Scanning, Leaked Secret Response Procedure, Security Policy

### Community 53 - "🛠️ Kurulum"
Cohesion: 0.40
Nodes (5): 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, 🛠️ Kurulum, Ön Gereksinimler

### Community 54 - "Chronic.Persistence.Contexts"
Cohesion: 0.08
Nodes (14): InitialCreate, AddPriorityDueDateAndNoteMeta, AddJournalTags, AddBlogPublishingAndSlug, AddRefreshTokens, AddDictionaryTermOwner, RemoveBlogAndTags, ApplicationDbContextModelSnapshot (+6 more)

### Community 56 - "AuthService"
Cohesion: 0.15
Nodes (5): ApplicationUser, FirstName, LastName, ProfilePictureUrl, AuthService

### Community 57 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.20
Nodes (4): AccessTokenResult, IJwtService, JwtService, JwtServiceTests

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 60 - "Note"
Cohesion: 0.22
Nodes (9): Note, Category, Content, IsPinned, ParentId, Tags, Title, UserId (+1 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 62 - "AuthController"
Cohesion: 0.19
Nodes (3): AuthResponseDto, RefreshTokenRequestDto, AuthController

### Community 63 - "Chronic.Application.DTOs.Notes"
Cohesion: 0.15
Nodes (8): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Dashboard.Queries, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update, Chronic.Application.DTOs.Notes

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 66 - "NoteChatCommandHandler.Handle"
Cohesion: 0.24
Nodes (4): AIChatTurnDto, AINoteChatRequestDto, NoteChatCommand, NoteChatCommandHandler

### Community 67 - "journal/page.tsx"
Cohesion: 0.08
Nodes (21): getMoodEmoji(), getMoodLabel(), getPreviewText(), JournalEntry, JournalPage(), MOODS, FILTER_CHIPS, FILTER_LABELS (+13 more)

### Community 69 - "Next.js Starter Icons"
Cohesion: 0.47
Nodes (6): File/Document Icon (file.svg), Globe Icon (globe.svg), Next.js Wordmark Logo (next.svg), Next.js Starter Template Assets, Vercel Triangle Logo (vercel.svg), Browser Window Icon (window.svg)

### Community 70 - "npm Scripts"
Cohesion: 0.25
Nodes (8): scripts, build, dev, lint, start, test, test:coverage, test:watch

### Community 71 - "Hero Image Concept"
Cohesion: 0.70
Nodes (5): Hero Image (hero.png), Aether-7 Drone Project - Fuselage Assembly (depicted), Dark Neon Blue-Violet Color Palette, Holographic Translucent UI Panels, System Diagnostics Dashboard Panels (depicted)

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 80 - "IRequest"
Cohesion: 0.10
Nodes (12): DashboardSummaryDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler, DeleteJournalCommand, DeleteJournalCommandHandler, DeleteNoteCommand, DeleteNoteCommandHandler, DeleteProjectCommand (+4 more)

### Community 88 - "ProducesResponseType"
Cohesion: 0.16
Nodes (3): CreateJournalDto, DashboardController, JournalsController

### Community 89 - "Mobil Uygulama Stratejisi"
Cohesion: 0.14
Nodes (13): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 3. Mobil öncesi yapılacak backend işleri, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi, Chronic — Yol Haritası, Faz 0 — Düzen (+5 more)

### Community 90 - "RefreshToken"
Cohesion: 0.14
Nodes (13): RefreshToken, ClientType, CreatedAt, ExpiresAt, FamilyId, Id, ReplacedByTokenHash, RevokedAt (+5 more)

### Community 93 - "NotesController"
Cohesion: 0.21
Nodes (3): CreateNoteDto, UpdateNoteDto, NotesController

### Community 94 - "Persistence/DependencyInjection.cs"
Cohesion: 0.11
Nodes (9): RefreshTokenRevokeReasons, Chronic.Application, Chronic.IntegrationTests, Chronic.Infrastructure, Chronic.Persistence, Chronic.Persistence.Identity, Chronic.Persistence.Services, Chronic.Infrastructure.Services (+1 more)

### Community 96 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.20
Nodes (4): DependencyInjection, IEmailService, DependencyInjection, EmailService

### Community 102 - "CurrentUserDto"
Cohesion: 0.31
Nodes (4): CurrentUserDto, GetCurrentUserQuery, GetCurrentUserQueryHandler, Chronic.Application.Features.Auth.Queries.GetCurrentUser

### Community 103 - "AuthDtos.cs"
Cohesion: 0.20
Nodes (5): ClientTypes, ForgotPasswordDto, LoginDto, RegisterDto, ResetPasswordDto

### Community 109 - "Frontend Stack (Next.js 16, React 19, Tailwind 4)"
Cohesion: 0.50
Nodes (4): Next.js Agent Rules (breaking changes), frontend CLAUDE.md (@AGENTS.md include), Frontend README (create-next-app), Frontend Stack (Next.js 16, React 19, Tailwind 4)

## Ambiguous Edges - Review These
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Frontend App Router Structure`  [AMBIGUOUS]
  docs/DOCUMENTATION.md · relation: conceptually_related_to
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Chronic Premium Redesign Prompt`  [AMBIGUOUS]
  docs/prompts/chronic-redesign-prompt.md · relation: references

## Knowledge Gaps
- **119 isolated node(s):** `net10.0`, `MediatR (12.5.0)`, `Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15)`, `Microsoft.NET.Sdk`, `IsNotConfigured` (+114 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 555 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **19 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BaseEntity` connect `BaseEntity` to `Mobil Uygulama Stratejisi`, `TaskItem`, `Guid`, `Journal`, `Project`, `AuthResult`, `ApplicationDbContext`, `Note`?**
  _High betweenness centrality (0.312) - this node is a cross-community bridge._
- **What connects `net10.0`, `MediatR (12.5.0)`, `Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15)` to the rest of the system?**
  _119 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.033793711431090216 - nodes in this community are weakly interconnected._
- **Why does `2. Backend'in şimdiden uyduğu kurallar` connect `Mobil Uygulama Stratejisi` to `BaseEntity`?**
  _High betweenness centrality (0.306) - this node is a cross-community bridge._
- **Should `CI Workflow Pipeline` be split into smaller, more focused modules?**
  _Cohesion score 0.0467687074829932 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._