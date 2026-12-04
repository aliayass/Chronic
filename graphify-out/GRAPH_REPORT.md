# Graph Report - roadmap  (2026-12-04)

## Corpus Check
- 274 files · ~68,755 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 8 file(s) not represented in the graph (top: (none) 4, .example 1, .toml 1)

## Summary
- 2055 nodes · 5509 edges · 111 communities (89 shown, 22 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 449 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `6f7ad694`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- dependencies
- IRequestHandler
- CI Workflow Pipeline
- Dashboard UI & React Libs
- IRequest
- TaskDto
- BlogEditor.tsx
- .NET Solution Projects
- Guid
- Projects/Tasks Controllers
- ProjectDto
- Landing Redesign Prompt
- Dictionary DTOs & Commands
- JournalDto
- Task
- AI Chat Sidebar
- api
- README Setup Guide
- EditorCanvas.tsx
- Neon Postgres Skill
- Program.cs
- Chronic.Application.DTOs.Journals
- api.ts
- Dashboard Page Actions
- cn
- AuthResult
- Note Commands & Handlers
- Persistence/DependencyInjection.cs
- Dashboard Charts Query
- AI Note Commands
- Auth Commands & Handlers
- List
- Chronic - Teknik Dökümantasyon 📚
- TypeScript Config
- package.json
- Repositories & DbContext
- TaskItem
- EF Core Migrations Code
- journal/page.tsx
- BlogPost
- Launch Settings
- tasks/page.tsx
- ApplicationDbContext
- eslint.config.mjs
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- @testing-library/react
- CancellationToken
- TasksController
- Neon Branching
- Glassmorphism Design System
- Security Policy
- 🛠️ Kurulum
- EF Migration Files
- vitest.config.mts
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- BlogController.cs
- BaseEntity
- AGENTS.md Sections
- AuthController
- AuthController.cs
- Editor Block Types
- updates
- devDependencies
- next.config.ts
- Chronic.Application.DTOs.Dictionary
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- overrides
- Frontend README
- @dnd-kit/utilities@^3.2.2
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- mediatr
- remark-gfm
- GetDashboardSummaryQueryHandler
- BlogController
- tailwind-merge
- tippy.js
- ResetPasswordCommand
- IActionResult
- ProducesResponseType
- Mobil Uygulama Stratejisi
- RefreshToken
- @tiptap/extension-drag-handle-react
- @types/react-syntax-highlighter@^15.5.13
- ProblemTitles.For
- SessionTests.cs
- dashboard/layout.tsx
- EmailService
- DictionaryController.Update
- ProjectsController.Update
- ExceptionMiddleware
- DictionaryTerm
- SlugHelper.cs
- CurrentUserDto
- AuthDtos.cs
- LogoutCommand
- Project
- DeleteDictionaryTermCommand
- Application/DependencyInjection.cs
- Frontend Stack (Next.js 16, React 19, Tailwind 4)
- 2. Sistem Mimarisi (Clean Architecture)

## God Nodes (most connected - your core abstractions)
1. `cn()` - 47 edges
2. `react` - 40 edges
3. `TaskDto` - 36 edges
4. `ApplicationDbContext` - 36 edges
5. `lucide-react` - 36 edges
6. `BlogPostDto` - 35 edges
7. `ChronicApiFactory` - 35 edges
8. `SessionTests` - 31 edges
9. `Button` - 29 edges
10. `NoteDto` - 28 edges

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

## Communities (111 total, 22 thin omitted)

### Community 0 - "dependencies"
Cohesion: 0.08
Nodes (26): dependencies, axios@^1.20.0, clsx@^2.1.1, date-fns@^4.1.0, @dnd-kit/core@^6.3.1, @dnd-kit/sortable@^10.0.0, framer-motion@^14.14.0, geist@^1.9.2 (+18 more)

### Community 1 - "IRequestHandler"
Cohesion: 0.05
Nodes (26): AIChatTurnDto, AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AIExtractJournalTagsRequestDto, AINoteChatRequestDto, AIResponseDto, AISuggestTagsRequestDto, AISummarizeRequestDto (+18 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.17
Nodes (19): CTASection(), Home(), HowItWorks(), features, Features(), Footer(), links, floatingCards (+11 more)

### Community 4 - "IRequest"
Cohesion: 0.13
Nodes (8): BlogPostRules, CreateBlogPostCommand, CreateBlogPostCommandHandler, UpdateBlogPostCommand, UpdateBlogPostCommandHandler, DeleteNoteCommand, DeleteNoteCommandHandler, Chronic.Application.Features.Blog

### Community 5 - "TaskDto"
Cohesion: 0.08
Nodes (18): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, DeleteTaskCommand, DeleteTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler, UpdateTaskCommand (+10 more)

### Community 6 - "BlogEditor.tsx"
Cohesion: 0.16
Nodes (27): BlogPostPage(), EditBlogPostPage(), handleSave(), NewBlogPostInner(), handleSave(), NewBlogPostPage(), NoteSummary, BlogDashboardPage() (+19 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "Guid"
Cohesion: 0.15
Nodes (10): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler, INoteRepository (+2 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.11
Nodes (10): Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Interfaces.Projects, Chronic.Application.Features.Tasks.Commands.Create, Chronic.Application.Features.Tasks.Commands.Update (+2 more)

### Community 10 - "ProjectDto"
Cohesion: 0.13
Nodes (11): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, DeleteProjectCommand, DeleteProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery (+3 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "Dictionary DTOs & Commands"
Cohesion: 0.17
Nodes (8): DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, UpdateDictionaryTermCommand, UpdateDictionaryTermCommandHandler, GetAllDictionaryTermsQuery, GetAllDictionaryTermsQueryHandler, IDictionaryRepository

### Community 13 - "JournalDto"
Cohesion: 0.10
Nodes (14): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, DeleteJournalCommand, DeleteJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery (+6 more)

### Community 14 - "Task"
Cohesion: 0.08
Nodes (18): AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, OwnershipFixture, Anonymous (+10 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.10
Nodes (28): RFC-7807, AIChatSidebar(), applyProposal(), ask(), handleExplainCode(), handleImprove(), handleSummarize(), rejectProposal() (+20 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.13
Nodes (16): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, Backend, Chronic, Dashboard Module (Recharts activity charts), Frontend, Journal Module (mood entries), Notes Module (TipTap editor) (+8 more)

### Community 18 - "EditorCanvas.tsx"
Cohesion: 0.13
Nodes (13): Note, NoteEditPage(), parseContent(), NewNotePage(), CATEGORIES, EditorCanvas(), handleSuggest(), EditorCanvasProps (+5 more)

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 20 - "Program.cs"
Cohesion: 0.18
Nodes (5): NotificationHub, RateLimitPolicies, Chronic.Infrastructure, Chronic.Persistence, Chronic.WebAPI.Hubs

### Community 21 - "Chronic.Application.DTOs.Journals"
Cohesion: 0.19
Nodes (5): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Features.Journals.Queries.GetById, Chronic.Application.Features.Journals.Commands.Create

### Community 22 - "api.ts"
Cohesion: 0.12
Nodes (25): Filter, DictionaryTerm, getPreviewText(), Note, NoteCard(), NotesPage(), ForgotPasswordPage(), LoginPage() (+17 more)

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.08
Nodes (24): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+16 more)

### Community 24 - "cn"
Cohesion: 0.07
Nodes (35): BlogLayout(), metadata, PublicBlogPage(), EditJournalPage(), JournalEntry, NewJournalPage(), BlogContent(), DragHandleMenu() (+27 more)

### Community 25 - "AuthResult"
Cohesion: 0.16
Nodes (10): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand, RegisterCommandHandler (+2 more)

### Community 26 - "Note Commands & Handlers"
Cohesion: 0.19
Nodes (5): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Features.Notes.Commands.Update, Chronic.Application.DTOs.Notes

### Community 27 - "Persistence/DependencyInjection.cs"
Cohesion: 0.16
Nodes (5): Chronic.Application.Interfaces.Journals, Chronic.Application.Interfaces.Notes, Chronic.Persistence.Identity, Chronic.Persistence.Services, Chronic.Infrastructure.Services

### Community 28 - "Dashboard Charts Query"
Cohesion: 0.19
Nodes (8): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 29 - "AI Note Commands"
Cohesion: 0.13
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.23
Nodes (5): Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Interfaces.Auth, Chronic.Application.DTOs.Auth

### Community 31 - "List"
Cohesion: 0.21
Nodes (7): BlogPostListItemDto, GetMyBlogPostsQuery, GetMyBlogPostsQueryHandler, GetPublishedBlogPostsQuery, GetPublishedBlogPostsQueryHandler, GetAllNotesQuery, GetAllNotesQueryHandler

### Community 32 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.08
Nodes (22): 1. Proje Genel Bakış, 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları, Chronic - Teknik Dökümantasyon 📚 (+14 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "package.json"
Cohesion: 0.11
Nodes (17): class-variance-authority@^0.7.1, @radix-ui/react-slot@^1.5.0, react-dom@19.3.1, react-markdown@^10.1.0, react-syntax-highlighter@^16.1.2, @tiptap/pm@^3.35.1, @tiptap/suggestion@^3.35.1, name (+9 more)

### Community 35 - "Repositories & DbContext"
Cohesion: 0.25
Nodes (5): TestDbContextFactory, Chronic.Persistence.Contexts, Chronic.Persistence.Repositories, Chronic.Tests, Chronic.Domain.Entities

### Community 36 - "TaskItem"
Cohesion: 0.22
Nodes (9): TaskItem, Description, DueDate, Priority, Project, ProjectId, Status, Title (+1 more)

### Community 37 - "EF Core Migrations Code"
Cohesion: 0.13
Nodes (7): InitialCreate, AddPriorityDueDateAndNoteMeta, AddJournalTags, AddBlogPublishingAndSlug, AddRefreshTokens, AddDictionaryTermOwner, ApplicationDbContextModelSnapshot

### Community 38 - "journal/page.tsx"
Cohesion: 0.11
Nodes (18): getMoodEmoji(), getMoodLabel(), getPreviewText(), JournalEntry, JournalPage(), MOODS, FILTER_CHIPS, FILTER_LABELS (+10 more)

### Community 39 - "BlogPost"
Cohesion: 0.17
Nodes (12): BlogPost, Content, CoverImageUrl, IsPublished, PublishedAt, Slug, Summary, Tags (+4 more)

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "tasks/page.tsx"
Cohesion: 0.14
Nodes (9): COLUMNS, KanbanColumn(), PRIORITY_CONFIG, Project, Task, TaskCard(), TaskPriority, TasksPage() (+1 more)

### Community 42 - "ApplicationDbContext"
Cohesion: 0.12
Nodes (14): Note, Category, Content, IsPinned, ParentId, Tags, Title, UserId (+6 more)

### Community 43 - "eslint.config.mjs"
Cohesion: 0.33
Nodes (5): eslintConfig, eslint@^9, eslint-config-next@16.4.6, eslint, eslint-config-next

### Community 44 - "session.ts"
Cohesion: 0.08
Nodes (43): metadata, RootLayout(), ConfirmProvider(), AuthContext, AuthContextType, AuthMessage, AuthProvider(), openAuthChannel() (+35 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (13): Connection Pooling (PgBouncer), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), IP Allow Lists, Logical Replication (+5 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.17
Nodes (10): POST /api/AI/chat, API Modules (Auth, Dashboard, Projects, Tasks, Notes, AI), Presentation Layer (WebAPI Controllers), AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist (+2 more)

### Community 47 - "@testing-library/react"
Cohesion: 0.40
Nodes (4): @testing-library/jest-dom@^8.0.0, @testing-library/react@^16.3.3, @testing-library/jest-dom, @testing-library/react

### Community 48 - "CancellationToken"
Cohesion: 0.13
Nodes (11): BlogPostDto, DeleteBlogPostCommandHandler, SetBlogPostPublishedCommand, SetBlogPostPublishedCommandHandler, GetBlogPostByIdQuery, GetBlogPostByIdQueryHandler, GetBlogPostBySlugQuery, GetBlogPostBySlugQueryHandler (+3 more)

### Community 49 - "TasksController"
Cohesion: 0.13
Nodes (6): CreateProjectDto, CreateTaskDto, UpdateProjectDto, UpdateTaskDto, UpdateTaskStatusDto, TasksController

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

### Community 56 - "AuthService"
Cohesion: 0.11
Nodes (6): DependencyInjection, ApplicationUser, FirstName, LastName, ProfilePictureUrl, AuthService

### Community 57 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.18
Nodes (5): AccessTokenResult, IJwtService, DependencyInjection, JwtService, JwtServiceTests

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 59 - "BlogController.cs"
Cohesion: 0.13
Nodes (11): Chronic.Application.Features.Dashboard.Queries, Chronic.Application.Features.Blog.Commands.SetPublished, Chronic.Application.Interfaces.Blog, Chronic.Application.Features.Blog.Queries.GetPublished, Chronic.Application.Features.Blog.Commands.Update, Chronic.Application.Features.Blog.Queries.GetById, Chronic.Application.Features.Blog.Queries.GetMine, Chronic.Application.DTOs.Blog (+3 more)

### Community 60 - "BaseEntity"
Cohesion: 0.11
Nodes (13): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, Journal, Content, Mood (+5 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 62 - "AuthController"
Cohesion: 0.20
Nodes (3): AuthResponseDto, RefreshTokenRequestDto, AuthController

### Community 64 - "Editor Block Types"
Cohesion: 0.29
Nodes (4): Block, BlockType, createBlock(), parseContent()

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 66 - "devDependencies"
Cohesion: 0.09
Nodes (22): devDependencies, jsdom@^31.0.1, tailwindcss@^4, @tailwindcss/postcss@^4, @testing-library/dom@^10.4.2, @testing-library/user-event@^14.6.14, @types/node@^22.20.7, @types/react@^19 (+14 more)

### Community 68 - "Chronic.Application.DTOs.Dictionary"
Cohesion: 0.26
Nodes (5): Chronic.Application.Features.Dictionary.Queries.GetAll, Chronic.Application.Features.Dictionary.Commands.Update, Chronic.Application.Features.Dictionary.Commands.Create, Chronic.Application.Interfaces.Dictionary, Chronic.Application.DTOs.Dictionary

### Community 69 - "Next.js Starter Icons"
Cohesion: 0.47
Nodes (6): File/Document Icon (file.svg), Globe Icon (globe.svg), Next.js Wordmark Logo (next.svg), Next.js Starter Template Assets, Vercel Triangle Logo (vercel.svg), Browser Window Icon (window.svg)

### Community 70 - "npm Scripts"
Cohesion: 0.25
Nodes (8): scripts, build, dev, lint, start, test, test:coverage, test:watch

### Community 71 - "Hero Image Concept"
Cohesion: 0.70
Nodes (5): Hero Image (hero.png), Aether-7 Drone Project - Fuselage Assembly (depicted), Dark Neon Blue-Violet Color Palette, Holographic Translucent UI Panels, System Diagnostics Dashboard Panels (depicted)

### Community 72 - "overrides"
Cohesion: 0.67
Nodes (3): overrides, @tailwindcss/typography, postcss-selector-parser

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 80 - "mediatr"
Cohesion: 0.14
Nodes (6): Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.Features.Tasks.Commands.Delete, Chronic.Application.Features.Dictionary.Commands.Delete, Chronic.Application.Features.Projects.Commands.Delete

### Community 82 - "GetDashboardSummaryQueryHandler"
Cohesion: 0.48
Nodes (3): DashboardSummaryDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler

### Community 83 - "BlogController"
Cohesion: 0.14
Nodes (5): CreateBlogPostDto, SetBlogPostPublishedDto, UpdateBlogPostDto, DeleteBlogPostCommand, BlogController

### Community 86 - "ResetPasswordCommand"
Cohesion: 0.32
Nodes (3): ResetPasswordCommand, ResetPasswordCommandHandler, Chronic.Application.Features.Auth.Commands.ResetPassword

### Community 88 - "ProducesResponseType"
Cohesion: 0.22
Nodes (3): CreateJournalDto, DashboardController, JournalsController

### Community 89 - "Mobil Uygulama Stratejisi"
Cohesion: 0.14
Nodes (13): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 3. Mobil öncesi yapılacak backend işleri, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi, Chronic — Yol Haritası, Faz 0 — Düzen (+5 more)

### Community 90 - "RefreshToken"
Cohesion: 0.12
Nodes (15): RefreshTokens, RefreshToken, ClientType, CreatedAt, ExpiresAt, FamilyId, Id, ReplacedByTokenHash (+7 more)

### Community 93 - "ProblemTitles.For"
Cohesion: 0.19
Nodes (3): CreateNoteDto, UpdateNoteDto, NotesController

### Community 95 - "dashboard/layout.tsx"
Cohesion: 0.19
Nodes (13): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DashboardInner(), DashboardLayout(), isMobileViewport(), navItems (+5 more)

### Community 96 - "EmailService"
Cohesion: 0.15
Nodes (5): ForgotPasswordCommand, ForgotPasswordCommandHandler, IEmailService, EmailService, Chronic.Application.Interfaces.Email

### Community 97 - "DictionaryController.Update"
Cohesion: 0.20
Nodes (3): CreateDictionaryTermDto, UpdateDictionaryTermDto, DictionaryController

### Community 99 - "ExceptionMiddleware"
Cohesion: 0.18
Nodes (3): ExceptionMiddleware, ProblemTitles, SecurityHeadersMiddleware

### Community 100 - "DictionaryTerm"
Cohesion: 0.22
Nodes (7): DictionaryTerm, Category, Definition, Term, UserId, DictionaryTerms, DictionaryRepository

### Community 102 - "CurrentUserDto"
Cohesion: 0.31
Nodes (4): CurrentUserDto, GetCurrentUserQuery, GetCurrentUserQueryHandler, Chronic.Application.Features.Auth.Queries.GetCurrentUser

### Community 103 - "AuthDtos.cs"
Cohesion: 0.20
Nodes (5): ClientTypes, ForgotPasswordDto, LoginDto, RegisterDto, ResetPasswordDto

### Community 104 - "LogoutCommand"
Cohesion: 0.32
Nodes (3): LogoutCommand, LogoutCommandHandler, Chronic.Application.Features.Auth.Commands.Logout

### Community 105 - "Project"
Cohesion: 0.25
Nodes (6): Project, Description, Name, Tasks, UserId, Projects

### Community 109 - "Frontend Stack (Next.js 16, React 19, Tailwind 4)"
Cohesion: 0.50
Nodes (4): Next.js Agent Rules (breaking changes), frontend CLAUDE.md (@AGENTS.md include), Frontend README (create-next-app), Frontend Stack (Next.js 16, React 19, Tailwind 4)

### Community 110 - "2. Sistem Mimarisi (Clean Architecture)"
Cohesion: 0.67
Nodes (3): 2. Sistem Mimarisi (Clean Architecture), B. Infrastructure (Altyapı), C. Presentation (Sunum)

## Ambiguous Edges - Review These
- `Chronic Premium Redesign Prompt` → `Frontend Stack (Next.js 16, React 19, Tailwind 4)`  [AMBIGUOUS]
  docs/prompts/chronic-redesign-prompt.md · relation: references
- `Frontend App Router Structure` → `Frontend Stack (Next.js 16, React 19, Tailwind 4)`  [AMBIGUOUS]
  docs/DOCUMENTATION.md · relation: conceptually_related_to

## Knowledge Gaps
- **131 isolated node(s):** `net10.0`, `MediatR (12.5.0)`, `Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15)`, `Microsoft.NET.Sdk`, `net10.0` (+126 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 586 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **22 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BaseEntity` connect `BaseEntity` to `Mobil Uygulama Stratejisi`, `DictionaryTerm`, `EF Core Migrations Code`, `TaskItem`, `BlogPost`, `Guid`, `Project`, `ApplicationDbContext`, `AuthResult`?**
  _High betweenness centrality (0.349) - this node is a cross-community bridge._
- **What connects `net10.0`, `MediatR (12.5.0)`, `Microsoft.Extensions.DependencyInjection.Abstractions (10.0.15)` to the rest of the system?**
  _131 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `dependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.07692307692307693 - nodes in this community are weakly interconnected._
- **Why does `2. Backend'in şimdiden uyduğu kurallar` connect `Mobil Uygulama Stratejisi` to `BaseEntity`?**
  _High betweenness centrality (0.337) - this node is a cross-community bridge._
- **Should `IRequestHandler` be split into smaller, more focused modules?**
  _Cohesion score 0.05087719298245614 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Chronic Premium Redesign Prompt` and `Frontend Stack (Next.js 16, React 19, Tailwind 4)`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._
- **What is the exact relationship between `Frontend App Router Structure` and `Frontend Stack (Next.js 16, React 19, Tailwind 4)`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._