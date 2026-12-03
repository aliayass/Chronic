# Graph Report - graphify-setup-777baf  (2026-12-04)

## Corpus Check
- 235 files · ~52,257 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 9 file(s) not represented in the graph (top: (none) 5, .example 1, .toml 1)

## Summary
- 1754 nodes · 4364 edges · 84 communities (72 shown, 12 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 393 edges (avg confidence: 0.85)
- Token cost: 262,301 input · 0 output

## Graph Freshness
- Built from commit: `021c3eb3`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Frontend npm Dependencies
- IRequest
- CI Workflow Pipeline
- Dashboard UI & React Libs
- BlogController.Create
- Task Repository & DTOs
- BlogEditor.tsx
- .NET Solution Projects
- Note Repository & Tests
- Projects/Tasks Controllers
- Project Repository & Queries
- Landing Redesign Prompt
- Dictionary DTOs & Commands
- JournalDto
- ApplicationDbContext
- AI Chat Sidebar
- Docker Compose Services
- README Setup Guide
- react
- Neon Postgres Skill
- Program.cs
- Task Commands
- Dashboard Layout & Nav
- Dashboard Page Actions
- Editor Drag Handle Menu
- AuthDtos.cs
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
- Task Repository Tests
- Exception & Security Middleware
- Launch Settings
- journal/page.tsx
- Dashboard/Dictionary/Journal Queries
- DependencyInjection.AddInfrastructureServices
- Root Layout & AuthContext
- Project Rules & Standards
- Architecture Docs & API Modules
- Application User & DI
- Guid
- Notes Controller
- Neon Platform Features
- Glassmorphism Design System
- Auth & Schema Architecture
- Project DTOs
- EF Migration Files
- ProjectsController
- Task
- Frontend Design Rules
- Projects Page Logic
- BlogController.cs
- Chronic.Domain.Entities
- AGENTS.md Sections
- HttpPost
- AIController.cs
- Editor Block Types
- Dependabot Config
- devDependencies
- Chronic.Application.DTOs.Journals
- Forgot Password Flow
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- Neon SDKs & APIs
- Frontend README
- Next.js Config & Headers
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- GetDailyRecapQueryHandler.Handle
- BlogRepository.cs
- GetDashboardSummaryQuery.cs
- BlogController.Delete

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
- `A. Core (Çekirdek)` --references--> `BaseEntity`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Domain/Common/BaseEntity.cs
- `JWT Auth + Password Reset (Resend)` --semantically_similar_to--> `JWT Auth`  [INFERRED] [semantically similar]
  README.md → docs/DOCUMENTATION.md
- `A. Core (Çekirdek)` --references--> `LoginCommand`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Application/Features/Auth/Commands/Login/LoginCommand.cs
- `A. Core (Çekirdek)` --references--> `RegisterCommand`  [INFERRED]
  docs/DOCUMENTATION.md → Backend/src/Core/Application/Features/Auth/Commands/Register/RegisterCommand.cs
- `Roadmap (Blog, Dictionary, SignalR, task ownership)` --semantically_similar_to--> `MVP Future Plans (AI code analysis, PDF export, SignalR)`  [INFERRED] [semantically similar]
  README.md → docs/DOCUMENTATION.md

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (84 total, 12 thin omitted)

### Community 0 - "Frontend npm Dependencies"
Cohesion: 0.05
Nodes (55): dependencies, axios@^1.16.0, class-variance-authority@^0.7.1, date-fns@^4.1.0, @dnd-kit/core@^6.3.1, @dnd-kit/sortable@^10.0.0, @dnd-kit/utilities@^3.2.2, framer-motion@^12.38.0 (+47 more)

### Community 1 - "IRequest"
Cohesion: 0.07
Nodes (20): AIChatTurnDto, AIResponseDto, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExplainCodeCommand, ExplainCodeCommandHandler, ExtractJournalTagsCommand, ExtractJournalTagsCommandHandler (+12 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.14
Nodes (24): BlogLayout(), metadata, CTASection(), Home(), HowItWorks(), features, Features(), Footer() (+16 more)

### Community 4 - "BlogController.Create"
Cohesion: 0.13
Nodes (7): CreateBlogPostDto, SetBlogPostPublishedDto, UpdateBlogPostDto, BlogPostRules, CreateBlogPostCommand, CreateBlogPostCommandHandler, Chronic.Application.Features.Blog

### Community 5 - "Task Repository & DTOs"
Cohesion: 0.14
Nodes (13): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler, UpdateTaskCommand, UpdateTaskCommandHandler, UpdateTaskStatusCommand (+5 more)

### Community 6 - "BlogEditor.tsx"
Cohesion: 0.12
Nodes (32): PublicBlogPage(), BlogPostPage(), EditBlogPostPage(), handleSave(), NewBlogPostInner(), handleSave(), NewBlogPostPage(), NoteSummary (+24 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.07
Nodes (29): net8.0, Microsoft.NET.Sdk, net8.0, Microsoft.NET.Sdk, net8.0, Microsoft.AspNetCore.Authentication.JwtBearer (8.0.0), Microsoft.NET.Sdk, net8.0 (+21 more)

### Community 8 - "Note Repository & Tests"
Cohesion: 0.11
Nodes (15): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, DeleteNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler (+7 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.12
Nodes (12): DeleteTaskCommandHandler, Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Features.Tasks.Commands.Delete, Chronic.Application.Interfaces.Projects, Chronic.Application.Features.Tasks.Commands.Create (+4 more)

### Community 10 - "Project Repository & Queries"
Cohesion: 0.21
Nodes (7): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler, IProjectRepository, ProjectRepository

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "Dictionary DTOs & Commands"
Cohesion: 0.12
Nodes (12): CreateDictionaryTermDto, DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, GetAllDictionaryTermsQuery, GetAllDictionaryTermsQueryHandler, IDictionaryRepository, DictionaryRepository (+4 more)

### Community 13 - "JournalDto"
Cohesion: 0.12
Nodes (13): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, DeleteJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery, GetAllJournalsQueryHandler (+5 more)

### Community 14 - "ApplicationDbContext"
Cohesion: 0.07
Nodes (25): BlogPost, Content, CoverImageUrl, IsPublished, PublishedAt, Slug, Summary, Tags (+17 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.07
Nodes (37): Note, NoteEditPage(), parseContent(), NewNotePage(), AIChatSidebar(), applyProposal(), ask(), handleExplainCode() (+29 more)

### Community 16 - "Docker Compose Services"
Cohesion: 0.09
Nodes (22): build, container_name, depends_on, environment, ports, restart, context, dockerfile (+14 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.10
Nodes (21): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, Backend, Chronic, Dashboard Module (Recharts activity charts) (+13 more)

### Community 18 - "react"
Cohesion: 0.10
Nodes (34): DictionaryTerm, EditJournalPage(), JournalEntry, NewJournalPage(), getPreviewText(), Note, NoteCard(), NotesPage() (+26 more)

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.10
Nodes (20): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+12 more)

### Community 20 - "Program.cs"
Cohesion: 0.14
Nodes (5): DependencyInjection, RateLimitPolicies, Chronic.Application, Chronic.Infrastructure, Chronic.WebAPI.Middleware

### Community 21 - "Task Commands"
Cohesion: 0.14
Nodes (3): DeleteTaskCommand, GetAllTasksByUserQuery, TasksController

### Community 22 - "Dashboard Layout & Nav"
Cohesion: 0.21
Nodes (13): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DashboardInner(), DashboardLayout(), isMobileViewport(), navItems (+5 more)

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.09
Nodes (25): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+17 more)

### Community 24 - "Editor Drag Handle Menu"
Cohesion: 0.13
Nodes (15): clsx@^2.1.1, DragHandleMenu(), MenuItem(), ITEMS, SlashCommand, Divider(), MenuBtn(), RichTextEditor (+7 more)

### Community 25 - "AuthDtos.cs"
Cohesion: 0.20
Nodes (4): ForgotPasswordDto, LoginDto, RegisterDto, ResetPasswordDto

### Community 26 - "Note Commands & Handlers"
Cohesion: 0.18
Nodes (7): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update, Chronic.Application.DTOs.Notes

### Community 27 - "Infrastructure Services DI"
Cohesion: 0.14
Nodes (3): DependencyInjection, Chronic.Application.Interfaces.Caching, Chronic.Infrastructure.Services

### Community 28 - "Dashboard Charts Query"
Cohesion: 0.17
Nodes (9): DashboardChartPointDto, DashboardChartsDto, DashboardSummaryDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository, Chronic.Application.DTOs.Dashboard (+1 more)

### Community 29 - "AI Note Commands"
Cohesion: 0.13
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.16
Nodes (7): ResetPasswordCommand, ResetPasswordCommandHandler, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Interfaces.Auth, Chronic.Application.DTOs.Auth

### Community 31 - "List"
Cohesion: 0.17
Nodes (6): BlogPostListItemDto, GetMyBlogPostsQuery, GetMyBlogPostsQueryHandler, GetPublishedBlogPostsQuery, GetPublishedBlogPostsQueryHandler, BlogController

### Community 32 - "Turkish Project Documentation"
Cohesion: 0.11
Nodes (17): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+9 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "Login Flow"
Cohesion: 0.22
Nodes (7): AuthResponseDto, LoginCommand, LoginCommandHandler, RegisterCommand, RegisterCommandHandler, IAuthService, A. Core (Çekirdek)

### Community 35 - "Repositories & DbContext"
Cohesion: 0.24
Nodes (3): Chronic.Persistence.Contexts, Chronic.Persistence.Repositories, Chronic.Tests

### Community 36 - "Project & TaskItem Entities"
Cohesion: 0.14
Nodes (13): Project, Description, Name, Tasks, UserId, TaskItem, Description, DueDate (+5 more)

### Community 37 - "EF Core Migrations Code"
Cohesion: 0.16
Nodes (4): InitialCreate, AddPriorityDueDateAndNoteMeta, AddJournalTags, AddBlogPublishingAndSlug

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "journal/page.tsx"
Cohesion: 0.06
Nodes (26): getMoodEmoji(), getMoodLabel(), getPreviewText(), JournalEntry, JournalPage(), MOODS, FILTER_CHIPS, FILTER_LABELS (+18 more)

### Community 42 - "Dashboard/Dictionary/Journal Queries"
Cohesion: 0.23
Nodes (3): CreateJournalDto, DeleteJournalCommand, JournalsController

### Community 43 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.17
Nodes (5): IJwtService, IEmailService, EmailService, JwtService, Chronic.Application.Interfaces.Email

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
Cohesion: 0.15
Nodes (9): DependencyInjection, ApplicationUser, FirstName, LastName, ProfilePictureUrl, AuthService, Chronic.Persistence, Chronic.Persistence.Identity (+1 more)

### Community 48 - "Guid"
Cohesion: 0.12
Nodes (10): BlogPostDto, SetBlogPostPublishedCommand, SetBlogPostPublishedCommandHandler, UpdateBlogPostCommand, UpdateBlogPostCommandHandler, GetBlogPostByIdQuery, GetBlogPostByIdQueryHandler, IBlogRepository (+2 more)

### Community 49 - "Notes Controller"
Cohesion: 0.13
Nodes (4): CreateNoteDto, UpdateNoteDto, DeleteNoteCommand, NotesController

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

### Community 55 - "ProjectsController"
Cohesion: 0.13
Nodes (4): DeleteProjectCommand, DashboardController, DictionaryController, ProjectsController

### Community 56 - "Task"
Cohesion: 0.11
Nodes (3): ICacheService, AIService, RedisCacheService

### Community 57 - "Frontend Design Rules"
Cohesion: 0.22
Nodes (9): Always Do First, Brand Assets, CLAUDE.md — Frontend Website Rules, Frontend Website Rules, Hard Rules, Local Server, Output Defaults, Reference Images (+1 more)

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 59 - "BlogController.cs"
Cohesion: 0.12
Nodes (12): GetBlogPostBySlugQuery, GetBlogPostBySlugQueryHandler, Chronic.Application.Features.Blog.Commands.SetPublished, Chronic.Application.Interfaces.Blog, Chronic.Application.Features.Blog.Queries.GetPublished, Chronic.Application.Features.Blog.Commands.Update, Chronic.Application.Features.Blog.Queries.GetById, Chronic.Application.Features.Blog.Queries.GetMine (+4 more)

### Community 60 - "Chronic.Domain.Entities"
Cohesion: 0.09
Nodes (22): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, DictionaryTerm, Category, Definition (+14 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 62 - "HttpPost"
Cohesion: 0.09
Nodes (8): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AIExtractJournalTagsRequestDto, AINoteChatRequestDto, AISuggestTagsRequestDto, AISummarizeRequestDto, AIController, AuthController

### Community 63 - "AIController.cs"
Cohesion: 0.13
Nodes (3): NotificationHub, Chronic.WebAPI.Controllers, Chronic.WebAPI.Hubs

### Community 64 - "Editor Block Types"
Cohesion: 0.29
Nodes (4): Block, BlockType, createBlock(), parseContent()

### Community 65 - "Dependabot Config"
Cohesion: 0.25
Nodes (7): interval, updates, directory, open-pull-requests-limit, package-ecosystem, schedule, version

### Community 66 - "devDependencies"
Cohesion: 0.11
Nodes (18): eslintConfig, devDependencies, eslint@^9, eslint-config-next@16.2.6, tailwindcss@^4, @tailwindcss/postcss@^4, @types/node@^20, @types/react@^19 (+10 more)

### Community 67 - "Chronic.Application.DTOs.Journals"
Cohesion: 0.16
Nodes (7): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Interfaces.Journals, Chronic.Application.Features.Journals.Queries.GetById, Chronic.Application.Features.Journals.Commands.Create

### Community 68 - "Forgot Password Flow"
Cohesion: 0.33
Nodes (3): ForgotPasswordCommand, ForgotPasswordCommandHandler, Chronic.Application.Features.Auth.Commands.ForgotPassword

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

### Community 80 - "GetDailyRecapQueryHandler.Handle"
Cohesion: 0.30
Nodes (4): DailyRecapDto, DailyRecapItem, GetDailyRecapQuery, GetDailyRecapQueryHandler

## Ambiguous Edges - Review These
- `Chronic Premium Redesign Prompt` → `Frontend Stack (Next.js 16, React 19, Tailwind 4)`  [AMBIGUOUS]
  docs/prompts/chronic-redesign-prompt.md · relation: references
- `Frontend App Router Structure` → `Frontend Stack (Next.js 16, React 19, Tailwind 4)`  [AMBIGUOUS]
  docs/DOCUMENTATION.md · relation: conceptually_related_to

## Knowledge Gaps
- **102 isolated node(s):** `Title`, `Slug`, `Summary`, `Content`, `Tags` (+97 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 529 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **12 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `A. Core (Çekirdek)` connect `Login Flow` to `Turkish Project Documentation`, `Chronic.Domain.Entities`?**
  _High betweenness centrality (0.019) - this node is a cross-community bridge._
- **What connects `Title`, `Slug`, `Summary` to the rest of the system?**
  _102 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Frontend npm Dependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.05 - nodes in this community are weakly interconnected._
- **Why does `2. Sistem Mimarisi (Clean Architecture)` connect `Turkish Project Documentation` to `Login Flow`?**
  _High betweenness centrality (0.018) - this node is a cross-community bridge._
- **Should `IRequest` be split into smaller, more focused modules?**
  _Cohesion score 0.0677555958862674 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Chronic Premium Redesign Prompt` and `Frontend Stack (Next.js 16, React 19, Tailwind 4)`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._
- **What is the exact relationship between `Frontend App Router Structure` and `Frontend Stack (Next.js 16, React 19, Tailwind 4)`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._