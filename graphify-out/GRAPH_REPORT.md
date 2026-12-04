# Graph Report - app-features-market-research-e64f4d  (2026-12-04)

## Corpus Check
- 280 files · ~73,381 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 9 file(s) not represented in the graph (top: (none) 5, .example 1, .toml 1)

## Summary
- 2138 nodes · 5658 edges · 116 communities (90 shown, 26 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 447 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `6a17637a`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- dependencies
- AIResponseDto
- CI Workflow Pipeline
- Dashboard UI & React Libs
- DeleteNoteCommand
- IRequestHandler
- next
- .NET Solution Projects
- NoteDto
- Projects/Tasks Controllers
- ProjectDto
- Landing Redesign Prompt
- DictionaryTermDto
- JournalDto
- Fact
- AI Chat Sidebar
- api
- README Setup Guide
- api.ts
- Neon Postgres Skill
- Program.cs
- TaskRepository
- api.ts
- Dashboard Page Actions
- RichTextEditor.tsx
- AuthResult
- Infrastructure/DependencyInjection.cs
- Persistence/DependencyInjection.cs
- Dashboard Charts Query
- AI Note Commands
- Auth Commands & Handlers
- List
- Chronic - Teknik Dökümantasyon 📚
- TypeScript Config
- package.json
- Repositories & DbContext
- ApplicationDbContext
- EF Core Migrations Code
- journal/page.tsx
- BlogPost
- Launch Settings
- tasks/page.tsx
- devDependencies
- eslint.config.mjs
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma
- Guid
- IActionResult
- package.json
- Glassmorphism Design System
- Security Policy
- dictionary/page.tsx
- EF Migration Files
- JournalEditor.tsx
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- Chronic.Application.DTOs.Blog
- BaseEntity
- AGENTS.md Sections
- HttpPost
- AuthController.cs
- Editor Block Types
- updates
- JournalsController.Update
- Chronic.Application.DTOs.Notes
- NoteRepository
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- AuthController.ForgotPassword
- Frontend README
- Note
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- TaskItem
- Security Policy
- Project Rules & Standards (BMG)
- BlogController
- Journal
- GetDashboardSummaryQueryHandler
- AuthController.ResetPassword
- IActionResult
- ProducesResponseType
- Mobil Uygulama Stratejisi
- RefreshToken
- JournalsController.Delete
- DeleteProjectCommand
- Guid
- Infrastructure/DependencyInjection.cs
- DictionaryTerm
- GetDashboardSummaryQuery.cs
- Chronic.Domain.Common
- eslint.config.mjs
- ExceptionMiddleware
- NotificationHub.cs
- SlugHelper.cs
- CurrentUserDto
- AuthDtos.cs
- @testing-library/react
- vitest.config.mts
- Application/DependencyInjection.cs
- overrides
- Frontend Stack (Next.js 16, React 19, Tailwind 4)
- @dnd-kit/utilities@^3.2.2
- remark-gfm
- tailwind-merge
- tippy.js
- @tiptap/extension-drag-handle-react
- @types/react-syntax-highlighter@^15.5.13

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
- `2. Yeni migration oluşturma` --references--> `ApplicationDbContext`  [INFERRED]
  docs/MIGRATIONS.md → Backend/src/Infrastructure/Persistence/Contexts/ApplicationDbContext.cs
- `2. Backend'in şimdiden uyduğu kurallar` --references--> `BaseEntity`  [INFERRED]
  docs/MOBILE.md → Backend/src/Core/Domain/Common/BaseEntity.cs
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

## Communities (116 total, 26 thin omitted)

### Community 0 - "dependencies"
Cohesion: 0.08
Nodes (26): dependencies, axios@^1.20.0, clsx@^2.1.1, date-fns@^4.1.0, @dnd-kit/core@^6.3.1, @dnd-kit/sortable@^10.0.0, framer-motion@^14.14.0, geist@^1.9.2 (+18 more)

### Community 1 - "AIResponseDto"
Cohesion: 0.07
Nodes (17): AIChatTurnDto, AIResponseDto, DailyRecapItem, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExplainCodeCommand, ExplainCodeCommandHandler, ExtractJournalTagsCommand (+9 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.10
Nodes (31): BlogLayout(), metadata, CTASection(), Home(), HowItWorks(), features, Features(), Footer() (+23 more)

### Community 4 - "DeleteNoteCommand"
Cohesion: 0.13
Nodes (7): BlogPostRules, CreateBlogPostCommandHandler, DeleteBlogPostCommand, DeleteBlogPostCommandHandler, UpdateBlogPostCommandHandler, IBlogRepository, Chronic.Application.Features.Blog

### Community 5 - "IRequestHandler"
Cohesion: 0.13
Nodes (11): TaskDto, CreateTaskCommand, CreateTaskCommandHandler, DeleteTaskCommandHandler, ToggleTaskCommandHandler, UpdateTaskCommand, UpdateTaskCommandHandler, UpdateTaskStatusCommandHandler (+3 more)

### Community 6 - "next"
Cohesion: 0.13
Nodes (33): PublicBlogPage(), BlogPostPage(), EditBlogPostPage(), handleSave(), NewBlogPostInner(), handleSave(), NewBlogPostPage(), NoteSummary (+25 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "NoteDto"
Cohesion: 0.11
Nodes (10): CreateNoteDto, NoteDto, UpdateNoteDto, CreateNoteCommand, CreateNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler, GetAllNotesQuery (+2 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.12
Nodes (12): Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Features.Tasks.Commands.Delete, Chronic.Application.Interfaces.Projects, Chronic.Application.Features.Tasks.Commands.Create (+4 more)

### Community 10 - "ProjectDto"
Cohesion: 0.15
Nodes (9): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler, IProjectRepository (+1 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "DictionaryTermDto"
Cohesion: 0.07
Nodes (19): CreateDictionaryTermDto, DictionaryTermDto, UpdateDictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, DeleteDictionaryTermCommand, DeleteDictionaryTermCommandHandler, UpdateDictionaryTermCommand (+11 more)

### Community 13 - "JournalDto"
Cohesion: 0.19
Nodes (10): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery, GetAllJournalsQueryHandler, GetJournalByIdQuery (+2 more)

### Community 14 - "Fact"
Cohesion: 0.06
Nodes (23): JournalRepository, TaskRepository, AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B (+15 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.08
Nodes (37): RFC-7807, AIChatSidebar(), applyProposal(), ask(), handleExplainCode(), handleImprove(), handleSummarize(), rejectProposal() (+29 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.10
Nodes (21): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, Backend, Chronic, Dashboard Module (Recharts activity charts) (+13 more)

### Community 18 - "api.ts"
Cohesion: 0.09
Nodes (9): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AIExtractJournalTagsRequestDto, AINoteChatRequestDto, AISuggestTagsRequestDto, AISummarizeRequestDto, DailyRecapDto, GetDailyRecapQuery (+1 more)

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 21 - "TaskRepository"
Cohesion: 0.16
Nodes (7): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Interfaces.Journals, Chronic.Application.Features.Journals.Queries.GetById, Chronic.Application.Features.Journals.Commands.Create

### Community 22 - "api.ts"
Cohesion: 0.08
Nodes (31): nextConfig, securityHeaders, Note, NoteEditPage(), handleSuggestTags(), parseContent(), NewNotePage(), handleSuggestTags() (+23 more)

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.08
Nodes (25): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+17 more)

### Community 24 - "RichTextEditor.tsx"
Cohesion: 0.15
Nodes (13): DragHandleMenu(), MenuItem(), ITEMS, SlashCommand, Divider(), MenuBtn(), RichTextEditor, RichTextEditorProps (+5 more)

### Community 25 - "AuthResult"
Cohesion: 0.16
Nodes (9): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand, RegisterCommandHandler (+1 more)

### Community 26 - "Infrastructure/DependencyInjection.cs"
Cohesion: 0.10
Nodes (7): IEmailService, DependencyInjection, EmailService, Chronic.Application.Common, Chronic.Infrastructure, Chronic.Infrastructure.Services, Chronic.Application.Interfaces.Email

### Community 27 - "Persistence/DependencyInjection.cs"
Cohesion: 0.36
Nodes (3): Chronic.Persistence, Chronic.Persistence.Identity, Chronic.Persistence.Services

### Community 28 - "Dashboard Charts Query"
Cohesion: 0.24
Nodes (6): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository

### Community 29 - "AI Note Commands"
Cohesion: 0.13
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.11
Nodes (9): Chronic.Application.Features.Auth.Queries.GetCurrentUser, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Features.Auth.Commands.Logout, Chronic.Application.Interfaces.Auth (+1 more)

### Community 31 - "List"
Cohesion: 0.24
Nodes (5): BlogPostListItemDto, GetMyBlogPostsQuery, GetMyBlogPostsQueryHandler, GetPublishedBlogPostsQuery, GetPublishedBlogPostsQueryHandler

### Community 32 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.07
Nodes (25): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+17 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "package.json"
Cohesion: 0.14
Nodes (6): DeleteTaskCommand, ToggleTaskCommand, UpdateTaskStatusCommand, GetAllTasksByUserQuery, GetTasksByProjectQuery, TasksController

### Community 35 - "Repositories & DbContext"
Cohesion: 0.25
Nodes (5): TestDbContextFactory, Chronic.Persistence.Contexts, Chronic.Persistence.Repositories, Chronic.Tests, Chronic.Domain.Entities

### Community 36 - "ApplicationDbContext"
Cohesion: 0.20
Nodes (7): Project, Description, Name, Tasks, UserId, ApplicationDbContext, Projects

### Community 37 - "EF Core Migrations Code"
Cohesion: 0.11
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

### Community 42 - "devDependencies"
Cohesion: 0.09
Nodes (22): devDependencies, jsdom@^31.0.1, tailwindcss@^4, @tailwindcss/postcss@^4, @testing-library/dom@^10.4.2, @testing-library/user-event@^14.6.14, @types/node@^22.20.7, @types/react@^19 (+14 more)

### Community 44 - "session.ts"
Cohesion: 0.08
Nodes (43): metadata, RootLayout(), ConfirmProvider(), AuthContext, AuthContextType, AuthMessage, AuthProvider(), openAuthChannel() (+35 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (11): Connection Pooling (PgBouncer), Instant Restore / Time Travel, Neon Admin API (REST, TypeScript SDK, Python SDK), Neon CLI (neonctl), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, IP Allow Lists (+3 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.22
Nodes (7): POST /api/AI/chat, AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist, Docker Hardening (localhost ports, non-root)

### Community 47 - "Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma"
Cohesion: 0.11
Nodes (17): 1. Yönetici Özeti, 2. Rakip Haritası, 3. En Sık Tercih Edilen / En Sevilen Özellikler, 4. Kullanıcıların Para Ödemeye Hazır Olduğu Özellikler, 5. En Sık İstenen Ama Olmayan (veya Kötü Yapılan) Özellikler, 6.1 Ana farklılaştırıcı: "Bağlantılı yaşam verisi" + AI içgörü, 6.2 Türkçe öncelikli deneyim, 6.3 "Hızlı ve güvenilir" konumlandırması (+9 more)

### Community 48 - "Guid"
Cohesion: 0.14
Nodes (8): BlogPostDto, SetBlogPostPublishedCommandHandler, GetBlogPostByIdQuery, GetBlogPostByIdQueryHandler, GetBlogPostBySlugQuery, GetBlogPostBySlugQueryHandler, BlogRepository, Active

### Community 49 - "IActionResult"
Cohesion: 0.18
Nodes (5): CreateProjectDto, CreateTaskDto, UpdateProjectDto, UpdateTaskDto, UpdateTaskStatusDto

### Community 50 - "package.json"
Cohesion: 0.11
Nodes (17): class-variance-authority@^0.7.1, @radix-ui/react-slot@^1.5.0, react-dom@19.3.1, react-markdown@^10.1.0, react-syntax-highlighter@^16.1.2, @tiptap/pm@^3.35.1, @tiptap/suggestion@^3.35.1, name (+9 more)

### Community 51 - "Glassmorphism Design System"
Cohesion: 0.12
Nodes (16): Redesign Color Palette (electric purple + mint), Framer Motion Patterns, Landing Page Redesign (hero, bento, pricing), Micro-interactions, Chronic Premium Redesign Prompt, Typography (Instrument Serif, Geist, JetBrains Mono), Always Do First, Anti-Generic Guardrails (+8 more)

### Community 52 - "Security Policy"
Cohesion: 0.22
Nodes (4): AuthContext (Frontend), Frontend App Router Structure, JWT Auth, JWT Auth + Password Reset (Resend)

### Community 53 - "dictionary/page.tsx"
Cohesion: 0.19
Nodes (13): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DictionaryTerm, DashboardInner(), DashboardLayout(), isMobileViewport() (+5 more)

### Community 55 - "JournalEditor.tsx"
Cohesion: 0.21
Nodes (12): EditJournalPage(), JournalEntry, NewJournalPage(), extractPlainText(), walk(), JournalEditor(), handleAIEvaluate(), handleSave() (+4 more)

### Community 56 - "AuthService"
Cohesion: 0.16
Nodes (5): ApplicationUser, FirstName, LastName, ProfilePictureUrl, AuthService

### Community 57 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.18
Nodes (4): AccessTokenResult, IJwtService, JwtService, JwtServiceTests

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 59 - "Chronic.Application.DTOs.Blog"
Cohesion: 0.13
Nodes (10): Chronic.Application.Features.Blog.Commands.SetPublished, Chronic.Application.Interfaces.Blog, Chronic.Application.Features.Blog.Queries.GetPublished, Chronic.Application.Features.Blog.Commands.Update, Chronic.Application.Features.Blog.Queries.GetById, Chronic.Application.Features.Blog.Queries.GetMine, Chronic.Application.DTOs.Blog, Chronic.Application.Features.Blog.Queries.GetBySlug (+2 more)

### Community 60 - "BaseEntity"
Cohesion: 0.20
Nodes (9): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, Tag, ColorHex, Name (+1 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 62 - "HttpPost"
Cohesion: 0.19
Nodes (3): AuthResponseDto, RefreshTokenRequestDto, AuthController

### Community 63 - "AuthController.cs"
Cohesion: 0.34
Nodes (3): ProblemTitles, Chronic.WebAPI.Controllers, Chronic.WebAPI.Middleware

### Community 64 - "Editor Block Types"
Cohesion: 0.29
Nodes (4): Block, BlockType, createBlock(), parseContent()

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 67 - "Chronic.Application.DTOs.Notes"
Cohesion: 0.21
Nodes (6): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update, Chronic.Application.DTOs.Notes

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

### Community 74 - "Note"
Cohesion: 0.22
Nodes (9): Note, Category, Content, IsPinned, ParentId, Tags, Title, UserId (+1 more)

### Community 80 - "TaskItem"
Cohesion: 0.22
Nodes (9): TaskItem, Description, DueDate, Priority, Project, ProjectId, Status, Title (+1 more)

### Community 81 - "Security Policy"
Cohesion: 0.25
Nodes (9): API Modules (Auth, Dashboard, Projects, Tasks, Notes, AI), Core Layer (Domain + Application), Presentation Layer (WebAPI Controllers), Chronic Technical Documentation, Dependabot, gitleaks CI Secret Scanning, Leaked Secret Response Procedure, Rate Limiting (Auth 10/min/IP, AI 20/min/user) (+1 more)

### Community 82 - "Project Rules & Standards (BMG)"
Cohesion: 0.29
Nodes (5): Glassmorphism Design System, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), Glassmorphism Spec, Backend Stack (.NET 8, EF Core 8, Identity, Redis, xUnit)

### Community 83 - "BlogController"
Cohesion: 0.14
Nodes (7): CreateBlogPostDto, SetBlogPostPublishedDto, UpdateBlogPostDto, CreateBlogPostCommand, SetBlogPostPublishedCommand, UpdateBlogPostCommand, BlogController

### Community 84 - "Journal"
Cohesion: 0.25
Nodes (7): Journal, Content, Mood, Tags, Title, UserId, Journals

### Community 85 - "GetDashboardSummaryQueryHandler"
Cohesion: 0.48
Nodes (3): DashboardSummaryDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler

### Community 86 - "AuthController.ResetPassword"
Cohesion: 0.17
Nodes (6): ForgotPasswordCommandHandler, LogoutCommand, LogoutCommandHandler, ResetPasswordCommand, ResetPasswordCommandHandler, IAuthService

### Community 89 - "Mobil Uygulama Stratejisi"
Cohesion: 0.14
Nodes (13): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 3. Mobil öncesi yapılacak backend işleri, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi, Chronic — Yol Haritası, Faz 0 — Düzen (+5 more)

### Community 90 - "RefreshToken"
Cohesion: 0.12
Nodes (15): RefreshTokens, RefreshToken, ClientType, CreatedAt, ExpiresAt, FamilyId, Id, ReplacedByTokenHash (+7 more)

### Community 93 - "Guid"
Cohesion: 0.17
Nodes (6): DeleteNoteCommand, DeleteNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, INoteRepository, Chronic.Application.Features.Notes.Commands.Delete

### Community 95 - "DictionaryTerm"
Cohesion: 0.29
Nodes (6): DictionaryTerm, Category, Definition, Term, UserId, DictionaryTerms

### Community 96 - "GetDashboardSummaryQuery.cs"
Cohesion: 0.47
Nodes (3): Chronic.Application.Features.Dashboard.Queries, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 98 - "eslint.config.mjs"
Cohesion: 0.33
Nodes (5): eslintConfig, eslint@^9, eslint-config-next@16.4.6, eslint, eslint-config-next

### Community 99 - "ExceptionMiddleware"
Cohesion: 0.14
Nodes (4): AIServiceException, IsNotConfigured, ExceptionMiddleware, SecurityHeadersMiddleware

### Community 101 - "SlugHelper.cs"
Cohesion: 0.12
Nodes (3): SlugHelper, TurkishValidation, TurkishMetadataProvider

### Community 102 - "CurrentUserDto"
Cohesion: 0.39
Nodes (3): CurrentUserDto, GetCurrentUserQuery, GetCurrentUserQueryHandler

### Community 103 - "AuthDtos.cs"
Cohesion: 0.20
Nodes (5): ClientTypes, ForgotPasswordDto, LoginDto, RegisterDto, ResetPasswordDto

### Community 104 - "@testing-library/react"
Cohesion: 0.40
Nodes (4): @testing-library/jest-dom@^8.0.0, @testing-library/react@^16.3.3, @testing-library/jest-dom, @testing-library/react

### Community 107 - "Application/DependencyInjection.cs"
Cohesion: 0.22
Nodes (3): DependencyInjection, DependencyInjection, Chronic.Application

### Community 108 - "overrides"
Cohesion: 0.67
Nodes (3): overrides, @tailwindcss/typography, postcss-selector-parser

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
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 623 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **26 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BaseEntity` connect `BaseEntity` to `Mobil Uygulama Stratejisi`, `Chronic.Domain.Common`, `ApplicationDbContext`, `IRequestHandler`, `BlogPost`, `Note`, `TaskItem`, `Journal`, `AuthResult`, `Guid`, `DictionaryTerm`?**
  _High betweenness centrality (0.371) - this node is a cross-community bridge._
- **What connects `IsNotConfigured`, `Category`, `Definition` to the rest of the system?**
  _132 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `dependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.07692307692307693 - nodes in this community are weakly interconnected._
- **Why does `2. Backend'in şimdiden uyduğu kurallar` connect `Mobil Uygulama Stratejisi` to `BaseEntity`?**
  _High betweenness centrality (0.363) - this node is a cross-community bridge._
- **Should `AIResponseDto` be split into smaller, more focused modules?**
  _Cohesion score 0.06531986531986532 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._