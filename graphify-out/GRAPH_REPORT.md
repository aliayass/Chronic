# Graph Report - problem  (2026-12-04)

## Corpus Check
- 277 files · ~70,353 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 4, .example 1, .toml 1)

## Summary
- 2111 nodes · 5620 edges · 98 communities (79 shown, 19 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 447 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b7e04677`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- package.json
- IRequest
- CI Workflow Pipeline
- Dashboard UI & React Libs
- BlogController.Create
- Guid
- api
- .NET Solution Projects
- NoteDto
- Projects/Tasks Controllers
- ProjectDto
- Landing Redesign Prompt
- IRequestHandler
- JournalDto
- Task
- AI Chat Sidebar
- api
- README Setup Guide
- AIDtos.cs
- Neon Postgres Skill
- Program.cs
- JournalsController.cs
- api.ts
- Dashboard Page Actions
- cn
- AuthResult
- GetDailyRecapQueryHandler.cs
- Persistence/DependencyInjection.cs
- Dashboard Charts Query
- AI Note Commands
- Auth Commands & Handlers
- List
- Chronic - Teknik Dökümantasyon 📚
- TypeScript Config
- TasksController
- Repositories & DbContext
- ApplicationDbContext
- EF Core Migrations Code
- Button
- BlogPost
- Launch Settings
- tasks/page.tsx
- GetDailyRecapQueryHandler.Handle
- AIService
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- BlogController.Delete
- CancellationToken
- ProjectsController.Update
- Neon Branching
- Glassmorphism Design System
- Security Policy
- 🛠️ Kurulum
- EF Migration Files
- BlogController.GetBySlug
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- BlogController.cs
- BaseEntity
- AGENTS.md Sections
- AuthController
- ProjectsController.cs
- Editor Block Types
- updates
- NoteChatCommandHandler.Handle
- projects/page.tsx
- BlogDtos.cs
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- ForgotPasswordCommand
- Frontend README
- IAIService
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- DeleteTaskCommand
- AIServiceException
- SuggestTagsCommand
- BlogController
- IAuthService
- IActionResult
- ProducesResponseType
- Mobil Uygulama Stratejisi
- RefreshToken
- NotesController
- SessionTests.cs
- Infrastructure/DependencyInjection.cs
- ExceptionMiddleware
- TurkishMetadataProvider
- CurrentUserDto
- AuthDtos.cs
- Application/DependencyInjection.cs
- Frontend Stack (Next.js 16, React 19, Tailwind 4)

## God Nodes (most connected - your core abstractions)
1. `cn()` - 47 edges
2. `ChronicApiFactory` - 41 edges
3. `react` - 40 edges
4. `ApplicationDbContext` - 36 edges
5. `TaskDto` - 36 edges
6. `lucide-react` - 36 edges
7. `BlogPostDto` - 35 edges
8. `SessionTests` - 31 edges
9. `Button` - 29 edges
10. `NoteDto` - 28 edges

## Surprising Connections (you probably didn't know these)
- `1. Kararlar` --references--> `parseJournalContent()`  [INFERRED]
  docs/MOBILE.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 1 — Teknik temel` --references--> `parseJournalContent()`  [INFERRED]
  docs/ROADMAP.md → frontend/src/components/journal/JournalEditor.tsx
- `2. Yeni migration oluşturma` --references--> `ApplicationDbContext`  [INFERRED]
  docs/MIGRATIONS.md → Backend/src/Infrastructure/Persistence/Contexts/ApplicationDbContext.cs
- `2. Backend'in şimdiden uyduğu kurallar` --references--> `BaseEntity`  [INFERRED]
  docs/MOBILE.md → Backend/src/Core/Domain/Common/BaseEntity.cs
- `A. Core (Çekirdek)` --references--> `BaseEntity`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Domain/Common/BaseEntity.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (98 total, 19 thin omitted)

### Community 0 - "package.json"
Cohesion: 0.03
Nodes (92): eslintConfig, dependencies, axios@^1.20.0, class-variance-authority@^0.7.1, clsx@^2.1.1, date-fns@^4.1.0, @dnd-kit/core@^6.3.1, @dnd-kit/sortable@^10.0.0 (+84 more)

### Community 1 - "IRequest"
Cohesion: 0.16
Nodes (9): AIResponseDto, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExplainCodeCommand, ExplainCodeCommandHandler, ExtractJournalTagsCommand, ExtractJournalTagsCommandHandler, SummarizeCommand (+1 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.11
Nodes (32): nextConfig, securityHeaders, BlogLayout(), metadata, LoginPage(), handleLogin(), validateForm(), CTASection() (+24 more)

### Community 4 - "BlogController.Create"
Cohesion: 0.18
Nodes (5): BlogPostRules, CreateBlogPostCommand, CreateBlogPostCommandHandler, UpdateBlogPostCommandHandler, Chronic.Application.Features.Blog

### Community 5 - "Guid"
Cohesion: 0.10
Nodes (16): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler, UpdateTaskCommand, UpdateTaskCommandHandler, UpdateTaskStatusCommand (+8 more)

### Community 6 - "api"
Cohesion: 0.14
Nodes (32): PublicBlogPage(), BlogPostPage(), EditBlogPostPage(), handleSave(), NewBlogPostInner(), handleSave(), NewBlogPostPage(), NoteSummary (+24 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "NoteDto"
Cohesion: 0.06
Nodes (26): DashboardSummaryDto, CreateNoteDto, NoteDto, UpdateNoteDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler, CreateNoteCommand, CreateNoteCommandHandler (+18 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.13
Nodes (11): Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Interfaces.Projects, Chronic.Application.Features.Tasks.Commands.Create, Chronic.Application.Features.Tasks.Commands.Update (+3 more)

### Community 10 - "ProjectDto"
Cohesion: 0.12
Nodes (11): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, DeleteProjectCommand, DeleteProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery (+3 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "IRequestHandler"
Cohesion: 0.06
Nodes (24): CreateDictionaryTermDto, DictionaryTermDto, UpdateDictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, DeleteDictionaryTermCommand, DeleteDictionaryTermCommandHandler, UpdateDictionaryTermCommand (+16 more)

### Community 13 - "JournalDto"
Cohesion: 0.10
Nodes (14): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, DeleteJournalCommand, DeleteJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery (+6 more)

### Community 14 - "Task"
Cohesion: 0.08
Nodes (19): AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, OwnershipFixture, Anonymous (+11 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.11
Nodes (26): AIChatSidebar(), applyProposal(), ask(), handleExplainCode(), handleImprove(), handleSummarize(), rejectProposal(), send() (+18 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.13
Nodes (16): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, Backend, Chronic, Dashboard Module (Recharts activity charts), Frontend, Journal Module (mood entries), Notes Module (TipTap editor) (+8 more)

### Community 18 - "AIDtos.cs"
Cohesion: 0.13
Nodes (7): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AIExtractJournalTagsRequestDto, AINoteChatRequestDto, AISuggestTagsRequestDto, AISummarizeRequestDto, DailyRecapDto

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 21 - "JournalsController.cs"
Cohesion: 0.18
Nodes (7): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Interfaces.Journals, Chronic.Application.Features.Journals.Queries.GetById, Chronic.Application.Features.Journals.Commands.Create

### Community 22 - "api.ts"
Cohesion: 0.12
Nodes (14): RFC-7807, Note, NoteEditPage(), handleSuggestTags(), parseContent(), RegisterPage(), handleRegister(), validateForm() (+6 more)

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.08
Nodes (25): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+17 more)

### Community 24 - "cn"
Cohesion: 0.07
Nodes (37): EditJournalPage(), JournalEntry, NewJournalPage(), NewNotePage(), handleSuggestTags(), BlogContent(), DragHandleMenu(), MenuItem() (+29 more)

### Community 25 - "AuthResult"
Cohesion: 0.16
Nodes (9): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand, RegisterCommandHandler (+1 more)

### Community 27 - "Persistence/DependencyInjection.cs"
Cohesion: 0.24
Nodes (3): DependencyInjection, Chronic.Persistence, Chronic.Persistence.Services

### Community 28 - "Dashboard Charts Query"
Cohesion: 0.19
Nodes (8): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 29 - "AI Note Commands"
Cohesion: 0.15
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.15
Nodes (8): Chronic.Application.Features.Auth.Queries.GetCurrentUser, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Features.Auth.Commands.Logout, Chronic.Application.Interfaces.Auth, Chronic.Application.DTOs.Auth

### Community 31 - "List"
Cohesion: 0.28
Nodes (6): BlogPostListItemDto, GetMyBlogPostsQuery, GetMyBlogPostsQueryHandler, GetPublishedBlogPostsQuery, GetPublishedBlogPostsQueryHandler, Chronic.Application.Features.Blog.Queries.GetPublished

### Community 32 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.07
Nodes (25): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+17 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 35 - "Repositories & DbContext"
Cohesion: 0.25
Nodes (5): TestDbContextFactory, Chronic.Persistence.Contexts, Chronic.Persistence.Repositories, Chronic.Tests, Chronic.Domain.Entities

### Community 36 - "ApplicationDbContext"
Cohesion: 0.08
Nodes (18): Project, Description, Name, Tasks, UserId, TaskItem, Description, DueDate (+10 more)

### Community 37 - "EF Core Migrations Code"
Cohesion: 0.14
Nodes (6): InitialCreate, AddPriorityDueDateAndNoteMeta, AddJournalTags, AddBlogPublishingAndSlug, AddRefreshTokens, AddDictionaryTermOwner

### Community 38 - "Button"
Cohesion: 0.07
Nodes (33): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DictionaryTerm, getMoodEmoji(), getMoodLabel(), getPreviewText() (+25 more)

### Community 39 - "BlogPost"
Cohesion: 0.17
Nodes (12): BlogPost, Content, CoverImageUrl, IsPublished, PublishedAt, Slug, Summary, Tags (+4 more)

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "tasks/page.tsx"
Cohesion: 0.14
Nodes (9): COLUMNS, KanbanColumn(), PRIORITY_CONFIG, Project, Task, TaskCard(), TaskPriority, TasksPage() (+1 more)

### Community 44 - "session.ts"
Cohesion: 0.08
Nodes (43): metadata, RootLayout(), ConfirmProvider(), AuthContext, AuthContextType, AuthMessage, AuthProvider(), openAuthChannel() (+35 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (13): Connection Pooling (PgBouncer), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), IP Allow Lists, Logical Replication (+5 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.17
Nodes (10): POST /api/AI/chat, API Modules (Auth, Dashboard, Projects, Tasks, Notes, AI), Presentation Layer (WebAPI Controllers), AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist (+2 more)

### Community 47 - "BlogController.Delete"
Cohesion: 0.27
Nodes (3): DeleteBlogPostCommand, DeleteBlogPostCommandHandler, Chronic.Application.Features.Blog.Commands.Delete

### Community 48 - "CancellationToken"
Cohesion: 0.15
Nodes (6): BlogPostDto, SetBlogPostPublishedCommandHandler, GetBlogPostByIdQueryHandler, IBlogRepository, BlogRepository, Active

### Community 49 - "ProjectsController.Update"
Cohesion: 0.12
Nodes (6): CreateProjectDto, CreateTaskDto, UpdateProjectDto, UpdateTaskDto, UpdateTaskStatusDto, ProjectsController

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

### Community 55 - "BlogController.GetBySlug"
Cohesion: 0.31
Nodes (3): GetBlogPostBySlugQuery, GetBlogPostBySlugQueryHandler, Chronic.Application.Features.Blog.Queries.GetBySlug

### Community 56 - "AuthService"
Cohesion: 0.14
Nodes (5): ApplicationUser, FirstName, LastName, ProfilePictureUrl, AuthService

### Community 57 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.18
Nodes (4): AccessTokenResult, IJwtService, JwtService, JwtServiceTests

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 59 - "BlogController.cs"
Cohesion: 0.21
Nodes (7): Chronic.Application.Features.Blog.Commands.SetPublished, Chronic.Application.Interfaces.Blog, Chronic.Application.Features.Blog.Commands.Update, Chronic.Application.Features.Blog.Queries.GetById, Chronic.Application.Features.Blog.Queries.GetMine, Chronic.Application.DTOs.Blog, Chronic.Application.Features.Blog.Commands.Create

### Community 60 - "BaseEntity"
Cohesion: 0.07
Nodes (26): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, Journal, Content, Mood (+18 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 62 - "AuthController"
Cohesion: 0.19
Nodes (3): AuthResponseDto, RefreshTokenRequestDto, AuthController

### Community 63 - "ProjectsController.cs"
Cohesion: 0.18
Nodes (6): NotificationHub, ProblemTitles, Chronic.Application.Features.Dashboard.Queries, Chronic.WebAPI.Controllers, Chronic.WebAPI.Hubs, Chronic.WebAPI.Middleware

### Community 64 - "Editor Block Types"
Cohesion: 0.29
Nodes (4): Block, BlockType, createBlock(), parseContent()

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 66 - "NoteChatCommandHandler.Handle"
Cohesion: 0.39
Nodes (3): AIChatTurnDto, NoteChatCommand, NoteChatCommandHandler

### Community 67 - "projects/page.tsx"
Cohesion: 0.25
Nodes (7): FILTER_CHIPS, FILTER_LABELS, FilterChip, Project, STATUS_CONFIG, Task, TaskStatus

### Community 68 - "BlogDtos.cs"
Cohesion: 0.29
Nodes (3): CreateBlogPostDto, SetBlogPostPublishedDto, UpdateBlogPostDto

### Community 69 - "Next.js Starter Icons"
Cohesion: 0.47
Nodes (6): File/Document Icon (file.svg), Globe Icon (globe.svg), Next.js Wordmark Logo (next.svg), Next.js Starter Template Assets, Vercel Triangle Logo (vercel.svg), Browser Window Icon (window.svg)

### Community 70 - "npm Scripts"
Cohesion: 0.25
Nodes (8): scripts, build, dev, lint, start, test, test:coverage, test:watch

### Community 71 - "Hero Image Concept"
Cohesion: 0.70
Nodes (5): Hero Image (hero.png), Aether-7 Drone Project - Fuselage Assembly (depicted), Dark Neon Blue-Violet Color Palette, Holographic Translucent UI Panels, System Diagnostics Dashboard Panels (depicted)

### Community 72 - "ForgotPasswordCommand"
Cohesion: 0.33
Nodes (3): ForgotPasswordCommand, ForgotPasswordCommandHandler, Chronic.Application.Features.Auth.Commands.ForgotPassword

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 80 - "DeleteTaskCommand"
Cohesion: 0.32
Nodes (3): DeleteTaskCommand, DeleteTaskCommandHandler, Chronic.Application.Features.Tasks.Commands.Delete

### Community 83 - "BlogController"
Cohesion: 0.20
Nodes (4): SetBlogPostPublishedCommand, UpdateBlogPostCommand, GetBlogPostByIdQuery, BlogController

### Community 86 - "IAuthService"
Cohesion: 0.21
Nodes (5): LogoutCommand, LogoutCommandHandler, ResetPasswordCommand, ResetPasswordCommandHandler, IAuthService

### Community 88 - "ProducesResponseType"
Cohesion: 0.16
Nodes (4): CreateJournalDto, DashboardController, DictionaryController, JournalsController

### Community 89 - "Mobil Uygulama Stratejisi"
Cohesion: 0.14
Nodes (13): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 3. Mobil öncesi yapılacak backend işleri, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi, Chronic — Yol Haritası, Faz 0 — Düzen (+5 more)

### Community 90 - "RefreshToken"
Cohesion: 0.12
Nodes (14): RefreshToken, ClientType, CreatedAt, ExpiresAt, FamilyId, Id, ReplacedByTokenHash, RevokedAt (+6 more)

### Community 96 - "Infrastructure/DependencyInjection.cs"
Cohesion: 0.18
Nodes (6): IEmailService, DependencyInjection, EmailService, Chronic.Infrastructure, Chronic.Infrastructure.Services, Chronic.Application.Interfaces.Email

### Community 101 - "TurkishMetadataProvider"
Cohesion: 0.12
Nodes (3): SlugHelper, TurkishValidation, TurkishMetadataProvider

### Community 102 - "CurrentUserDto"
Cohesion: 0.36
Nodes (3): CurrentUserDto, GetCurrentUserQuery, GetCurrentUserQueryHandler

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
- **132 isolated node(s):** `IsNotConfigured`, `Category`, `Definition`, `Term`, `UserId` (+127 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 608 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **19 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BaseEntity` connect `BaseEntity` to `Mobil Uygulama Stratejisi`, `ApplicationDbContext`, `Guid`, `EF Core Migrations Code`, `BlogPost`, `IRequestHandler`, `AuthResult`?**
  _High betweenness centrality (0.368) - this node is a cross-community bridge._
- **What connects `IsNotConfigured`, `Category`, `Definition` to the rest of the system?**
  _132 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.029424398625429553 - nodes in this community are weakly interconnected._
- **Why does `2. Backend'in şimdiden uyduğu kurallar` connect `Mobil Uygulama Stratejisi` to `BaseEntity`?**
  _High betweenness centrality (0.362) - this node is a cross-community bridge._
- **Should `CI Workflow Pipeline` be split into smaller, more focused modules?**
  _Cohesion score 0.0467687074829932 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._