# Graph Report - app-features-market-research-e64f4d  (2026-12-04)

## Corpus Check
- 268 files · ~71,834 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 10 file(s) not represented in the graph (top: (none) 5, .example 1, .toml 1)

## Summary
- 2143 nodes · 5550 edges · 103 communities (84 shown, 19 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 434 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `66925d90`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- package.json
- Chronic.Application.DTOs.AI
- CI Workflow Pipeline
- Dashboard UI & React Libs
- DeleteNoteCommand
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
- Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma
- Neon Postgres Skill
- AuthController.cs
- JournalsController.cs
- DictionaryController.Update
- Dashboard Page Actions
- RichTextEditor.tsx
- AuthResult
- IRequest
- NoteChatCommandHandler.Handle
- DashboardChartsDto
- AIResponseDto
- AuthController.cs
- DictionaryController.cs
- Chronic - Teknik Dökümantasyon 📚
- TypeScript Config
- IActionResult
- ApplicationDbContext
- pricing.test.ts
- Guid
- AIServiceException
- LogoutCommand
- Launch Settings
- tasks/page.tsx
- DeleteProjectCommand
- Task
- session.ts
- Neon Serverless Postgres Skill
- Architecture Docs & API Modules
- Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma
- privacy/page.tsx
- ProjectsController.Update
- RefreshToken
- Glassmorphism Design System
- Security Policy
- TurkishIdentityErrorDescriber
- Chronic.Persistence.Contexts
- Chronic.Domain.Common
- AuthService
- DependencyInjection.AddInfrastructureServices
- Projects Page Logic
- Note
- AGENTS.md Sections
- HttpPost
- Program.cs
- updates
- Güvenlik
- Chronic.Application.DTOs.Notes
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
- Veritabanı Migration Runbook'u
- Chronic — Yol Haritası
- NoteChatCommandHandler.Handle
- Guid
- DictionaryTerm
- eslint.config.mjs
- Program.cs
- IActionResult
- ProducesResponseType
- Chronic — Yol Haritası
- IRequest
- ExceptionMiddleware
- pricing.test.ts
- ProblemTitles.For
- Infrastructure/DependencyInjection.cs
- AuthController.ResetPassword
- DependencyInjection.AddInfrastructureServices
- ExplainCodeCommand
- SuggestTagsCommand
- SlugHelper.cs
- CurrentUserDto
- AuthDtos.cs
- Frontend Stack (Next.js 16, React 19, Tailwind 4)

## God Nodes (most connected - your core abstractions)
1. `ChronicApiFactory` - 41 edges
2. `TaskDto` - 41 edges
3. `cn()` - 40 edges
4. `react` - 34 edges
5. `SessionTests` - 31 edges
6. `lucide-react` - 31 edges
7. `ApplicationDbContext` - 29 edges
8. `NoteDto` - 28 edges
9. `Chronic.Application.DTOs.Projects` - 28 edges
10. `AuthService` - 26 edges

## Surprising Connections (you probably didn't know these)
- `2. Yeni migration oluşturma` --references--> `ApplicationDbContext`  [INFERRED]
  docs/MIGRATIONS.md → Backend/src/Infrastructure/Persistence/Contexts/ApplicationDbContext.cs
- `2. Backend'in şimdiden uyduğu kurallar` --references--> `BaseEntity`  [INFERRED]
  docs/MOBILE.md → Backend/src/Core/Domain/Common/BaseEntity.cs
- `1. Kararlar` --references--> `parseJournalContent()`  [INFERRED]
  docs/MOBILE.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 1 — Teknik temel` --references--> `parseJournalContent()`  [INFERRED]
  docs/ROADMAP.md → frontend/src/components/journal/JournalEditor.tsx
- `Faz 2.5 — Ürün odağı (web'i tamamlama)` --references--> `RemoveBlogAndTags`  [INFERRED]
  docs/ROADMAP.md → Backend/src/Infrastructure/Persistence/Migrations/20261204125819_RemoveBlogAndTags.Designer.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **API Security Hardening Measures** — security_cors_allowlist, security_rate_limiting, security_account_lockout, security_idor_protection, security_jwt_secret_key_validation [EXTRACTED 1.00]
- **Clean Architecture Backend Layers** — agents_clean_architecture, docs_documentation_core_layer, docs_documentation_infrastructure_layer, docs_documentation_presentation_layer [EXTRACTED 1.00]
- **Secret Handling Across Envs and CI** — agents_never_hardcode_secrets, security_secret_management, readme_environment_variables, security_gitleaks_ci_scan, security_leaked_secret_response [INFERRED 0.85]

## Communities (103 total, 19 thin omitted)

### Community 0 - "package.json"
Cohesion: 0.04
Nodes (74): eslintConfig, dependencies, axios@^1.20.0, class-variance-authority@^0.7.1, clsx@^2.1.1, framer-motion@^14.14.0, lucide-react@^1.14.0, marked@^18.0.3 (+66 more)

### Community 1 - "Chronic.Application.DTOs.AI"
Cohesion: 0.07
Nodes (24): AccountExportDto, AccountProfileDto, ChangePasswordDto, DeleteAccountDto, ExportDictionaryTermDto, ExportJournalDto, ExportNoteDto, ExportProjectDto (+16 more)

### Community 2 - "CI Workflow Pipeline"
Cohesion: 0.05
Nodes (48): defaults, env, name, runs-on, steps, concurrency, cancel-in-progress, group (+40 more)

### Community 3 - "Dashboard UI & React Libs"
Cohesion: 0.20
Nodes (15): CTASection(), Home(), HowItWorks(), features, Features(), Footer(), Hero(), Navbar() (+7 more)

### Community 4 - "DeleteNoteCommand"
Cohesion: 0.12
Nodes (16): react-dom@19.3.1, @tiptap/suggestion@^3.35.1, DragHandleMenu(), MenuItem(), ITEMS, SlashCommand, Divider(), MenuBtn() (+8 more)

### Community 5 - "IRequestHandler"
Cohesion: 0.10
Nodes (19): DashboardSummaryDto, TaskDto, GetDashboardSummaryQuery, GetDashboardSummaryQueryHandler, CreateTaskCommand, CreateTaskCommandHandler, MoveTaskCommand, MoveTaskCommandHandler (+11 more)

### Community 6 - "RefreshToken"
Cohesion: 0.21
Nodes (6): Chronic.Application.DTOs.AI, Chronic.Application.Features.AI.Commands.NoteChat, Chronic.Application.Features.AI.Commands.EvaluateJournal, Chronic.Application.Interfaces.AI, Chronic.Application.Features.AI.Commands.ExtractJournalTags, Chronic.Application.Features.AI.Commands.Summarize

### Community 7 - ".NET Solution Projects"
Cohesion: 0.06
Nodes (34): net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.NET.Sdk, net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.15), Microsoft.NET.Sdk, net10.0 (+26 more)

### Community 8 - "NoteDto"
Cohesion: 0.14
Nodes (11): NoteDto, CreateNoteCommand, CreateNoteCommandHandler, TogglePinNoteCommand, TogglePinNoteCommandHandler, UpdateNoteCommand, UpdateNoteCommandHandler, GetAllNotesQueryHandler (+3 more)

### Community 9 - "Projects/Tasks Controllers"
Cohesion: 0.09
Nodes (15): Chronic.Application.Features.Tasks.Commands.Move, Chronic.Application.Features.Auth.Commands.ResetPassword, Chronic.Application.Features.Tasks.Queries.GetAllByUser, Chronic.Application.Features.Tasks.Queries.GetByProject, Chronic.Application.Features.Auth.Commands.ForgotPassword, Chronic.Application.DTOs.Projects, Chronic.Application.Features.Projects.Commands.Update, Chronic.Application.Features.Tasks.Commands.UpdateStatus (+7 more)

### Community 10 - "ProjectDto"
Cohesion: 0.13
Nodes (10): ProjectDto, CreateProjectCommandHandler, DeleteProjectCommand, DeleteProjectCommandHandler, UpdateProjectCommand, UpdateProjectCommandHandler, GetAllProjectsQuery, GetAllProjectsQueryHandler (+2 more)

### Community 11 - "Landing Redesign Prompt"
Cohesion: 0.06
Nodes (32): 1. Navigasyon (Sticky, Floating), 2. Hero Section — Asıl Etkileyici Kısım, 3. Hero Görseli — UYGULAMA MOCK-UP, 4. "Features" Bölümü — Bento Grid, 5. "How It Works" — Scroll Storytelling, 6. Sosyal Kanıt — Testimonials, 7. Pricing — 3 plan, 8. CTA Section (+24 more)

### Community 12 - "DictionaryTermDto"
Cohesion: 0.16
Nodes (7): DictionaryTermDto, CreateDictionaryTermCommand, CreateDictionaryTermCommandHandler, GetAllDictionaryTermsQuery, GetAllDictionaryTermsQueryHandler, IDictionaryRepository, DictionaryRepository

### Community 13 - "JournalDto"
Cohesion: 0.12
Nodes (13): JournalDto, CreateJournalCommand, CreateJournalCommandHandler, DeleteJournalCommandHandler, UpdateJournalCommand, UpdateJournalCommandHandler, GetAllJournalsQuery, GetAllJournalsQueryHandler (+5 more)

### Community 14 - "Fact"
Cohesion: 0.06
Nodes (23): AccountTests, AuthTests, ChronicApiFactory, RefreshReuseGraceSeconds, DictionaryTests, A, B, InboxTaskTests (+15 more)

### Community 15 - "AI Chat Sidebar"
Cohesion: 0.07
Nodes (44): @tiptap/react@^3.35.1, Note, NoteEditPage(), handleSuggestTags(), parseContent(), getPreviewText(), NoteCard(), NotesPage() (+36 more)

### Community 16 - "api"
Cohesion: 0.20
Nodes (9): build, container_name, environment, ports, restart, context, dockerfile, services (+1 more)

### Community 17 - "README Setup Guide"
Cohesion: 0.10
Nodes (21): MVP Future Plans (AI code analysis, PDF export, SignalR), Dashboard Premium Refresh, 1. Ortam değişkenleri, 2. Backend'i Docker ile çalıştırma (önerilen), 3. Frontend'i çalıştırma, Backend, Chronic, Dashboard Module (Recharts activity charts) (+13 more)

### Community 18 - "Chronic — Pazar Araştırması: Özellikler, Ödeme İstekliliği ve Farklılaşma"
Cohesion: 0.12
Nodes (9): AIEvaluateJournalRequestDto, AIExplainCodeRequestDto, AIExtractJournalTagsRequestDto, AISuggestTagsRequestDto, AISummarizeRequestDto, DailyRecapDto, DailyRecapItem, GetDailyRecapQuery (+1 more)

### Community 19 - "Neon Postgres Skill"
Cohesion: 0.08
Nodes (24): Neon Autoscaling, Neon JS SDK (@neondatabase/neon-js), Autoscaling, Branching, Connection Methods & Drivers, Connection Pooling, Developer Tools, Fetching Docs as Markdown (+16 more)

### Community 21 - "JournalsController.cs"
Cohesion: 0.15
Nodes (8): Chronic.Application.Features.Journals.Queries.GetAll, Chronic.Application.Features.AI.Queries.DailyRecap, Chronic.Application.Features.Journals.Commands.Delete, Chronic.Application.DTOs.Journals, Chronic.Application.Features.Journals.Commands.Update, Chronic.Application.Interfaces.Journals, Chronic.Application.Features.Journals.Queries.GetById, Chronic.Application.Features.Journals.Commands.Create

### Community 22 - "DictionaryController.Update"
Cohesion: 0.15
Nodes (4): CreateDictionaryTermDto, UpdateDictionaryTermDto, DashboardController, DictionaryController

### Community 23 - "Dashboard Page Actions"
Cohesion: 0.10
Nodes (21): CHART_DAYS, ChartPoint, ChartsData, DashboardData, DashboardPage(), fetchProjects(), openTaskModal(), Field() (+13 more)

### Community 24 - "RichTextEditor.tsx"
Cohesion: 0.06
Nodes (52): date-fns@^4.1.0, DictionaryTerm, EditJournalPage(), JournalEntry, NewJournalPage(), getMoodEmoji(), getMoodLabel(), getPreviewText() (+44 more)

### Community 25 - "AuthResult"
Cohesion: 0.16
Nodes (10): AuthResult, ClientInfo, LoginCommand, LoginCommandHandler, RegisterCommand, RegisterCommandHandler, 2. Sistem Mimarisi (Clean Architecture), A. Core (Çekirdek) (+2 more)

### Community 26 - "IRequest"
Cohesion: 0.18
Nodes (7): ApplicationDbContext, DictionaryTerms, Journals, Notes, Projects, RefreshTokens, Tasks

### Community 27 - "NoteChatCommandHandler.Handle"
Cohesion: 0.11
Nodes (24): NewNotePage(), handleSuggestTags(), Section(), SettingsPage(), handleDelete(), handleExport(), handlePassword(), handleProfile() (+16 more)

### Community 28 - "DashboardChartsDto"
Cohesion: 0.15
Nodes (8): DashboardChartPointDto, DashboardChartsDto, GetDashboardChartsQuery, GetDashboardChartsQueryHandler, IDashboardRepository, DashboardRepository, Chronic.Application.DTOs.Dashboard, Chronic.Application.Interfaces.Dashboard

### Community 29 - "AIResponseDto"
Cohesion: 0.16
Nodes (8): AIResponseDto, EvaluateJournalCommand, EvaluateJournalCommandHandler, ExtractJournalTagsCommand, ExtractJournalTagsCommandHandler, SummarizeCommand, SummarizeCommandHandler, IAIService

### Community 30 - "AuthController.cs"
Cohesion: 0.13
Nodes (8): RefreshTokenCommand, RefreshTokenCommandHandler, Chronic.Application.Features.Auth.Commands.RefreshToken, Chronic.Application.Features.Auth.Commands.Register, Chronic.Application.Features.Auth.Commands.Login, Chronic.Application.Features.Auth.Commands.ChangePassword, Chronic.Application.Interfaces.Auth, Chronic.Application.DTOs.Auth

### Community 31 - "DictionaryController.cs"
Cohesion: 0.16
Nodes (8): UpdateDictionaryTermCommand, UpdateDictionaryTermCommandHandler, Chronic.Application.Features.Dictionary.Queries.GetAll, Chronic.Application.Features.Dictionary.Commands.Update, Chronic.Application.Features.Dictionary.Commands.Create, Chronic.Application.Interfaces.Dictionary, Chronic.Application.DTOs.Dictionary, Chronic.Application.Features.Dictionary.Commands.Delete

### Community 32 - "Chronic - Teknik Dökümantasyon 📚"
Cohesion: 0.25
Nodes (8): 1. Proje Genel Bakış, 3. Veritabanı Yapısı ve İlişkiler, 4. Kimlik Doğrulama ve Güvenlik, 5. API Modülleri (Endpoints), 6. Frontend Yapısı, 7. Geliştirme ve Çalıştırma Akışı, 8. Proje Durumu ve Gelecek Planları, Chronic - Teknik Dökümantasyon 📚

### Community 33 - "TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowJs, esModuleInterop, incremental, isolatedModules, jsx, lib, module (+10 more)

### Community 35 - "ApplicationDbContext"
Cohesion: 0.26
Nodes (3): TaskRepository, TaskRepositoryTests, TestDbContextFactory

### Community 36 - "pricing.test.ts"
Cohesion: 0.17
Nodes (9): TaskItem, Description, DueDate, Priority, Project, ProjectId, Status, Title (+1 more)

### Community 37 - "Guid"
Cohesion: 0.08
Nodes (15): InitialCreate, AddPriorityDueDateAndNoteMeta, AddJournalTags, AddBlogPublishingAndSlug, AddRefreshTokens, AddDictionaryTermOwner, RemoveBlogAndTags, TaskOwnerAndInbox (+7 more)

### Community 38 - "AIServiceException"
Cohesion: 0.16
Nodes (16): categoryOf(), DictionaryPage(), closeModal(), handleCreate(), DashboardInner(), DashboardLayout(), isMobileViewport(), navItems (+8 more)

### Community 39 - "LogoutCommand"
Cohesion: 0.33
Nodes (6): Journal, Content, Mood, Tags, Title, UserId

### Community 40 - "Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 41 - "tasks/page.tsx"
Cohesion: 0.11
Nodes (18): @dnd-kit/core@^6.3.1, COLUMNS, KanbanColumn(), PRIORITY_CONFIG, Project, Task, TaskCard(), TaskPriority (+10 more)

### Community 42 - "DeleteProjectCommand"
Cohesion: 0.33
Nodes (5): Project, Description, Name, Tasks, UserId

### Community 44 - "session.ts"
Cohesion: 0.09
Nodes (43): RFC-7807, AuthContext, AuthMessage, AuthProvider(), endLocalSession(), openAuthChannel(), Probe(), renderAuth() (+35 more)

### Community 45 - "Neon Serverless Postgres Skill"
Cohesion: 0.15
Nodes (11): Connection Pooling (PgBouncer), Instant Restore / Time Travel, Neon Admin API (REST, TypeScript SDK, Python SDK), Neon CLI (neonctl), Neon Docs as Markdown (llms.txt), Neon Serverless Postgres Skill, @neondatabase/serverless Driver, IP Allow Lists (+3 more)

### Community 46 - "Architecture Docs & API Modules"
Cohesion: 0.22
Nodes (7): POST /api/AI/chat, AI Features (OpenAI), Frontend /api Proxy to BACKEND_URL, Docker Compose Setup (API + Redis), Environment Variables (.env), CORS Allowlist, Docker Hardening (localhost ports, non-root)

### Community 48 - "privacy/page.tsx"
Cohesion: 0.40
Nodes (5): BaseEntity, CreatedAt, Id, IsDeleted, UpdatedAt

### Community 49 - "ProjectsController.Update"
Cohesion: 0.17
Nodes (4): CreateProjectDto, UpdateProjectDto, CreateProjectCommand, ProjectsController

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
Nodes (3): DependencyInjection, Chronic.Persistence.Identity, Chronic.Persistence.Services

### Community 56 - "AuthService"
Cohesion: 0.13
Nodes (6): ChangePasswordCommand, ChangePasswordCommandHandler, ForgotPasswordCommandHandler, ResetPasswordCommandHandler, IAuthService, AuthService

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

### Community 63 - "Program.cs"
Cohesion: 0.17
Nodes (7): Chronic.Application.Features.Notes.Commands.Create, Chronic.Application.Features.Notes.Queries.GetAll, Chronic.Application.Features.Notes.Commands.Delete, Chronic.Application.Features.Notes.Commands.TogglePin, Chronic.Application.Interfaces.Notes, Chronic.Application.Features.Notes.Commands.Update, Chronic.Application.DTOs.Notes

### Community 65 - "updates"
Cohesion: 0.08
Nodes (25): patterns, patterns, update-types, actions, dotnet-platform, nextjs, react, test-tooling (+17 more)

### Community 66 - "Güvenlik"
Cohesion: 0.22
Nodes (6): API güvenlik önlemleri, Açık bildirimi, Bir sır sızarsa, Güvenlik, Otomatik korumalar, Sır (secret) yönetimi

### Community 67 - "Chronic.Application.DTOs.Notes"
Cohesion: 0.25
Nodes (5): geist@^1.9.2, metadata, RootLayout(), ConfirmProvider(), geist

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
Cohesion: 0.11
Nodes (17): 1. Yönetici Özeti, 2. Rakip Haritası, 3. En Sık Tercih Edilen / En Sevilen Özellikler, 4. Kullanıcıların Para Ödemeye Hazır Olduğu Özellikler, 5. En Sık İstenen Ama Olmayan (veya Kötü Yapılan) Özellikler, 6.1 Ana farklılaştırıcı: "Bağlantılı yaşam verisi" + AI içgörü, 6.2 Türkçe öncelikli deneyim, 6.3 "Hızlı ve güvenilir" konumlandırması (+9 more)

### Community 73 - "Frontend README"
Cohesion: 0.50
Nodes (3): Deploy on Vercel, Getting Started, Learn More

### Community 74 - "Security Policy"
Cohesion: 0.29
Nodes (5): Glassmorphism Design System, graphify Knowledge Graph Rules, Project Rules & Standards (BMG), Glassmorphism Spec, Backend Stack (.NET 8, EF Core 8, Identity, Redis, xUnit)

### Community 80 - "Veritabanı Migration Runbook'u"
Cohesion: 0.25
Nodes (8): 1. Development: otomatik uygulama, 2. Yeni migration oluşturma, 3. Durumu görme, 4. Elle uygulama (Development dışı / production), 5. Geri alma, 6. Sorun giderme, Notlar, Veritabanı Migration Runbook'u

### Community 81 - "Chronic — Yol Haritası"
Cohesion: 0.29
Nodes (5): 1. Kararlar, 2. Backend'in şimdiden uyduğu kurallar, 4. Web tarafında uyulan kurallar (paylaşıma hazırlık), 5. Mobil uygulama kapsamı (ilk sürüm taslağı), Mobil Uygulama Stratejisi

### Community 82 - "NoteChatCommandHandler.Handle"
Cohesion: 0.29
Nodes (4): AIChatTurnDto, AINoteChatRequestDto, NoteChatCommand, NoteChatCommandHandler

### Community 83 - "Guid"
Cohesion: 0.12
Nodes (6): CreateTaskDto, MoveTaskDto, UpdateTaskDto, UpdateTaskStatusDto, DeleteTaskCommand, DeleteTaskCommandHandler

### Community 84 - "DictionaryTerm"
Cohesion: 0.33
Nodes (5): DictionaryTerm, Category, Definition, Term, UserId

### Community 86 - "Program.cs"
Cohesion: 0.15
Nodes (5): RateLimitPolicies, Chronic.Application, Chronic.Persistence, Chronic.WebAPI.Validation, Chronic.WebAPI.Middleware

### Community 88 - "ProducesResponseType"
Cohesion: 0.15
Nodes (4): CreateJournalDto, DeleteJournalCommand, AccountController, JournalsController

### Community 89 - "Chronic — Yol Haritası"
Cohesion: 0.25
Nodes (8): 3. Mobil öncesi yapılacak backend işleri, Chronic — Yol Haritası, Faz 0 — Düzen, Faz 1 — Teknik temel, Faz 2 — Kimlik doğrulama, Faz 3 — Ürün ve yayın, Faz 4 — Mobil uygulama, ProblemDetails

### Community 90 - "IRequest"
Cohesion: 0.14
Nodes (7): LogoutCommand, LogoutCommandHandler, DeleteDictionaryTermCommand, DeleteDictionaryTermCommandHandler, DeleteNoteCommand, DeleteNoteCommandHandler, Chronic.Application.Features.Auth.Commands.Logout

### Community 91 - "ExceptionMiddleware"
Cohesion: 0.12
Nodes (6): AIServiceException, IsNotConfigured, ExceptionMiddleware, ProblemTitles, SecurityHeadersMiddleware, Chronic.Application.Common

### Community 92 - "pricing.test.ts"
Cohesion: 0.36
Nodes (6): DisplayPrice, formatUsd(), getDisplayPrice(), Plan, plans, yearlySavingPercent()

### Community 93 - "ProblemTitles.For"
Cohesion: 0.17
Nodes (4): CreateNoteDto, UpdateNoteDto, GetAllNotesQuery, NotesController

### Community 96 - "DependencyInjection.AddInfrastructureServices"
Cohesion: 0.15
Nodes (5): DependencyInjection, IEmailService, DependencyInjection, EmailService, Chronic.Application.Interfaces.Email

### Community 97 - "ExplainCodeCommand"
Cohesion: 0.33
Nodes (3): ExplainCodeCommand, ExplainCodeCommandHandler, Chronic.Application.Features.AI.Commands.ExplainCode

### Community 98 - "SuggestTagsCommand"
Cohesion: 0.33
Nodes (3): SuggestTagsCommand, SuggestTagsCommandHandler, Chronic.Application.Features.AI.Commands.SuggestTags

### Community 102 - "CurrentUserDto"
Cohesion: 0.24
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
- **122 isolated node(s):** `RefreshReuseGraceSeconds`, `A`, `B`, `A`, `B` (+117 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 640 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **19 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Mobil Uygulama Stratejisi` connect `Chronic — Yol Haritası` to `Chronic — Yol Haritası`?**
  _High betweenness centrality (0.323) - this node is a cross-community bridge._
- **What connects `RefreshReuseGraceSeconds`, `A`, `B` to the rest of the system?**
  _122 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.03537812398571892 - nodes in this community are weakly interconnected._
- **Why does `BaseEntity` connect `privacy/page.tsx` to `LogoutCommand`, `DeleteProjectCommand`, `Chronic — Yol Haritası`, `Guid`, `DictionaryTerm`, `Chronic.Domain.Common`, `AuthResult`, `Note`?**
  _High betweenness centrality (0.317) - this node is a cross-community bridge._
- **Should `Chronic.Application.DTOs.AI` be split into smaller, more focused modules?**
  _Cohesion score 0.07012987012987013 - nodes in this community are weakly interconnected._

### Low-confidence Hints
_AMBIGUOUS edges — the extractor was unsure. Verify before acting on these._

- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Frontend App Router Structure`?**
  _Edge tagged AMBIGUOUS (relation: conceptually_related_to) - confidence is low._
- **What is the exact relationship between `Frontend Stack (Next.js 16, React 19, Tailwind 4)` and `Chronic Premium Redesign Prompt`?**
  _Edge tagged AMBIGUOUS (relation: references) - confidence is low._