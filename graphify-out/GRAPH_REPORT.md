# Graph Report - problem  (2026-12-04)

## Corpus Check
- 253 files · ~65,188 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 4, .example 1, .toml 1)

## Summary
- 1948 nodes · 5079 edges · 97 communities (83 shown, 14 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 412 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `2996fcc7`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- package.json
- devDependencies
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
- mediatr
- DictionaryController.Update
- Dashboard Page Actions
- api.ts
- AuthResult
- ApplicationDbContext
- Button
- DashboardChartsDto
- AIResponseDto
- Auth Commands & Handlers
- List
- Chronic - Teknik Dökümantasyon 📚
- TypeScript Config
- IRequest
- TaskRepository
- TaskItem
- DateTime
- notes/page.tsx
- Journal
- Launch Settings
- tasks/page.tsx
- Project
- Task
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- AuthService.cs
- BaseEntity
- ProjectsController.Update
- AuthContext.test.tsx
- Glassmorphism Design System
- Security Policy
- Chronic.Domain.Entities
- Chronic.Persistence.Contexts
- Chronic.Domain.Common
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- Note
- AGENTS.md Sections
- AuthController
- Chronic.Application.DTOs.Notes
- vitest
- updates
- Güvenlik
- journal/page.tsx
- Security Policy
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- AuthController.ForgotPassword
- Frontend README
- Project Rules & Standards (BMG)
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- Veritabanı Migration Runbook'u
- Mobil Uygulama Stratejisi
- DashboardRepository
- JournalEditor
- DictionaryTerm
- next.config.ts
- HttpPost
- ProducesResponseType
- Chronic — Yol Haritası
- NotesController
- SessionTests.cs
- DependencyInjection.AddInfrastructureServices
- ExceptionMiddleware
- TurkishMetadataProvider
- CurrentUserDto
- AuthDtos.cs
- Frontend Stack (Next.js 16, React 19, Tailwind 4)

## God Nodes (most connected - your core abstractions)
1. `TaskDto` - 41 edges
2. `ChronicApiFactory` - 41 edges
3. `cn()` - 40 edges
4. `react` - 33 edges
5. `ApplicationDbContext` - 31 edges
6. `SessionTests` - 31 edges
7. `lucide-react` - 30 edges
8. `Chronic.Application.DTOs.Projects` - 28 edges
9. `NoteDto` - 28 edges
10. `TaskRepository` - 25 edges

## Surprising Connections (you probably didn't know these)
- `2. Yeni migration oluşturma` --references--> `ApplicationDbContext`  [INFERRED]
  docs/MIGRATIONS.md → Backend/src/Infrastructure/Persistence/Contexts/ApplicationDbContext.cs
- `Faz 1 — Teknik temel` --references--> `parseJournalContent()`  [INFERRED]
  docs/ROADMAP.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 2.5 — Ürün odağı (web'i tamamlama)` --references--> `RemoveBlogAndTags`  [INFERRED]
  docs/ROADMAP.md → Backend/src/Infrastructure/Persistence/Migrations/20261204125819_RemoveBlogAndTags.Designer.cs
- `2. Backend'in şimdiden uyduğu kurallar` --references--> `BaseEntity`  [INFERRED]
  docs/MOBILE.md → Backend/src/Core/Domain/Common/BaseEntity.cs
- `1. Kararlar` --references--> `parseJournalContent()`  [INFERRED]
  docs/MOBILE.md → frontend/src/components/journal/JournalEditor.tsx

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (97 total, 14 thin omitted)

### Community 0 - "package.json"
Cohesion: 0.05
Nodes (51): dependencies, axios@^1.20.0, class-variance-authority@^0.7.1, clsx@^2.1.1, date-fns@^4.1.0, @dnd-kit/core@^6.3.1, framer-motion@^14.14.0, geist@^1.9.2 (+43 more)

### Community 1 - "devDependencies"
Cohesion: 0.08
Nodes (26): eslintConfig, devDependencies, eslint@^9, eslint-config-next@16.4.6, jsdom@^31.0.1, tailwindcss@^4, @tailwindcss/postcss@^4, @testing-library/dom@^10.4.2 (+18 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.15
Nodes (20): CTASection(), Home(), HowItWorks(), features, Features(), Footer(), links, floatingCards (+12 more)

### Community 4 - "utils.ts"
Cohesion: 0.14
Nodes (17): DragHandleMenu(), MenuItem(), CATEGORIES, EditorCanvasProps, EMPTY_DOC, ITEMS, SlashCommand, Divider() (+9 more)

### Community 5 - "Guid"
Cohesion: 0.14
Nodes (10): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, MoveTaskCommand, MoveTaskCommandHandler, ToggleTaskCommandHandler, UpdateTaskCommandHandler, UpdateTaskStatusCommandHandler (+2 more)

### Community 6 - "Chronic.Application.DTOs.Dictionary"
Cohesion: 0.20
Nodes (6): Chronic.Application.Features.Dictionary.Queries.GetAll, Chronic.Application.Features.Dictionary.Commands.Update, Chronic.Application.Features.Dictionary.Commands.Create, Chronic.Application.Interfaces.Dictionary, Chronic.Application.DTOs.Dictionary, Chronic.Application.Features.Dictionary.Commands.Delete

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "NoteDto"
Cohesion: 0.16
Nodes (10): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler, INoteRepository (+2 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.10
Nodes (11): Chronic.Application.Features.Tasks.Commands.Move, Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Interfaces.Projects, Chronic.Application.Features.Tasks.Commands.Create (+3 more)

### Community 10 - "ProjectDto"
Cohesion: 0.16
Nodes (9): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler, IProjectRepository (+1 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "DependencyInjection.AddPersistenceServices"
Cohesion: 0.13
Nodes (11): DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, DeleteDictionaryTermCommand, DeleteDictionaryTermCommandHandler, UpdateDictionaryTermCommand, UpdateDictionaryTermCommandHandler, GetAllDictionaryTermsQuery (+3 more)

### Community 13 - "JournalDto"
Cohesion: 0.13
Nodes (12): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery, GetAllJournalsQueryHandler, GetJournalByIdQuery (+4 more)

### Community 14 - "Task"
Cohesion: 0.06
Nodes (22): AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, InboxTaskTests, A (+14 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.07
Nodes (37): RFC-7807, NoteEditPage(), handleSuggestTags(), parseContent(), NewNotePage(), handleSuggestTags(), AIChatSidebar(), applyProposal() (+29 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.10
Nodes (21): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, Backend, Chronic, Dashboard Module (Recharts activity charts) (+13 more)

### Community 18 - "AIDtos.cs"
Cohesion: 0.27
Nodes (4): DailyRecapDto, DailyRecapItem, GetDailyRecapQuery, GetDailyRecapQueryHandler

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 20 - "AuthController.cs"
Cohesion: 0.11
Nodes (7): ProblemTitles, RateLimitPolicies, Chronic.Application, Chronic.WebAPI.Controllers, Chronic.Infrastructure, Chronic.WebAPI.Validation, Chronic.WebAPI.Middleware

### Community 21 - "mediatr"
Cohesion: 0.09
Nodes (13): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Interfaces.Journals (+5 more)

### Community 22 - "DictionaryController.Update"
Cohesion: 0.15
Nodes (3): CreateDictionaryTermDto, UpdateDictionaryTermDto, DictionaryController

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.10
Nodes (21): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+13 more)

### Community 24 - "api.ts"
Cohesion: 0.11
Nodes (26): EditJournalPage(), JournalEntry, Note, metadata, sections, ResetPasswordForm(), handleSubmit(), ResetPasswordPage() (+18 more)

### Community 25 - "AuthResult"
Cohesion: 0.16
Nodes (9): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand, RegisterCommandHandler (+1 more)

### Community 26 - "ApplicationDbContext"
Cohesion: 0.18
Nodes (6): ApplicationDbContext, DictionaryTerms, Journals, Notes, Projects, RefreshTokens

### Community 27 - "Button"
Cohesion: 0.14
Nodes (14): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DictionaryTerm, ForgotPasswordPage(), LoginPage(), handleLogin() (+6 more)

### Community 28 - "DashboardChartsDto"
Cohesion: 0.43
Nodes (4): DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository

### Community 29 - "AIResponseDto"
Cohesion: 0.06
Nodes (24): AIChatTurnDto, AINoteChatRequestDto, AIResponseDto, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExplainCodeCommand, ExplainCodeCommandHandler, ExtractJournalTagsCommand (+16 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.26
Nodes (5): Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Interfaces.Auth, Chronic.Application.DTOs.Auth

### Community 31 - "List"
Cohesion: 0.20
Nodes (7): DashboardSummaryDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler, GetAllNotesQuery, GetAllNotesQueryHandler, GetAllTasksByUserQuery, GetAllTasksByUserQueryHandler

### Community 32 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.18
Nodes (11): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+3 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "IRequest"
Cohesion: 0.08
Nodes (13): CreateTaskDto, MoveTaskDto, UpdateTaskDto, UpdateTaskStatusDto, DeleteNoteCommand, DeleteNoteCommandHandler, DeleteTaskCommand, DeleteTaskCommandHandler (+5 more)

### Community 35 - "TaskRepository"
Cohesion: 0.26
Nodes (3): TaskRepository, TaskRepositoryTests, TestDbContextFactory

### Community 36 - "TaskItem"
Cohesion: 0.15
Nodes (10): TaskItem, Description, DueDate, Priority, Project, ProjectId, Status, Title (+2 more)

### Community 37 - "DateTime"
Cohesion: 0.07
Nodes (22): RefreshToken, ClientType, CreatedAt, ExpiresAt, FamilyId, Id, ReplacedByTokenHash, RevokedAt (+14 more)

### Community 38 - "notes/page.tsx"
Cohesion: 0.19
Nodes (12): DashboardInner(), DashboardLayout(), isMobileViewport(), navItems, getPreviewText(), Note, NoteCard(), NotesPage() (+4 more)

### Community 39 - "Journal"
Cohesion: 0.33
Nodes (6): Journal, Content, Mood, Tags, Title, UserId

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "tasks/page.tsx"
Cohesion: 0.12
Nodes (16): COLUMNS, KanbanColumn(), PRIORITY_CONFIG, Project, Task, TaskCard(), TaskPriority, TasksPage() (+8 more)

### Community 42 - "Project"
Cohesion: 0.33
Nodes (5): Project, Description, Name, Tasks, UserId

### Community 43 - "Task"
Cohesion: 0.13
Nodes (5): DeleteJournalCommand, DeleteJournalCommandHandler, DeleteProjectCommand, DeleteProjectCommandHandler, AIService

### Community 44 - "session.ts"
Cohesion: 0.13
Nodes (29): AuthContext, AuthContextType, AuthMessage, AuthProvider(), openAuthChannel(), User, ANONYMOUS_SNAPSHOT, API_BASE_URL (+21 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (11): Connection Pooling (PgBouncer), Instant Restore / Time Travel, Neon Admin API (REST, TypeScript SDK, Python SDK), Neon CLI (neonctl), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, IP Allow Lists (+3 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.22
Nodes (7): POST /api/AI/chat, AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist, Docker Hardening (localhost ports, non-root)

### Community 47 - "AuthService.cs"
Cohesion: 0.17
Nodes (4): RefreshTokenRevokeReasons, Chronic.Persistence.Identity, Chronic.Persistence.Services, Chronic.Infrastructure.Services

### Community 48 - "BaseEntity"
Cohesion: 0.40
Nodes (5): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt

### Community 49 - "ProjectsController.Update"
Cohesion: 0.16
Nodes (3): UpdateProjectDto, DashboardController, ProjectsController

### Community 50 - "AuthContext.test.tsx"
Cohesion: 0.22
Nodes (11): Probe(), renderAuth(), router, installAdapter(), adapter(), getAccessToken(), onSessionExpired(), __resetSessionForTests() (+3 more)

### Community 51 - "Glassmorphism Design System"
Cohesion: 0.12
Nodes (16): Redesign Color Palette (electric purple + mint), Framer Motion Patterns, Landing Page Redesign (hero, bento, pricing), Micro-interactions, Chronic Premium Redesign Prompt, Typography (Instrument Serif, Geist, JetBrains Mono), Always Do First, Anti-Generic Guardrails (+8 more)

### Community 52 - "Security Policy"
Cohesion: 0.22
Nodes (4): AuthContext (Frontend), Frontend App Router Structure, JWT Auth, JWT Auth + Password Reset (Resend)

### Community 53 - "Chronic.Domain.Entities"
Cohesion: 0.25
Nodes (3): Chronic.Persistence.Repositories, Chronic.Tests, Chronic.Domain.Entities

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
Cohesion: 0.25
Nodes (8): Note, Category, Content, IsPinned, ParentId, Tags, Title, UserId

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 62 - "AuthController"
Cohesion: 0.14
Nodes (5): AuthResponseDto, RefreshTokenRequestDto, LogoutCommand, ResetPasswordCommand, AuthController

### Community 63 - "Chronic.Application.DTOs.Notes"
Cohesion: 0.11
Nodes (12): DependencyInjection, Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Dashboard.Queries, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.DTOs.Dashboard, Chronic.Persistence, Chronic.Application.Features.Notes.Commands.TogglePin (+4 more)

### Community 64 - "vitest"
Cohesion: 0.18
Nodes (8): @testing-library/jest-dom@^8.0.0, @testing-library/react@^16.3.3, @vitejs/plugin-react@^6.3.1, vitest@^5.1.2, @testing-library/jest-dom, @testing-library/react, @vitejs/plugin-react, vitest

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 66 - "Güvenlik"
Cohesion: 0.22
Nodes (6): API güvenlik önlemleri, Açık bildirimi, Bir sır sızarsa, Güvenlik, Otomatik korumalar, Sır (secret) yönetimi

### Community 67 - "journal/page.tsx"
Cohesion: 0.08
Nodes (21): getMoodEmoji(), getMoodLabel(), getPreviewText(), JournalEntry, JournalPage(), MOODS, FILTER_CHIPS, FILTER_LABELS (+13 more)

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

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 74 - "Project Rules & Standards (BMG)"
Cohesion: 0.29
Nodes (5): Glassmorphism Design System, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), Glassmorphism Spec, Backend Stack (.NET 8, EF Core 8, Identity, Redis, xUnit)

### Community 80 - "Veritabanı Migration Runbook'u"
Cohesion: 0.25
Nodes (8): 1. Development: otomatik uygulama, 2. Yeni migration oluşturma, 3. Durumu görme, 4. Elle uygulama (Development dışı / production), 5. Geri alma, 6. Sorun giderme, Notlar, Veritabanı Migration Runbook'u

### Community 81 - "Mobil Uygulama Stratejisi"
Cohesion: 0.25
Nodes (8): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 3. Mobil öncesi yapılacak backend işleri, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi, Faz 4 — Mobil uygulama, ProblemDetails

### Community 83 - "JournalEditor"
Cohesion: 0.38
Nodes (6): NewJournalPage(), extractPlainText(), walk(), JournalEditor(), handleAIEvaluate(), handleSave()

### Community 84 - "DictionaryTerm"
Cohesion: 0.33
Nodes (5): DictionaryTerm, Category, Definition, Term, UserId

### Community 87 - "HttpPost"
Cohesion: 0.11
Nodes (7): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AIExtractJournalTagsRequestDto, AISuggestTagsRequestDto, AISummarizeRequestDto, CreateProjectDto, AIController

### Community 89 - "Chronic — Yol Haritası"
Cohesion: 0.25
Nodes (6): Chronic — Yol Haritası, Faz 0 — Düzen, Faz 1 — Teknik temel, Faz 2.5 — Ürün odağı (web'i tamamlama), Faz 2 — Kimlik doğrulama, Faz 3 — Ürün ve yayın

### Community 93 - "NotesController"
Cohesion: 0.17
Nodes (3): CreateNoteDto, UpdateNoteDto, NotesController

### Community 96 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.20
Nodes (5): DependencyInjection, IEmailService, DependencyInjection, EmailService, Chronic.Application.Interfaces.Email

### Community 99 - "ExceptionMiddleware"
Cohesion: 0.13
Nodes (5): AIServiceException, IsNotConfigured, ExceptionMiddleware, SecurityHeadersMiddleware, Chronic.Application.Common

### Community 102 - "CurrentUserDto"
Cohesion: 0.17
Nodes (8): CurrentUserDto, ForgotPasswordCommandHandler, LogoutCommandHandler, ResetPasswordCommandHandler, GetCurrentUserQuery, GetCurrentUserQueryHandler, IAuthService, Chronic.Application.Features.Auth.Queries.GetCurrentUser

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
- **122 isolated node(s):** `Title`, `Description`, `Status`, `Priority`, `DueDate` (+117 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 579 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **14 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Mobil Uygulama Stratejisi` connect `Mobil Uygulama Stratejisi` to `Chronic — Yol Haritası`?**
  _High betweenness centrality (0.328) - this node is a cross-community bridge._
- **What connects `Title`, `Description`, `Status` to the rest of the system?**
  _122 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.05203619909502263 - nodes in this community are weakly interconnected._
- **Why does `BaseEntity` connect `BaseEntity` to `DateTime`, `Journal`, `NoteDto`, `Project`, `Mobil Uygulama Stratejisi`, `DictionaryTerm`, `Chronic.Domain.Common`, `AuthResult`, `Note`?**
  _High betweenness centrality (0.323) - this node is a cross-community bridge._
- **Should `devDependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.07692307692307693 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._