# Graph Report - app-features-market-research-e64f4d  (2026-12-04)

## Corpus Check
- 277 files · ~71,783 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 9 file(s) not represented in the graph (top: (none) 5, .example 1, .toml 1)

## Summary
- 2082 nodes · 5547 edges · 116 communities (90 shown, 26 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 449 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `7279e9fe`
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
- Task
- Projects/Tasks Controllers
- ProjectDto
- Landing Redesign Prompt
- Dictionary DTOs & Commands
- JournalDto
- Fact
- AI Chat Sidebar
- api
- README Setup Guide
- api.ts
- Neon Postgres Skill
- Program.cs
- TaskRepository
- Button
- Dashboard Page Actions
- utils.ts
- AuthResult
- Note Commands & Handlers
- Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma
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
- Note
- eslint.config.mjs
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- @testing-library/react
- Guid
- IActionResult
- Neon Branching
- Glassmorphism Design System
- Security Policy
- 🛠️ Kurulum
- EF Migration Files
- vitest.config.mts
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
- devDependencies
- JournalEditor.tsx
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
- remark-gfm
- GetDashboardSummaryQueryHandler
- BlogController
- tailwind-merge
- tippy.js
- AuthController.ResetPassword
- IRequest
- HttpGet
- Mobil Uygulama Stratejisi
- RefreshToken
- @tiptap/extension-drag-handle-react
- @types/react-syntax-highlighter@^15.5.13
- NoteDtos.cs
- Infrastructure/DependencyInjection.cs
- notes/page.tsx
- EmailService
- ProducesResponseType
- ProblemTitles.For
- ExceptionMiddleware
- ApplicationDbContext
- SlugHelper.cs
- CurrentUserDto
- AuthDtos.cs
- LogoutCommand
- Project
- NoteChatCommandHandler.Handle
- Application/DependencyInjection.cs
- IAIService
- Frontend Stack (Next.js 16, React 19, Tailwind 4)
- GetDailyRecapQueryHandler.Handle
- ProjectDtos.cs
- Journal
- SummarizeCommand
- ExtractJournalTagsCommand
- SuggestTagsCommand

## God Nodes (most connected - your core abstractions)
1. `cn()` - 47 edges
2. `react` - 40 edges
3. `ApplicationDbContext` - 36 edges
4. `TaskDto` - 36 edges
5. `lucide-react` - 36 edges
6. `ChronicApiFactory` - 35 edges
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
Cohesion: 0.22
Nodes (5): AIResponseDto, EvaluateJournalCommandHandler, ExplainCodeCommandHandler, ExtractJournalTagsCommandHandler, SuggestTagsCommandHandler

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.10
Nodes (32): BlogLayout(), metadata, CTASection(), Home(), HowItWorks(), features, Features(), Footer() (+24 more)

### Community 5 - "IRequestHandler"
Cohesion: 0.11
Nodes (16): TaskDto, DeleteDictionaryTermCommandHandler, CreateTaskCommand, CreateTaskCommandHandler, DeleteTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler, UpdateTaskCommand (+8 more)

### Community 6 - "next"
Cohesion: 0.12
Nodes (34): nextConfig, securityHeaders, PublicBlogPage(), BlogPostPage(), EditBlogPostPage(), handleSave(), NewBlogPostInner(), handleSave() (+26 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "Task"
Cohesion: 0.14
Nodes (12): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler, GetAllNotesQuery (+4 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.10
Nodes (13): Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Features.Tasks.Commands.Delete, Chronic.Application.Interfaces.Projects (+5 more)

### Community 10 - "ProjectDto"
Cohesion: 0.12
Nodes (11): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, DeleteProjectCommand, DeleteProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery (+3 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "Dictionary DTOs & Commands"
Cohesion: 0.15
Nodes (9): DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, UpdateDictionaryTermCommand, UpdateDictionaryTermCommandHandler, GetAllDictionaryTermsQuery, GetAllDictionaryTermsQueryHandler, IDictionaryRepository (+1 more)

### Community 13 - "JournalDto"
Cohesion: 0.09
Nodes (19): CreateJournalDto, JournalDto, CreateJournalCommand, CreateJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery, GetAllJournalsQueryHandler (+11 more)

### Community 14 - "Fact"
Cohesion: 0.07
Nodes (18): AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, OwnershipFixture, Anonymous (+10 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.15
Nodes (21): AIChatSidebar(), applyProposal(), ask(), handleExplainCode(), handleImprove(), handleSummarize(), rejectProposal(), send() (+13 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.13
Nodes (16): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, Backend, Chronic, Dashboard Module (Recharts activity charts), Frontend, Journal Module (mood entries), Notes Module (TipTap editor) (+8 more)

### Community 18 - "api.ts"
Cohesion: 0.09
Nodes (24): RFC-7807, Note, NoteEditPage(), parseContent(), NewNotePage(), CATEGORIES, EditorCanvas(), handleSuggest() (+16 more)

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 20 - "Program.cs"
Cohesion: 0.20
Nodes (4): NotificationHub, RateLimitPolicies, Chronic.Persistence, Chronic.WebAPI.Hubs

### Community 22 - "Button"
Cohesion: 0.18
Nodes (14): ForgotPasswordPage(), LoginPage(), handleLogin(), validateForm(), RegisterPage(), handleRegister(), validateForm(), ResetPasswordForm() (+6 more)

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.08
Nodes (24): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+16 more)

### Community 24 - "utils.ts"
Cohesion: 0.14
Nodes (13): DragHandleMenu(), MenuItem(), ITEMS, SlashCommand, Divider(), MenuBtn(), RichTextEditor, RichTextEditorProps (+5 more)

### Community 25 - "AuthResult"
Cohesion: 0.17
Nodes (12): AuthResult, ClientInfo, ForgotPasswordCommandHandler, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand (+4 more)

### Community 26 - "Note Commands & Handlers"
Cohesion: 0.13
Nodes (9): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Dashboard.Queries, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.DTOs.Dashboard, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update (+1 more)

### Community 27 - "Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma"
Cohesion: 0.11
Nodes (17): 1. Yönetici Özeti, 2. Rakip Haritası, 3. En Sık Tercih Edilen / En Sevilen Özellikler, 4. Kullanıcıların Para Ödemeye Hazır Olduğu Özellikler, 5. En Sık İstenen Ama Olmayan (veya Kötü Yapılan) Özellikler, 6.1 Ana farklılaştırıcı: "Bağlantılı yaşam verisi" + AI içgörü, 6.2 Türkçe öncelikli deneyim, 6.3 "Hızlı ve güvenilir" konumlandırması (+9 more)

### Community 28 - "Dashboard Charts Query"
Cohesion: 0.21
Nodes (6): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository

### Community 29 - "AI Note Commands"
Cohesion: 0.13
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 30 - "Auth Commands & Handlers"
Cohesion: 0.11
Nodes (9): Chronic.Application.Features.Auth.Queries.GetCurrentUser, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Features.Auth.Commands.Logout, Chronic.Application.Interfaces.Auth (+1 more)

### Community 31 - "List"
Cohesion: 0.26
Nodes (5): BlogPostListItemDto, GetMyBlogPostsQuery, GetMyBlogPostsQueryHandler, GetPublishedBlogPostsQuery, GetPublishedBlogPostsQueryHandler

### Community 32 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.07
Nodes (25): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+17 more)

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "package.json"
Cohesion: 0.11
Nodes (17): class-variance-authority@^0.7.1, @radix-ui/react-slot@^1.5.0, react-dom@19.3.1, react-markdown@^10.1.0, react-syntax-highlighter@^16.1.2, @tiptap/pm@^3.35.1, @tiptap/suggestion@^3.35.1, name (+9 more)

### Community 35 - "Repositories & DbContext"
Cohesion: 0.16
Nodes (9): RefreshTokenRevokeReasons, TestDbContextFactory, Chronic.Persistence.Contexts, Chronic.Persistence.Repositories, Chronic.Persistence.Identity, Chronic.Application.Interfaces.Dashboard, Chronic.Persistence.Services, Chronic.Tests (+1 more)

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

### Community 42 - "Note"
Cohesion: 0.22
Nodes (9): Note, Category, Content, IsPinned, ParentId, Tags, Title, UserId (+1 more)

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

### Community 48 - "Guid"
Cohesion: 0.10
Nodes (15): BlogPostDto, BlogPostRules, CreateBlogPostCommandHandler, SetBlogPostPublishedCommand, SetBlogPostPublishedCommandHandler, UpdateBlogPostCommand, UpdateBlogPostCommandHandler, GetBlogPostByIdQuery (+7 more)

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
Cohesion: 0.14
Nodes (6): DependencyInjection, ApplicationUser, FirstName, LastName, ProfilePictureUrl, AuthService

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
Cohesion: 0.13
Nodes (10): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, Tag, ColorHex, Name (+2 more)

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 62 - "HttpPost"
Cohesion: 0.13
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

### Community 67 - "JournalEditor.tsx"
Cohesion: 0.20
Nodes (13): EditJournalPage(), JournalEntry, NewJournalPage(), extractPlainText(), walk(), JournalEditor(), handleAIEvaluate(), handleSave() (+5 more)

### Community 68 - "Chronic.Application.DTOs.Dictionary"
Cohesion: 0.19
Nodes (6): Chronic.Application.Features.Dictionary.Queries.GetAll, Chronic.Application.Features.Dictionary.Commands.Update, Chronic.Application.Features.Dictionary.Commands.Create, Chronic.Application.Interfaces.Dictionary, Chronic.Application.DTOs.Dictionary, Chronic.Application.Features.Dictionary.Commands.Delete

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

### Community 82 - "GetDashboardSummaryQueryHandler"
Cohesion: 0.43
Nodes (3): DashboardSummaryDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler

### Community 83 - "BlogController"
Cohesion: 0.11
Nodes (7): CreateBlogPostDto, SetBlogPostPublishedDto, UpdateBlogPostDto, CreateBlogPostCommand, DeleteBlogPostCommand, DeleteBlogPostCommandHandler, BlogController

### Community 87 - "IRequest"
Cohesion: 0.18
Nodes (5): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, EvaluateJournalCommand, ExplainCodeCommand, AIController

### Community 88 - "HttpGet"
Cohesion: 0.18
Nodes (3): DeleteJournalCommand, DeleteJournalCommandHandler, JournalsController

### Community 89 - "Mobil Uygulama Stratejisi"
Cohesion: 0.14
Nodes (13): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 3. Mobil öncesi yapılacak backend işleri, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi, Chronic — Yol Haritası, Faz 0 — Düzen (+5 more)

### Community 90 - "RefreshToken"
Cohesion: 0.13
Nodes (14): RefreshTokens, RefreshToken, ClientType, CreatedAt, ExpiresAt, FamilyId, Id, ReplacedByTokenHash (+6 more)

### Community 94 - "Infrastructure/DependencyInjection.cs"
Cohesion: 0.14
Nodes (4): DependencyInjection, Chronic.IntegrationTests, Chronic.Infrastructure, Chronic.Infrastructure.Services

### Community 95 - "notes/page.tsx"
Cohesion: 0.13
Nodes (17): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DictionaryTerm, DashboardInner(), DashboardLayout(), isMobileViewport() (+9 more)

### Community 96 - "EmailService"
Cohesion: 0.33
Nodes (3): IEmailService, EmailService, Chronic.Application.Interfaces.Email

### Community 97 - "ProducesResponseType"
Cohesion: 0.13
Nodes (5): CreateDictionaryTermDto, UpdateDictionaryTermDto, ForgotPasswordCommand, DeleteDictionaryTermCommand, DictionaryController

### Community 98 - "ProblemTitles.For"
Cohesion: 0.12
Nodes (3): DashboardController, NotesController, ProjectsController

### Community 99 - "ExceptionMiddleware"
Cohesion: 0.18
Nodes (3): ExceptionMiddleware, ProblemTitles, SecurityHeadersMiddleware

### Community 100 - "ApplicationDbContext"
Cohesion: 0.15
Nodes (7): DictionaryTerm, Category, Definition, Term, UserId, ApplicationDbContext, DictionaryTerms

### Community 102 - "CurrentUserDto"
Cohesion: 0.46
Nodes (3): CurrentUserDto, GetCurrentUserQuery, GetCurrentUserQueryHandler

### Community 103 - "AuthDtos.cs"
Cohesion: 0.20
Nodes (5): ClientTypes, ForgotPasswordDto, LoginDto, RegisterDto, ResetPasswordDto

### Community 105 - "Project"
Cohesion: 0.25
Nodes (6): Project, Description, Name, Tasks, UserId, Projects

### Community 106 - "NoteChatCommandHandler.Handle"
Cohesion: 0.24
Nodes (4): AIChatTurnDto, AINoteChatRequestDto, NoteChatCommand, NoteChatCommandHandler

### Community 109 - "Frontend Stack (Next.js 16, React 19, Tailwind 4)"
Cohesion: 0.50
Nodes (4): Next.js Agent Rules (breaking changes), frontend CLAUDE.md (@AGENTS.md include), Frontend README (create-next-app), Frontend Stack (Next.js 16, React 19, Tailwind 4)

### Community 110 - "GetDailyRecapQueryHandler.Handle"
Cohesion: 0.30
Nodes (4): DailyRecapDto, DailyRecapItem, GetDailyRecapQuery, GetDailyRecapQueryHandler

### Community 111 - "ProjectDtos.cs"
Cohesion: 0.18
Nodes (5): CreateProjectDto, CreateTaskDto, UpdateProjectDto, UpdateTaskDto, UpdateTaskStatusDto

### Community 112 - "Journal"
Cohesion: 0.25
Nodes (7): Journal, Content, Mood, Tags, Title, UserId, Journals

### Community 113 - "SummarizeCommand"
Cohesion: 0.33
Nodes (3): AISummarizeRequestDto, SummarizeCommand, SummarizeCommandHandler

## Ambiguous Edges - Review These
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Frontend App Router Structure`  [AMBIGUOUS]
  docs/DOCUMENTATION.md · relation: conceptually_related_to
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Chronic Premium Redesign Prompt`  [AMBIGUOUS]
  docs/prompts/chronic-redesign-prompt.md · relation: references

## Knowledge Gaps
- **131 isolated node(s):** `Category`, `Definition`, `Term`, `UserId`, `Description` (+126 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 601 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **26 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BaseEntity` connect `BaseEntity` to `Mobil Uygulama Stratejisi`, `ApplicationDbContext`, `EF Core Migrations Code`, `TaskItem`, `BlogPost`, `Project`, `Note`, `Guid`, `Journal`, `AuthResult`?**
  _High betweenness centrality (0.357) - this node is a cross-community bridge._
- **What connects `Category`, `Definition`, `Term` to the rest of the system?**
  _131 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `dependencies` be split into smaller, more focused modules?**
  _Cohesion score 0.07692307692307693 - nodes in this community are weakly interconnected._
- **Why does `2. Backend'in şimdiden uyduğu kurallar` connect `Mobil Uygulama Stratejisi` to `BaseEntity`?**
  _High betweenness centrality (0.347) - this node is a cross-community bridge._
- **Should `CI Workflow Pipeline` be split into smaller, more focused modules?**
  _Cohesion score 0.0467687074829932 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._