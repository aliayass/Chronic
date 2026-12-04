# Graph Report - app-features-market-research-e64f4d  (2026-12-04)

## Corpus Check
- 290 files · ~77,104 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 10 file(s) not represented in the graph (top: (none) 5, .example 1, .toml 1)

## Summary
- 2291 nodes · 5997 edges · 101 communities (77 shown, 24 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 456 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `c3ec541d`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- package.json
- Chronic.Application.DTOs.AI
- CI Workflow Pipeline
- SettingsPage
- getApiErrorMessage
- IRequestHandler
- RefreshToken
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
- GetDailyRecapQueryHandler.Handle
- Neon Postgres Skill
- AuthController.cs
- Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma
- ControllerBase
- Dashboard Page Actions
- RichTextEditor.tsx
- AuthResult
- microsoft_entityframeworkcore
- DictionaryController.cs
- DashboardChartsDto
- AIResponseDto
- Chronic.Application.Interfaces.Auth
- DictionaryController.cs
- Persistence/DependencyInjection.cs
- TypeScript Config
- IActionResult
- TaskRepository
- pricing.test.ts
- Guid
- AIServiceException
- ApplicationDbContext
- Launch Settings
- tasks/page.tsx
- DeleteProjectCommand
- CancellationToken
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma
- NoteRepository
- ProjectsController.Update
- RefreshToken
- Glassmorphism Design System
- Security Policy
- TurkishIdentityErrorDescriber
- Chronic.Persistence.Contexts
- NoteChatCommandHandler.Handle
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- ChronicApiFactory.ConfigureWebHost
- SetNoteSharingCommand
- AGENTS.md Sections
- HttpPost
- Program.cs
- DependencyInjection.AddPersistenceServices
- updates
- Güvenlik
- journal/page.tsx
- package.json
- Next.js Starter Icons
- npm Scripts
- Hero Image Concept
- Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma
- Frontend README
- Security Policy
- Validation Rules
- Frontend Agent Notes
- PostCSS Config
- Password & Lockout Policy
- AuthController.ResetPassword
- SlashCommand.tsx
- AuthController.cs
- Note
- TaskItem
- PlainText
- pricing.test.ts
- SearchService.SearchAsync
- ProducesResponseType
- BaseEntity
- DeleteNoteCommand
- pricing.test.ts
- ProblemTitles.For
- Infrastructure/DependencyInjection.cs
- ExplainCodeCommand
- ExceptionMiddleware
- SlugHelper.cs
- AuthDtos.cs
- Frontend Stack (Next.js 16, React 19, Tailwind 4)

## God Nodes (most connected - your core abstractions)
1. `cn()` - 42 edges
2. `ChronicApiFactory` - 41 edges
3. `TaskDto` - 41 edges
4. `react` - 37 edges
5. `lucide-react` - 34 edges
6. `NoteDto` - 33 edges
7. `SessionTests` - 31 edges
8. `ApplicationDbContext` - 31 edges
9. `getApiErrorMessage()` - 30 edges
10. `Chronic.Application.DTOs.Projects` - 28 edges

## Surprising Connections (you probably didn't know these)
- `2. Yeni migration oluşturma` --references--> `ApplicationDbContext`  [INFERRED]
  docs/MIGRATIONS.md → Backend/src/Infrastructure/Persistence/Contexts/ApplicationDbContext.cs
- `1. Kararlar` --references--> `parseJournalContent()`  [INFERRED]
  docs/MOBILE.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 1 — Teknik temel` --references--> `parseJournalContent()`  [INFERRED]
  docs/ROADMAP.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 2.5 — Ürün odağı (web'i tamamlama)` --references--> `RemoveBlogAndTags`  [INFERRED]
  docs/ROADMAP.md → Backend/src/Infrastructure/Persistence/Migrations/20261204125819_RemoveBlogAndTags.Designer.cs
- `Faz 2.5 — Ürün odağı (web'i tamamlama)` --references--> `AddNoteSharing`  [INFERRED]
  docs/ROADMAP.md → Backend/src/Infrastructure/Persistence/Migrations/20261204154048_AddNoteSharing.Designer.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (101 total, 24 thin omitted)

### Community 0 - "package.json"
Cohesion: 0.03
Nodes (80): eslintConfig, dependencies, axios@^1.20.0, class-variance-authority@^0.7.1, clsx@^2.1.1, date-fns@^4.1.0, @dnd-kit/core@^6.3.1, framer-motion@^14.14.0 (+72 more)

### Community 1 - "Chronic.Application.DTOs.AI"
Cohesion: 0.07
Nodes (23): AccountExportDto, AccountProfileDto, ChangePasswordDto, DeleteAccountDto, ExportDictionaryTermDto, ExportJournalDto, ExportNoteDto, ExportProjectDto (+15 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "SettingsPage"
Cohesion: 0.15
Nodes (15): Section(), SettingsPage(), handleDelete(), handleExport(), handlePassword(), handleProfile(), RegisterPage(), handleRegister() (+7 more)

### Community 4 - "getApiErrorMessage"
Cohesion: 0.07
Nodes (39): EditJournalPage(), JournalEntry, NewJournalPage(), Note, NoteEditPage(), handleSuggestTags(), NewNotePage(), handleSuggestTags() (+31 more)

### Community 5 - "IRequestHandler"
Cohesion: 0.11
Nodes (17): AuthResponseDto, TaskDto, CreateTaskCommand, CreateTaskCommandHandler, MoveTaskCommand, MoveTaskCommandHandler, ToggleTaskCommand, ToggleTaskCommandHandler (+9 more)

### Community 6 - "RefreshToken"
Cohesion: 0.15
Nodes (9): Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.ExplainCode, Chronic.Application.Features.AI.Commands.SuggestTags, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags (+1 more)

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "NoteDto"
Cohesion: 0.13
Nodes (12): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler, GetAllNotesQuery (+4 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.11
Nodes (13): Chronic.Application.Features.Tasks.Commands.Move, Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus, Chronic.Application.Features.Tasks.Commands.Delete, Chronic.Application.Interfaces.Projects (+5 more)

### Community 10 - "ProjectDto"
Cohesion: 0.14
Nodes (10): ProjectDto, CreateProjectCommand, CreateProjectCommandHandler, DeleteProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler (+2 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "DictionaryTermDto"
Cohesion: 0.11
Nodes (15): DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, DeleteDictionaryTermCommandHandler, UpdateDictionaryTermCommand, UpdateDictionaryTermCommandHandler, GetAllDictionaryTermsQuery, GetAllDictionaryTermsQueryHandler (+7 more)

### Community 13 - "JournalDto"
Cohesion: 0.08
Nodes (20): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, DeleteJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery, GetAllJournalsQueryHandler (+12 more)

### Community 14 - "Fact"
Cohesion: 0.05
Nodes (30): AccountTests, AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, InboxTaskTests (+22 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.08
Nodes (36): RFC-7807, getPreviewText(), Note, NoteCard(), NotesPage(), AIChatSidebar(), applyProposal(), ask() (+28 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.10
Nodes (21): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, Backend, Chronic, Dashboard Module (Recharts activity charts) (+13 more)

### Community 18 - "GetDailyRecapQueryHandler.Handle"
Cohesion: 0.17
Nodes (7): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AISummarizeRequestDto, DailyRecapDto, DailyRecapItem, GetDailyRecapQuery, GetDailyRecapQueryHandler

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 20 - "AuthController.cs"
Cohesion: 0.09
Nodes (8): DashboardController, ProblemTitles, Chronic.Application.DTOs.Search, Chronic.Application.Features.Notes.Queries.GetShared, Chronic.WebAPI.Controllers, Chronic.Application.Features.Search, Chronic.Application.Features.Account.Queries, Chronic.Application.Features.Notes.Commands.Share

### Community 21 - "Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma"
Cohesion: 0.11
Nodes (17): 1. Yönetici Özeti, 2. Rakip Haritası, 3. En Sık Tercih Edilen / En Sevilen Özellikler, 4. Kullanıcıların Para Ödemeye Hazır Olduğu Özellikler, 5. En Sık İstenen Ama Olmayan (veya Kötü Yapılan) Özellikler, 6.1 Ana farklılaştırıcı: "Bağlantılı yaşam verisi" + AI içgörü, 6.2 Türkçe öncelikli deneyim, 6.3 "Hızlı ve güvenilir" konumlandırması (+9 more)

### Community 22 - "ControllerBase"
Cohesion: 0.16
Nodes (4): DeleteDictionaryTermCommand, DictionaryController, SearchController, SharedController

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.08
Nodes (25): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+17 more)

### Community 24 - "RichTextEditor.tsx"
Cohesion: 0.08
Nodes (38): nextConfig, securityHeaders, ForgotPasswordPage(), LoginPage(), handleLogin(), validateForm(), CTASection(), Home() (+30 more)

### Community 25 - "AuthResult"
Cohesion: 0.21
Nodes (9): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RefreshTokenCommand, RefreshTokenCommandHandler, RegisterCommand, RegisterCommandHandler (+1 more)

### Community 27 - "DictionaryController.cs"
Cohesion: 0.21
Nodes (6): Chronic.Application.Features.Dictionary.Queries.GetAll, Chronic.Application.Features.Dictionary.Commands.Update, Chronic.Application.Features.Dictionary.Commands.Create, Chronic.Application.Interfaces.Dictionary, Chronic.Application.DTOs.Dictionary, Chronic.Application.Features.Dictionary.Commands.Delete

### Community 28 - "DashboardChartsDto"
Cohesion: 0.16
Nodes (8): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, Chronic.Application.Features.Dashboard.Queries, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 29 - "AIResponseDto"
Cohesion: 0.15
Nodes (8): AIResponseDto, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExplainCodeCommand, ExplainCodeCommandHandler, SummarizeCommand, SummarizeCommandHandler, AIController

### Community 30 - "Chronic.Application.Interfaces.Auth"
Cohesion: 0.09
Nodes (12): CurrentUserDto, GetCurrentUserQuery, GetCurrentUserQueryHandler, Chronic.Application.Features.Auth.Queries.GetCurrentUser, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register (+4 more)

### Community 31 - "DictionaryController.cs"
Cohesion: 0.28
Nodes (3): CreateNoteDto, SharedNoteDto, UpdateNoteDto

### Community 32 - "Persistence/DependencyInjection.cs"
Cohesion: 0.13
Nodes (4): DependencyInjection, Chronic.Application.Interfaces.Search, Chronic.Persistence.Identity, Chronic.Persistence.Services

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 34 - "IActionResult"
Cohesion: 0.10
Nodes (7): CreateTaskDto, MoveTaskDto, UpdateTaskDto, UpdateTaskStatusDto, DeleteTaskCommand, DeleteTaskCommandHandler, TasksController

### Community 35 - "TaskRepository"
Cohesion: 0.25
Nodes (3): TaskRepository, TaskRepositoryTests, TestDbContextFactory

### Community 37 - "Guid"
Cohesion: 0.09
Nodes (10): InitialCreate, AddPriorityDueDateAndNoteMeta, AddJournalTags, AddBlogPublishingAndSlug, AddRefreshTokens, AddDictionaryTermOwner, RemoveBlogAndTags, TaskOwnerAndInbox (+2 more)

### Community 38 - "AIServiceException"
Cohesion: 0.11
Nodes (27): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DictionaryTerm, DashboardInner(), DashboardLayout(), isMobileViewport() (+19 more)

### Community 39 - "ApplicationDbContext"
Cohesion: 0.21
Nodes (6): ApplicationDbContext, DictionaryTerms, Journals, Projects, RefreshTokens, Tasks

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "tasks/page.tsx"
Cohesion: 0.12
Nodes (16): COLUMNS, KanbanColumn(), PRIORITY_CONFIG, Project, Task, TaskCard(), TaskPriority, TasksPage() (+8 more)

### Community 43 - "CancellationToken"
Cohesion: 0.11
Nodes (8): ExtractJournalTagsCommandHandler, SuggestTagsCommandHandler, ForgotPasswordCommandHandler, IAIService, IEmailService, AIService, EmailService, Chronic.Application.Interfaces.Email

### Community 44 - "session.ts"
Cohesion: 0.10
Nodes (43): AuthContext, AuthContextType, AuthMessage, AuthProvider(), endLocalSession(), openAuthChannel(), Probe(), renderAuth() (+35 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (11): Connection Pooling (PgBouncer), Instant Restore / Time Travel, Neon Admin API (REST, TypeScript SDK, Python SDK), Neon CLI (neonctl), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, IP Allow Lists (+3 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.22
Nodes (7): POST /api/AI/chat, AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist, Docker Hardening (localhost ports, non-root)

### Community 47 - "Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma"
Cohesion: 0.17
Nodes (4): DependencyInjection, Chronic.Application.Common, Chronic.Infrastructure, Chronic.Infrastructure.Services

### Community 49 - "ProjectsController.Update"
Cohesion: 0.16
Nodes (4): CreateProjectDto, UpdateProjectDto, DeleteProjectCommand, ProjectsController

### Community 50 - "RefreshToken"
Cohesion: 0.10
Nodes (18): ApplicationUser, FirstName, LastName, ProfilePictureUrl, RefreshToken, ClientType, CreatedAt, ExpiresAt (+10 more)

### Community 51 - "Glassmorphism Design System"
Cohesion: 0.12
Nodes (16): Redesign Color Palette (electric purple + mint), Framer Motion Patterns, Landing Page Redesign (hero, bento, pricing), Micro-interactions, Chronic Premium Redesign Prompt, Typography (Instrument Serif, Geist, JetBrains Mono), Always Do First, Anti-Generic Guardrails (+8 more)

### Community 52 - "Security Policy"
Cohesion: 0.22
Nodes (4): AuthContext (Frontend), Frontend App Router Structure, JWT Auth, JWT Auth + Password Reset (Resend)

### Community 54 - "Chronic.Persistence.Contexts"
Cohesion: 0.16
Nodes (3): Chronic.Persistence.Repositories, Chronic.Tests, Chronic.Domain.Entities

### Community 55 - "NoteChatCommandHandler.Handle"
Cohesion: 0.24
Nodes (4): AIChatTurnDto, AINoteChatRequestDto, NoteChatCommand, NoteChatCommandHandler

### Community 56 - "AuthService"
Cohesion: 0.11
Nodes (6): ChangePasswordCommand, ChangePasswordCommandHandler, LogoutCommandHandler, ResetPasswordCommandHandler, IAuthService, AuthService

### Community 57 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.20
Nodes (4): AccessTokenResult, IJwtService, JwtService, JwtServiceTests

### Community 58 - "Projects Page Logic"
Cohesion: 0.20
Nodes (9): ProjectsPage(), closeProjectModal(), fetchTasksForProject(), getFilter(), getFilteredTasks(), handleCreateTask(), handleSubmitProject(), toggleProject() (+1 more)

### Community 60 - "SetNoteSharingCommand"
Cohesion: 0.24
Nodes (4): SetNoteSharingCommand, SetNoteSharingCommandHandler, GetSharedNoteQuery, GetSharedNoteQueryHandler

### Community 61 - "AGENTS.md Sections"
Cohesion: 0.25
Nodes (7): 🏗️ Architecture Standards, 💎 Coding Style, graphify, graphify, Project Rules & Standards (BMG) 🤖⚖️, 🛠️ Tech Stack Specifics, 🔄 Workflow

### Community 63 - "Program.cs"
Cohesion: 0.15
Nodes (8): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.Features.Notes.Queries.GetById, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update, Chronic.Application.DTOs.Notes

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 66 - "Güvenlik"
Cohesion: 0.07
Nodes (25): 1. Proje Genel Bakış, 2. Sistem Mimarisi (Clean Architecture), 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları (+17 more)

### Community 67 - "journal/page.tsx"
Cohesion: 0.08
Nodes (23): geist@^1.9.2, getMoodEmoji(), getMoodLabel(), getPreviewText(), JournalEntry, JournalPage(), MOODS, FILTER_CHIPS (+15 more)

### Community 68 - "package.json"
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

### Community 72 - "Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma"
Cohesion: 0.08
Nodes (8): DependencyInjection, CreateDictionaryTermDto, UpdateDictionaryTermDto, RateLimitPolicies, Chronic.Application, Chronic.Persistence, Chronic.WebAPI.Validation, Chronic.WebAPI.Middleware

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 74 - "Security Policy"
Cohesion: 0.29
Nodes (5): Glassmorphism Design System, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), Glassmorphism Spec, Backend Stack (.NET 8, EF Core 8, Identity, Redis, xUnit)

### Community 81 - "SlashCommand.tsx"
Cohesion: 0.21
Nodes (10): tippy.js@^6.3.7, @tiptap/suggestion@^3.35.1, ITEMS, SlashCommand, SlashItem, SlashMenu, SlashMenuHandle, SlashMenuProps (+2 more)

### Community 83 - "Note"
Cohesion: 0.18
Nodes (11): Note, Category, Content, IsPinned, ParentId, SharedAt, ShareToken, Tags (+3 more)

### Community 84 - "TaskItem"
Cohesion: 0.20
Nodes (9): TaskItem, Description, DueDate, Priority, Project, ProjectId, Status, Title (+1 more)

### Community 86 - "pricing.test.ts"
Cohesion: 0.36
Nodes (6): DisplayPrice, formatUsd(), getDisplayPrice(), Plan, plans, yearlySavingPercent()

### Community 87 - "SearchService.SearchAsync"
Cohesion: 0.21
Nodes (6): SearchResultDto, SearchResultTypes, SearchQuery, SearchQueryHandler, ISearchService, SearchService

### Community 88 - "ProducesResponseType"
Cohesion: 0.18
Nodes (3): CreateJournalDto, DeleteJournalCommand, JournalsController

### Community 89 - "BaseEntity"
Cohesion: 0.06
Nodes (31): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt, Journal, Content, Mood (+23 more)

### Community 92 - "pricing.test.ts"
Cohesion: 0.43
Nodes (3): DashboardSummaryDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler

### Community 103 - "AuthDtos.cs"
Cohesion: 0.17
Nodes (6): ClientTypes, ForgotPasswordDto, LoginDto, RefreshTokenRequestDto, RegisterDto, ResetPasswordDto

### Community 109 - "Frontend Stack (Next.js 16, React 19, Tailwind 4)"
Cohesion: 0.50
Nodes (4): Next.js Agent Rules (breaking changes), frontend CLAUDE.md (@AGENTS.md include), Frontend README (create-next-app), Frontend Stack (Next.js 16, React 19, Tailwind 4)

## Ambiguous Edges - Review These
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Frontend App Router Structure`  [AMBIGUOUS]
  docs/DOCUMENTATION.md · relation: conceptually_related_to
- `Frontend Stack (Next.js 16, React 19, Tailwind 4)` → `Chronic Premium Redesign Prompt`  [AMBIGUOUS]
  docs/prompts/chronic-redesign-prompt.md · relation: references

## Knowledge Gaps
- **129 isolated node(s):** `A`, `B`, `Anonymous`, `Category`, `Definition` (+124 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 669 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **24 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BaseEntity` connect `BaseEntity` to `AuthResult`, `IActionResult`, `DictionaryTermDto`, `IRequestHandler`?**
  _High betweenness centrality (0.330) - this node is a cross-community bridge._
- **What connects `A`, `B`, `Anonymous` to the rest of the system?**
  _129 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.03146067415730337 - nodes in this community are weakly interconnected._
- **Should `Chronic.Application.DTOs.AI` be split into smaller, more focused modules?**
  _Cohesion score 0.07130333138515488 - nodes in this community are weakly interconnected._
- **Should `CI Workflow Pipeline` be split into smaller, more focused modules?**
  _Cohesion score 0.0467687074829932 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._