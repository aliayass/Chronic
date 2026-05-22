<!-- BEGIN:nextjs-agent-rules -->
# This is NOT the Next.js you know

This version has breaking changes — APIs, conventions, and file structure may all differ from your training data. Read the relevant guide in `node_modules/next/dist/docs/` before writing any code. Heed deprecation notices.
<!-- END:nextjs-agent-rules -->

<!-- BEGIN:mobile-first-rules -->
# Mobile-First Design is MANDATORY

Every component, page, or layout change MUST be mobile-responsive.

## Rules
- **Tailwind mobile-first:** Base class = mobile. Add `sm:` / `md:` / `lg:` to scale up. Never the reverse.
- **No fixed widths as base:** `w-96` → use `w-full max-w-sm sm:w-96`
- **Typography scales:** `text-2xl sm:text-4xl md:text-6xl` — never single fixed size
- **Navigation:** If hiding links with `hidden md:flex`, a hamburger/drawer MUST exist for mobile
- **Sidebar:** Must be an overlay drawer on mobile (`< md`). Default closed on mobile.
- **Overflow:** Any absolutely-positioned decorative element needs `overflow-x-hidden` on parent
- **Touch targets:** Buttons and links min 44×44px
- **Viewport:** Use `export const viewport: Viewport = { width: 'device-width', initialScale: 1 }` in `layout.tsx` (not a `<meta>` tag — Next.js App Router handles this via export)

## Quick Reference
| ❌ Don't | ✅ Do |
|----------|-------|
| `px-8` | `px-4 sm:px-6 md:px-8` |
| `w-96` | `w-full max-w-sm sm:w-96` |
| `text-4xl` | `text-2xl sm:text-3xl md:text-4xl` |
| `hidden md:flex` only | Add mobile hamburger menu |
| Fixed sidebar | Overlay drawer on mobile |

Full plan: see `/CLAUDE.md` in repo root.
<!-- END:mobile-first-rules -->
