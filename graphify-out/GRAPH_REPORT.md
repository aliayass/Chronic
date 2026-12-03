# Graph Report - work  (2026-12-04)

## Corpus Check
- 236 files · ~52,433 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 4, .example 1, .toml 1)

## Summary
- 1743 nodes · 4317 edges · 91 communities (75 shown, 16 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 391 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `429befb9`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Frontend npm Dependencies
- AIResponseDto
- CI Workflow Pipeline
- Dashboard UI & React Libs
- BlogController.Create
- Task Repository & DTOs
- BlogEditor.tsx
- .NET Solution Projects
- IRequestHandler
- Projects/Tasks Controllers
- Project Repository & Queries
- Landing Redesign Prompt
- Dictionary DTOs & Commands
- JournalDto
- ApplicationDbContext
- AI Chat Sidebar
- api
- README Setup Guide
- api.ts
- Neon Postgres Skill
- Persistence/DependencyInjection.cs
- Task Commands
- Dashboard Layout & Nav
- Dashboard Page Actions
- Editor Drag Handle Menu
- HttpPost
- Note Commands & Handlers
- Infrastructure Services DI
- Dashboard Charts Query
- AI Note Commands
- Auth Commands & Handlers
- List
- Turkish Project Documentation
- TypeScript Config
- Login Flow
- Repositories & DbContext
- Project & TaskItem Entities
- EF Core Migrations Code
- NoteChatCommandHandler.Handle
- Exception & Security Middleware
- Launch Settings
- cn
- Dashboard/Dictionary/Journal Queries
- JwtServiceTests.CreateService
- Root Layout & AuthContext
- Project Rules & Standards
- Architecture Docs & API Modules
- Application User & DI
- Task
- Notes Controller
- Neon Platform Features
- Glassmorphism Design System
- Auth & Schema Architecture
- Project DTOs
- EF Migration Files
- ProjectsController
- IAIService
- Frontend Design Rules
- Projects Page Logic
- BlogController.cs
- BaseEntity
- AGENTS.md Sections
- AIController
- AIController.cs
- Editor Block Types
- Dependabot Config
- devDependencies
- DependencyInjection.AddInfrastructureServices
- DictionaryController.cs
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- Neon SDKs & APIs
- Frontend README
- ControllerBase
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- GetDailyRecapQueryHandler.Handle
- SlugHelper.cs
- GetDashboardSummaryQueryHandler
- IRequest
- ProjectsController.Update
- Güvenlik
- EvaluateJournalCommand
- ExtractJournalTagsCommand
- SuggestTagsCommand
- Chronic — Yol Haritası
- DeleteTaskCommand

## God Nodes (most connected - your core abstractions)
1. `cn()` - 47 edges
2. `react` - 39 edges
3. `TaskDto` - 36 edges
4. `lucide-react` - 36 edges
5. `BlogPostDto` - 35 edges
6. `ApplicationDbContext` - 30 edges
7. `Button` - 29 edges
8. `NoteDto` - 28 edges
9. `next` - 28 edges
10. `JournalDto` - 24 edges

## Surprising Connections (you probably didn't know these)
- `Faz 1 — Teknik temel` --references--> `parseProposal()`  [INFERRED]
  docs/ROADMAP.md → frontend/src/lib/ai.ts
- `A. Core (Çekirdek)` --references--> `BaseEntity`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Domain/Common/BaseEntity.cs
- `JWT Auth + Password Reset (Resend)` --semantically_similar_to--> `JWT Auth`  [INFERRED] [semantically similar]
  README.md → docs/DOCUMENTATION.md
- `A. Core (Çekirdek)` --references--> `LoginCommand`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Application/Features/Auth/Commands/Login/LoginCommand.cs
- `A. Core (Çekirdek)` --references--> `RegisterCommand`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Application/Features/Auth/Commands/Register/RegisterCommand.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (91 total, 16 thin omitted)

### Community 0 - "Frontend npm Dependencies"
Cohesion: 0.05
Nodes (54): dependencies, axios@^1.16.0, class-variance-authority@^0.7.1, @dnd-kit/core@^6.3.1, @dnd-kit/sortable@^10.0.0, @dnd-kit/utilities@^3.2.2, framer-motion@^12.38.0, geist@^1.7.0 (+46 more)

### Community 1 - "AIResponseDto"
Cohesion: 0.29
Nodes (5): AIResponseDto, ExplainCodeCommand, ExplainCodeCommandHandler, SummarizeCommand, SummarizeCommandHandler

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.09
Nodes (39): nextConfig, securityHeaders, BlogLayout(), metadata, LoginPage(), handleLogin(), validateForm(), CTASection() (+31 more)

### Community 4 - "BlogController.Create"
Cohesion: 0.13
Nodes (7): CreateBlogPostDto, SetBlogPostPublishedDto, UpdateBlogPostDto, BlogPostRules, CreateBlogPostCommand, CreateBlogPostCommandHandler, Chronic.Application.Features.Blog

### Community 5 - "Task Repository & DTOs"
Cohesion: 0.12
Nodes (14): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler, UpdateTaskCommand, UpdateTaskCommandHandler, UpdateTaskStatusCommand (+6 more)

### Community 6 - "BlogEditor.tsx"
Cohesion: 0.12
Nodes (31): BlogPostPage(), EditBlogPostPage(), handleSave(), NewBlogPostInner(), handleSave(), NewBlogPostPage(), NoteSummary, BlogDashboardPage() (+23 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.07
Nodes (27): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+19 more)

### Community 8 - "IRequestHandler"
Cohesion: 0.12
Nodes (13): NoteDto, ForgotPasswordCommandHandler, CreateNoteCommand, CreateNoteCommandHandler, DeleteNoteCommand, DeleteNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler (+5 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.13
Nodes (11): Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Features.Tasks.Commands.Delete, Chronic.Application.Interfaces.Projects, Chronic.Application.Features.Tasks.Commands.Create, Chronic.Application.Features.Tasks.Commands.Update (+3 more)

### Community 10 - "Project Repository & Queries"
Cohesion: 0.19
Nodes (7): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler, IProjectRepository, ProjectRepository

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "Dictionary DTOs & Commands"
Cohesion: 0.17
Nodes (8): CreateDictionaryTermDto, DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, GetAllDictionaryTermsQuery, GetAllDictionaryTermsQueryHandler, IDictionaryRepository, DictionaryRepository

### Community 13 - "JournalDto"
Cohesion: 0.08
Nodes (21): CreateJournalDto, JournalDto, CreateJournalCommand, CreateJournalCommandHandler, DeleteJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery (+13 more)

### Community 14 - "ApplicationDbContext"
Cohesion: 0.07
Nodes (30): BlogPost, Content, CoverImageUrl, IsPublished, PublishedAt, Slug, Summary, Tags (+22 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.07
Nodes (36): Note, NoteEditPage(), parseContent(), AIChatSidebar(), applyProposal(), ask(), handleExplainCode(), handleImprove() (+28 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.10
Nodes (21): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, Backend, Chronic, Dashboard Module (Recharts activity charts) (+13 more)

### Community 18 - "api.ts"
Cohesion: 0.13
Nodes (18): EditJournalPage(), JournalEntry, NewJournalPage(), NewNotePage(), DailyRecap, DailyRecapItem, DAY_OPTIONS, ITEM_ICON (+10 more)

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.10
Nodes (20): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+12 more)

### Community 20 - "Persistence/DependencyInjection.cs"
Cohesion: 0.13
Nodes (8): IEmailService, EmailService, DependencyInjection, Chronic.Application, Chronic.Persistence, Chronic.Persistence.Identity, Chronic.Persistence.Services, Chronic.Application.Interfaces.Email

### Community 22 - "Dashboard Layout & Nav"
Cohesion: 0.21
Nodes (13): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DictionaryTerm, DashboardInner(), DashboardLayout(), isMobileViewport() (+5 more)

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.10
Nodes (20): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+12 more)

### Community 24 - "Editor Drag Handle Menu"
Cohesion: 0.14
Nodes (14): clsx@^2.1.1, DragHandleMenu(), MenuItem(), ITEMS, SlashCommand, Divider(), MenuBtn(), RichTextEditor (+6 more)

### Community 25 - "HttpPost"
Cohesion: 0.11
Nodes (6): ForgotPasswordDto, LoginDto, RegisterDto, ResetPasswordDto, ForgotPasswordCommand, ResetPasswordCommand

### Community 26 - "Note Commands & Handlers"
Cohesion: 0.18
Nodes (7): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update, Chronic.Application.DTOs.Notes

### Community 27 - "Infrastructure Services DI"
Cohesion: 0.09
Nodes (3): RateLimitPolicies, Chronic.Infrastructure, Chronic.Infrastructure.Services

### Community 28 - "Dashboard Charts Query"
Cohesion: 0.18
Nodes (8): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 29 - "AI Note Commands"
Cohesion: 0.13
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.18
Nodes (6): Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Interfaces.Auth, Chronic.Application.DTOs.Auth

### Community 31 - "List"
Cohesion: 0.19
Nodes (7): BlogPostListItemDto, DashboardSummaryDto, GetMyBlogPostsQuery, GetMyBlogPostsQueryHandler, GetPublishedBlogPostsQuery, GetPublishedBlogPostsQueryHandler, Chronic.Application.Features.Blog.Queries.GetMine

### Community 32 - "Turkish Project Documentation"
Cohesion: 0.18
Nodes (11): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+3 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "Login Flow"
Cohesion: 0.26
Nodes (7): AuthResponseDto, LoginCommand, LoginCommandHandler, RegisterCommand, RegisterCommandHandler, IAuthService, A. Core (Çekirdek)

### Community 35 - "Repositories & DbContext"
Cohesion: 0.25
Nodes (4): Chronic.Persistence.Contexts, Chronic.Persistence.Repositories, Chronic.Tests, Chronic.Domain.Entities

### Community 36 - "Project & TaskItem Entities"
Cohesion: 0.13
Nodes (13): Project, Description, Name, Tasks, UserId, TaskItem, Description, DueDate (+5 more)

### Community 37 - "EF Core Migrations Code"
Cohesion: 0.16
Nodes (5): InitialCreate, AddPriorityDueDateAndNoteMeta, AddJournalTags, AddBlogPublishingAndSlug, ApplicationDbContextModelSnapshot

### Community 38 - "NoteChatCommandHandler.Handle"
Cohesion: 0.22
Nodes (4): AIChatTurnDto, AINoteChatRequestDto, NoteChatCommand, NoteChatCommandHandler

### Community 39 - "Exception & Security Middleware"
Cohesion: 0.17
Nodes (3): ExceptionMiddleware, SecurityHeadersMiddleware, Chronic.WebAPI.Middleware

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "cn"
Cohesion: 0.06
Nodes (38): date-fns@^4.1.0, PublicBlogPage(), getMoodEmoji(), getMoodLabel(), getPreviewText(), JournalEntry, JournalPage(), MOODS (+30 more)

### Community 43 - "JwtServiceTests.CreateService"
Cohesion: 0.23
Nodes (3): IJwtService, JwtService, JwtServiceTests

### Community 44 - "Root Layout & AuthContext"
Cohesion: 0.16
Nodes (13): metadata, RootLayout(), ConfirmProvider(), AuthContext, AuthContextType, AuthProvider(), getServerSnapshot(), getSnapshot() (+5 more)

### Community 45 - "Project Rules & Standards"
Cohesion: 0.18
Nodes (9): graphify Knowledge Graph Rules, Project Rules & Standards (BMG), Core Layer (Domain + Application), Chronic Technical Documentation, Backend Stack (.NET 8, EF Core 8, Identity, Redis, xUnit), Dependabot, gitleaks CI Secret Scanning, Leaked Secret Response Procedure (+1 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.14
Nodes (11): POST /api/AI/chat, API Modules (Auth, Dashboard, Projects, Tasks, Notes, AI), Presentation Layer (WebAPI Controllers), AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), JWT Auth + Password Reset (Resend) (+3 more)

### Community 47 - "Application User & DI"
Cohesion: 0.22
Nodes (5): ApplicationUser, FirstName, LastName, ProfilePictureUrl, AuthService

### Community 48 - "Task"
Cohesion: 0.12
Nodes (9): BlogPostDto, ResetPasswordCommandHandler, SetBlogPostPublishedCommandHandler, UpdateBlogPostCommandHandler, GetBlogPostByIdQueryHandler, GetBlogPostBySlugQueryHandler, IBlogRepository, BlogRepository (+1 more)

### Community 49 - "Notes Controller"
Cohesion: 0.15
Nodes (3): CreateNoteDto, UpdateNoteDto, NotesController

### Community 50 - "Neon Platform Features"
Cohesion: 0.18
Nodes (9): Connection Pooling (PgBouncer), Instant Restore / Time Travel, Neon Admin API (REST, TypeScript SDK, Python SDK), Neon CLI (neonctl), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, IP Allow Lists (+1 more)

### Community 51 - "Glassmorphism Design System"
Cohesion: 0.20
Nodes (9): Glassmorphism Design System, Redesign Color Palette (electric purple + mint), Framer Motion Patterns, Glassmorphism Spec, Landing Page Redesign (hero, bento, pricing), Micro-interactions, Chronic Premium Redesign Prompt, Typography (Instrument Serif, Geist, JetBrains Mono) (+1 more)

### Community 52 - "Auth & Schema Architecture"
Cohesion: 0.18
Nodes (9): AuthContext (Frontend), Database Schema (Users, Projects, TaskItems, Notes, Journals, BlogPosts, DictionaryTerms, Tags), Frontend App Router Structure, Infrastructure Layer (Persistence + Infrastructure), JWT Auth, Next.js Agent Rules (breaking changes), frontend CLAUDE.md (@AGENTS.md include), Frontend README (create-next-app) (+1 more)

### Community 53 - "Project DTOs"
Cohesion: 0.18
Nodes (5): CreateProjectDto, CreateTaskDto, UpdateProjectDto, UpdateTaskDto, UpdateTaskStatusDto

### Community 57 - "Frontend Design Rules"
Cohesion: 0.22
Nodes (9): Always Do First, Brand Assets, CLAUDE.md — Frontend Website Rules, Frontend Website Rules, Hard Rules, Local Server, Output Defaults, Reference Images (+1 more)

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 59 - "BlogController.cs"
Cohesion: 0.16
Nodes (9): Chronic.Application.Features.Blog.Commands.SetPublished, Chronic.Application.Interfaces.Blog, Chronic.Application.Features.Blog.Queries.GetPublished, Chronic.Application.Features.Blog.Commands.Update, Chronic.Application.Features.Blog.Queries.GetById, Chronic.Application.DTOs.Blog, Chronic.Application.Features.Blog.Queries.GetBySlug, Chronic.Application.Features.Blog.Commands.Delete (+1 more)

### Community 60 - "BaseEntity"
Cohesion: 0.09
Nodes (21): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, DictionaryTerm, Category, Definition (+13 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 63 - "AIController.cs"
Cohesion: 0.09
Nodes (5): NotificationHub, Chronic.Application.Features.Dashboard.Queries, Chronic.Application.Features.Projects.Commands.Update, Chronic.WebAPI.Controllers, Chronic.WebAPI.Hubs

### Community 64 - "Editor Block Types"
Cohesion: 0.29
Nodes (4): Block, BlockType, createBlock(), parseContent()

### Community 65 - "Dependabot Config"
Cohesion: 0.25
Nodes (7): interval, updates, directory, open-pull-requests-limit, package-ecosystem, schedule, version

### Community 66 - "devDependencies"
Cohesion: 0.11
Nodes (18): eslintConfig, devDependencies, eslint@^9, eslint-config-next@16.2.6, tailwindcss@^4, @tailwindcss/postcss@^4, @types/node@^20, @types/react@^19 (+10 more)

### Community 68 - "DictionaryController.cs"
Cohesion: 0.33
Nodes (4): Chronic.Application.Features.Dictionary.Queries.GetAll, Chronic.Application.Features.Dictionary.Commands.Create, Chronic.Application.Interfaces.Dictionary, Chronic.Application.DTOs.Dictionary

### Community 69 - "Next.js Starter Icons"
Cohesion: 0.47
Nodes (6): File/Document Icon (file.svg), Globe Icon (globe.svg), Next.js Wordmark Logo (next.svg), Next.js Starter Template Assets, Vercel Triangle Logo (vercel.svg), Browser Window Icon (window.svg)

### Community 70 - "npm Scripts"
Cohesion: 0.40
Nodes (5): scripts, build, dev, lint, start

### Community 71 - "Hero Image Concept"
Cohesion: 0.70
Nodes (5): Hero Image (hero.png), Aether-7 Drone Project - Fuselage Assembly (depicted), Dark Neon Blue-Violet Color Palette, Holographic Translucent UI Panels, System Diagnostics Dashboard Panels (depicted)

### Community 72 - "Neon SDKs & APIs"
Cohesion: 0.50
Nodes (4): Neon Admin API, Neon Python SDK, Neon REST API, Neon TypeScript SDK

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 74 - "ControllerBase"
Cohesion: 0.24
Nodes (3): AuthController, DashboardController, DictionaryController

### Community 80 - "GetDailyRecapQueryHandler.Handle"
Cohesion: 0.24
Nodes (5): AIExplainCodeRequestDto, DailyRecapDto, DailyRecapItem, GetDailyRecapQuery, GetDailyRecapQueryHandler

### Community 83 - "IRequest"
Cohesion: 0.12
Nodes (9): DeleteBlogPostCommand, DeleteBlogPostCommandHandler, SetBlogPostPublishedCommand, UpdateBlogPostCommand, GetBlogPostByIdQuery, GetBlogPostBySlugQuery, DeleteProjectCommand, DeleteProjectCommandHandler (+1 more)

### Community 85 - "Güvenlik"
Cohesion: 0.25
Nodes (6): API güvenlik önlemleri, Açık bildirimi, Bir sır sızarsa, Güvenlik, Otomatik korumalar, Sır (secret) yönetimi

### Community 86 - "EvaluateJournalCommand"
Cohesion: 0.33
Nodes (3): AIEvaluateJournalRequestDto, EvaluateJournalCommand, EvaluateJournalCommandHandler

### Community 87 - "ExtractJournalTagsCommand"
Cohesion: 0.33
Nodes (3): AIExtractJournalTagsRequestDto, ExtractJournalTagsCommand, ExtractJournalTagsCommandHandler

### Community 88 - "SuggestTagsCommand"
Cohesion: 0.33
Nodes (3): AISuggestTagsRequestDto, SuggestTagsCommand, SuggestTagsCommandHandler

### Community 89 - "Chronic — Yol Haritası"
Cohesion: 0.33
Nodes (5): Chronic — Yol Haritası, Faz 0 — Düzen, Faz 1 — Teknik temel, Faz 2 — Kimlik doğrulama, Faz 3 — Ürün ve yayın

## Ambiguous Edges - Review These
- `Chronic Premium Redesign Prompt` → `Frontend Stack (Next.js 16, React 19, Tailwind 4)`  [AMBIGUOUS]
  docs/prompts/chronic-redesign-prompt.md · relation: references
- `Frontend App Router Structure` → `Frontend Stack (Next.js 16, React 19, Tailwind 4)`  [AMBIGUOUS]
  docs/DOCUMENTATION.md · relation: conceptually_related_to

## Knowledge Gaps
- **100 isolated node(s):** `net10.0`, `MediatR (12.5.0)`, `Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15)`, `Microsoft.NET.Sdk`, `net10.0` (+95 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 535 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **16 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationDbContext` connect `ApplicationDbContext` to `Repositories & DbContext`, `Project Repository & Queries`, `Dictionary DTOs & Commands`, `JournalDto`, `Application User & DI`, `Task`, `Dashboard Charts Query`?**
  _High betweenness centrality (0.018) - this node is a cross-community bridge._
- **What connects `net10.0`, `MediatR (12.5.0)`, `Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15)` to the rest of the system?**
  _100 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Frontend npm Dependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.05117845117845118 - nodes in this community are weakly interconnected._
- **Why does `BlogPost` connect `ApplicationDbContext` to `Task`, `EF Core Migrations Code`?**
  _High betweenness centrality (0.016) - this node is a cross-community bridge._
- **Should `CI Workflow Pipeline` be split into smaller, more focused modules?**
  _Cohesion score 0.0467687074829932 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Chronic Premium Redesign Prompt` and `Frontend Stack (Next.js 16, React 19, Tailwind 4)`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._
- **What is the exact relationship between `Frontend App Router Structure` and `Frontend Stack (Next.js 16, React 19, Tailwind 4)`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._