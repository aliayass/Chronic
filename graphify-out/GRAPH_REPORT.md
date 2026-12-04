# Graph Report - problem  (2026-12-04)

## Corpus Check
- 287 files · ~74,024 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 9 file(s) not represented in the graph (top: (none) 4, .example 1, .toml 1)

## Summary
- 2259 nodes · 5966 edges · 97 communities (73 shown, 24 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 456 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `ef808dfd`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- package.json
- AccountService.ExportAsync
- CI Workflow Pipeline
- getApiErrorMessage
- JournalEditor.tsx
- Guid
- Chronic.Application.DTOs.AI
- .NET Solution Projects
- NoteDto
- Projects/Tasks Controllers
- ProjectDto
- Landing Redesign Prompt
- DictionaryTermDto
- JournalDto
- Task
- AI Chat Sidebar
- api
- README Setup Guide
- GetDailyRecapQueryHandler.Handle
- Neon Postgres Skill
- AuthController.cs
- JournalsController.cs
- DictionaryController.Update
- Dashboard Page Actions
- react
- AuthResult
- DateTime
- List
- GetDashboardSummaryQuery.cs
- IRequest
- Auth Commands & Handlers
- SharedNoteDto
- AuthService.cs
- TypeScript Config
- IActionResult
- ApplicationDbContext
- AccountController.Delete
- DateTime
- GlobalSearch.tsx
- BaseEntity
- Launch Settings
- tasks/page.tsx
- Chronic.Application.Common
- CancellationToken
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- Infrastructure/DependencyInjection.cs
- AIController.EvaluateJournal
- ProjectsController.Update
- RefreshToken
- Glassmorphism Design System
- Security Policy
- TurkishIdentityErrorDescriber
- microsoft_entityframeworkcore
- AIController.ExplainCode
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- AIController.ExtractJournalTags
- AIController.Summarize
- AGENTS.md Sections
- AuthController
- Chronic.Application.DTOs.Notes
- DependencyInjection.AddPersistenceServices
- updates
- Chronic - Teknik Dökümantasyon 📚
- journal/page.tsx
- Security Policy
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- Program.cs
- Frontend README
- Project Rules & Standards (BMG)
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- AuthController.ForgotPassword
- ApplicationDbContextModelSnapshot.cs
- next.config.ts
- ForgotPasswordCommand
- HttpGet
- ProducesResponseType
- Chronic — Yol Haritası
- LogoutCommand
- GetDashboardSummaryQueryHandler
- NotesController
- SessionTests.cs
- AIController.SuggestTags
- ExceptionMiddleware
- TurkishMetadataProvider
- GetCurrentUserQuery
- AuthDtos.cs
- Frontend Stack (Next.js 16, React 19, Tailwind 4)

## God Nodes (most connected - your core abstractions)
1. `cn()` - 42 edges
2. `ChronicApiFactory` - 41 edges
3. `TaskDto` - 41 edges
4. `react` - 37 edges
5. `NoteDto` - 36 edges
6. `lucide-react` - 34 edges
7. `ApplicationDbContext` - 31 edges
8. `SessionTests` - 31 edges
9. `getApiErrorMessage()` - 30 edges
10. `Chronic.Application.DTOs.Projects` - 28 edges

## Surprising Connections (you probably didn't know these)
- `2. Yeni migration oluşturma` --references--> `ApplicationDbContext`  [INFERRED]
  docs/MIGRATIONS.md → Backend/src/Infrastructure/Persistence/Contexts/ApplicationDbContext.cs
- `Faz 1 — Teknik temel` --references--> `parseJournalContent()`  [INFERRED]
  docs/ROADMAP.md → frontend/src/components/journal/JournalEditor.tsx
- `2. Backend'in şimdiden uyduğu kurallar` --references--> `BaseEntity`  [INFERRED]
  docs/MOBILE.md → Backend/src/Core/Domain/Common/BaseEntity.cs
- `1. Kararlar` --references--> `parseJournalContent()`  [INFERRED]
  docs/MOBILE.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 2.5 — Ürün odağı (web'i tamamlama)` --references--> `AddNoteSharing`  [INFERRED]
  docs/ROADMAP.md → Backend/src/Infrastructure/Persistence/Migrations/20261204154048_AddNoteSharing.Designer.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (97 total, 24 thin omitted)

### Community 0 - "package.json"
Cohesion: 0.04
Nodes (73): eslintConfig, dependencies, axios@^1.20.0, class-variance-authority@^0.7.1, framer-motion@^14.14.0, geist@^1.9.2, lucide-react@^1.14.0, next@16.4.6 (+65 more)

### Community 1 - "AccountService.ExportAsync"
Cohesion: 0.07
Nodes (22): AccountExportDto, AccountProfileDto, ChangePasswordDto, DeleteAccountDto, ExportDictionaryTermDto, ExportJournalDto, ExportNoteDto, ExportProjectDto (+14 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "getApiErrorMessage"
Cohesion: 0.09
Nodes (29): date-fns@^4.1.0, Note, NoteEditPage(), handleSuggestTags(), Section(), SettingsPage(), handleDelete(), handleExport() (+21 more)

### Community 4 - "JournalEditor.tsx"
Cohesion: 0.08
Nodes (29): clsx@^2.1.1, @tiptap/react@^3.35.1, EditJournalPage(), JournalEntry, NewJournalPage(), DragHandleMenu(), MenuItem(), ITEMS (+21 more)

### Community 5 - "Guid"
Cohesion: 0.12
Nodes (13): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, DeleteTaskCommandHandler, MoveTaskCommand, MoveTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler (+5 more)

### Community 6 - "Chronic.Application.DTOs.AI"
Cohesion: 0.15
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "NoteDto"
Cohesion: 0.13
Nodes (14): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, SetNoteSharingCommand, SetNoteSharingCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand (+6 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.09
Nodes (15): Chronic.Application.Features.Tasks.Commands.Move, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus (+7 more)

### Community 10 - "ProjectDto"
Cohesion: 0.18
Nodes (9): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler, IProjectRepository (+1 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "DictionaryTermDto"
Cohesion: 0.06
Nodes (24): CreateDictionaryTermDto, DictionaryTermDto, UpdateDictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, DeleteDictionaryTermCommand, DeleteDictionaryTermCommandHandler, UpdateDictionaryTermCommand (+16 more)

### Community 13 - "JournalDto"
Cohesion: 0.11
Nodes (14): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, DeleteJournalCommand, DeleteJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery (+6 more)

### Community 14 - "Task"
Cohesion: 0.05
Nodes (30): AccountTests, AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, InboxTaskTests (+22 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.06
Nodes (44): RFC-7807, marked@^18.0.3, react-markdown@^10.1.0, remark-gfm@^4.0.1, NewNotePage(), handleSuggestTags(), AIChatSidebar(), applyProposal() (+36 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.10
Nodes (21): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, Backend, Chronic, Dashboard Module (Recharts activity charts) (+13 more)

### Community 18 - "GetDailyRecapQueryHandler.Handle"
Cohesion: 0.39
Nodes (3): DailyRecapDto, DailyRecapItem, GetDailyRecapQueryHandler

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 20 - "AuthController.cs"
Cohesion: 0.09
Nodes (7): ProblemTitles, Chronic.Application.DTOs.Search, Chronic.Application.Features.Account.Commands, Chronic.WebAPI.Controllers, Chronic.Application.Features.Auth.Commands.ChangePassword, Chronic.Application.Features.Search, Chronic.Application.Features.Account.Queries

### Community 21 - "JournalsController.cs"
Cohesion: 0.18
Nodes (7): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Interfaces.Journals, Chronic.Application.Features.Journals.Queries.GetById, Chronic.Application.Features.Journals.Commands.Create

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.08
Nodes (28): getPreviewText(), NoteCard(), NotesPage(), CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage() (+20 more)

### Community 24 - "react"
Cohesion: 0.06
Nodes (51): DictionaryTerm, Note, FILTER_CHIPS, FILTER_LABELS, FilterChip, Project, STATUS_CONFIG, Task (+43 more)

### Community 25 - "AuthResult"
Cohesion: 0.13
Nodes (12): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand, RegisterCommandHandler (+4 more)

### Community 27 - "List"
Cohesion: 0.21
Nodes (6): GetAllNotesQuery, GetAllNotesQueryHandler, GetAllTasksByUserQuery, GetAllTasksByUserQueryHandler, GetTasksByProjectQuery, GetTasksByProjectQueryHandler

### Community 28 - "GetDashboardSummaryQuery.cs"
Cohesion: 0.16
Nodes (8): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, Chronic.Application.Features.Dashboard.Queries, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 29 - "IRequest"
Cohesion: 0.10
Nodes (18): AIChatTurnDto, AINoteChatRequestDto, AIResponseDto, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExplainCodeCommand, ExplainCodeCommandHandler, ExtractJournalTagsCommand (+10 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.21
Nodes (5): Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Interfaces.Auth, Chronic.Application.DTOs.Auth

### Community 31 - "SharedNoteDto"
Cohesion: 0.21
Nodes (5): CreateNoteDto, SharedNoteDto, UpdateNoteDto, GetSharedNoteQuery, GetSharedNoteQueryHandler

### Community 32 - "AuthService.cs"
Cohesion: 0.24
Nodes (3): RefreshTokenRevokeReasons, Chronic.Persistence.Identity, Chronic.Persistence.Services

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "IActionResult"
Cohesion: 0.09
Nodes (7): CreateProjectDto, CreateTaskDto, MoveTaskDto, UpdateTaskDto, UpdateTaskStatusDto, DeleteTaskCommand, TasksController

### Community 35 - "ApplicationDbContext"
Cohesion: 0.06
Nodes (35): Note, Category, Content, IsPinned, ParentId, SharedAt, ShareToken, Tags (+27 more)

### Community 37 - "DateTime"
Cohesion: 0.12
Nodes (9): InitialCreate, AddJournalTags, AddBlogPublishingAndSlug, AddRefreshTokens, AddDictionaryTermOwner, RemoveBlogAndTags, TaskOwnerAndInbox, AddNoteSharing (+1 more)

### Community 38 - "GlobalSearch.tsx"
Cohesion: 0.14
Nodes (22): DashboardInner(), DashboardLayout(), isMobileViewport(), navItems, GlobalSearch(), onKeyDown(), select(), TYPE_ICONS (+14 more)

### Community 39 - "BaseEntity"
Cohesion: 0.13
Nodes (12): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, Journal, Content, Mood (+4 more)

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "tasks/page.tsx"
Cohesion: 0.11
Nodes (18): @dnd-kit/core@^6.3.1, COLUMNS, KanbanColumn(), PRIORITY_CONFIG, Project, Task, TaskCard(), TaskPriority (+10 more)

### Community 42 - "Chronic.Application.Common"
Cohesion: 0.22
Nodes (3): AIServiceException, IsNotConfigured, Chronic.Application.Common

### Community 44 - "session.ts"
Cohesion: 0.09
Nodes (44): metadata, RootLayout(), ConfirmProvider(), AuthContext, AuthContextType, AuthMessage, AuthProvider(), endLocalSession() (+36 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (11): Connection Pooling (PgBouncer), Instant Restore / Time Travel, Neon Admin API (REST, TypeScript SDK, Python SDK), Neon CLI (neonctl), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, IP Allow Lists (+3 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.22
Nodes (7): POST /api/AI/chat, AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist, Docker Hardening (localhost ports, non-root)

### Community 47 - "Infrastructure/DependencyInjection.cs"
Cohesion: 0.23
Nodes (3): DependencyInjection, Chronic.Infrastructure, Chronic.Infrastructure.Services

### Community 49 - "ProjectsController.Update"
Cohesion: 0.17
Nodes (3): UpdateProjectDto, DeleteProjectCommand, ProjectsController

### Community 50 - "RefreshToken"
Cohesion: 0.11
Nodes (17): ApplicationUser, FirstName, LastName, ProfilePictureUrl, RefreshToken, ClientType, CreatedAt, ExpiresAt (+9 more)

### Community 51 - "Glassmorphism Design System"
Cohesion: 0.12
Nodes (16): Redesign Color Palette (electric purple + mint), Framer Motion Patterns, Landing Page Redesign (hero, bento, pricing), Micro-interactions, Chronic Premium Redesign Prompt, Typography (Instrument Serif, Geist, JetBrains Mono), Always Do First, Anti-Generic Guardrails (+8 more)

### Community 52 - "Security Policy"
Cohesion: 0.22
Nodes (4): AuthContext (Frontend), Frontend App Router Structure, JWT Auth, JWT Auth + Password Reset (Resend)

### Community 54 - "microsoft_entityframeworkcore"
Cohesion: 0.12
Nodes (6): DependencyInjection, Chronic.Application.Interfaces.Search, Chronic.Persistence.Contexts, Chronic.Persistence.Repositories, Chronic.Tests, Chronic.Domain.Entities

### Community 56 - "AuthService"
Cohesion: 0.17
Nodes (3): ChangePasswordCommand, ChangePasswordCommandHandler, AuthService

### Community 57 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.19
Nodes (4): AccessTokenResult, IJwtService, JwtService, JwtServiceTests

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 63 - "Chronic.Application.DTOs.Notes"
Cohesion: 0.12
Nodes (10): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.Features.Notes.Queries.GetShared, Chronic.Application.Features.Notes.Queries.GetById, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update (+2 more)

### Community 64 - "DependencyInjection.AddPersistenceServices"
Cohesion: 0.06
Nodes (8): PlainText, DependencyInjection, SearchResultDto, SearchResultTypes, SearchQuery, SearchQueryHandler, ISearchService, SearchService

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 66 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.08
Nodes (22): 1. Proje Genel Bakış, 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları, Chronic - Teknik Dökümantasyon 📚 (+14 more)

### Community 67 - "journal/page.tsx"
Cohesion: 0.15
Nodes (12): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), getMoodEmoji(), getMoodLabel(), getPreviewText(), JournalEntry (+4 more)

### Community 68 - "Security Policy"
Cohesion: 0.25
Nodes (9): API Modules (Auth, Dashboard, Projects, Tasks, Notes, AI), Core Layer (Domain + Application), Presentation Layer (WebAPI Controllers), Chronic Technical Documentation, Dependabot, gitleaks CI Secret Scanning, Leaked Secret Response Procedure, Rate Limiting (Auth 10/min/IP, AI 20/min/user) (+1 more)

### Community 69 - "Next.js Starter Icons"
Cohesion: 0.47
Nodes (6): File/Document Icon (file.svg), Globe Icon (globe.svg), Next.js Wordmark Logo (next.svg), Next.js Starter Template Assets, Vercel Triangle Logo (vercel.svg), Browser Window Icon (window.svg)

### Community 70 - "npm Scripts"
Cohesion: 0.25
Nodes (8): scripts, build, dev, lint, start, test, test:coverage, test:watch

### Community 71 - "Hero Image Concept"
Cohesion: 0.70
Nodes (5): Hero Image (hero.png), Aether-7 Drone Project - Fuselage Assembly (depicted), Dark Neon Blue-Violet Color Palette, Holographic Translucent UI Panels, System Diagnostics Dashboard Panels (depicted)

### Community 72 - "Program.cs"
Cohesion: 0.12
Nodes (6): SecurityHeadersMiddleware, RateLimitPolicies, Chronic.Application, Chronic.Persistence, Chronic.WebAPI.Validation, Chronic.WebAPI.Middleware

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 74 - "Project Rules & Standards (BMG)"
Cohesion: 0.29
Nodes (5): Glassmorphism Design System, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), Glassmorphism Spec, Backend Stack (.NET 8, EF Core 8, Identity, Redis, xUnit)

### Community 86 - "ForgotPasswordCommand"
Cohesion: 0.17
Nodes (4): ForgotPasswordCommandHandler, IEmailService, EmailService, Chronic.Application.Interfaces.Email

### Community 87 - "HttpGet"
Cohesion: 0.16
Nodes (5): GetDailyRecapQuery, AIController, DashboardController, SearchController, SharedController

### Community 89 - "Chronic — Yol Haritası"
Cohesion: 0.13
Nodes (14): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 3. Mobil öncesi yapılacak backend işleri, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi, Chronic — Yol Haritası, Faz 0 — Düzen (+6 more)

### Community 90 - "LogoutCommand"
Cohesion: 0.17
Nodes (5): LogoutCommand, LogoutCommandHandler, ResetPasswordCommandHandler, IAuthService, Chronic.Application.Features.Auth.Commands.Logout

### Community 92 - "GetDashboardSummaryQueryHandler"
Cohesion: 0.48
Nodes (3): DashboardSummaryDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler

### Community 102 - "GetCurrentUserQuery"
Cohesion: 0.22
Nodes (4): CurrentUserDto, GetCurrentUserQuery, GetCurrentUserQueryHandler, Chronic.Application.Features.Auth.Queries.GetCurrentUser

### Community 103 - "AuthDtos.cs"
Cohesion: 0.14
Nodes (7): AuthResponseDto, ClientTypes, ForgotPasswordDto, LoginDto, RefreshTokenRequestDto, RegisterDto, ResetPasswordDto

### Community 109 - "Frontend Stack (Next.js 16, React 19, Tailwind 4)"
Cohesion: 0.50
Nodes (4): Next.js Agent Rules (breaking changes), frontend CLAUDE.md (@AGENTS.md include), Frontend README (create-next-app), Frontend Stack (Next.js 16, React 19, Tailwind 4)

## Ambiguous Edges - Review These
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Frontend App Router Structure`  [AMBIGUOUS]
  docs/DOCUMENTATION.md · relation: conceptually_related_to
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Chronic Premium Redesign Prompt`  [AMBIGUOUS]
  docs/prompts/chronic-redesign-prompt.md · relation: references

## Knowledge Gaps
- **129 isolated node(s):** `Title`, `Content`, `ParentId`, `UserId`, `IsPinned` (+124 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 656 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **24 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BaseEntity` connect `BaseEntity` to `Chronic — Yol Haritası`, `ApplicationDbContext`, `NoteDto`, `DictionaryTermDto`, `AuthResult`, `DateTime`?**
  _High betweenness centrality (0.324) - this node is a cross-community bridge._
- **What connects `Title`, `Content`, `ParentId` to the rest of the system?**
  _129 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.03663003663003663 - nodes in this community are weakly interconnected._
- **Why does `2. Backend'in şimdiden uyduğu kurallar` connect `Chronic — Yol Haritası` to `BaseEntity`?**
  _High betweenness centrality (0.312) - this node is a cross-community bridge._
- **Should `AccountService.ExportAsync` be split into smaller, more focused modules?**
  _Cohesion score 0.0671602326811211 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._