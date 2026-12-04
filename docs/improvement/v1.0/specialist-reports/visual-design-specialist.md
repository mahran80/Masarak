# Specialist Investigation Report: Visual Design Specialist (`visual-design-specialist`)

## Invocation & Verification Telemetry

| Field | Value |
|---|---|
| **RoleId** | `visual-design-specialist` |
| **Display Name** | Visual Design Specialist |
| **Engine / CLI** | agy |
| **Model** | `` |
| **Lane** | `ui-audit` |
| **Access Mode** | `READ_ONLY_EVIDENCE` (`--read-only`) |
| **Loaded SKILL.md** | `.agents/skills/masarak-visual-design-specialist/SKILL.md` |
| **Skill SHA-256** | `F4051ABF21DB426CDB59C8DAC69C35597B30B1606963E503746A27C45DA3A2ED` |
| **Session / Conversation ID** | `ca6660d4-1713-4c78-b53b-e8d07a03bf19` |
| **Relay Status** | `completed` (`readOnly=True`, `readOnlyViolation=True`) |
| **Runner (`run-readonly.ps1`) Exit Code** | `1` |
| **Git Tree Diff Before vs After Run** | Unchanged during run: `True` (pre-existing ENR-01 dirty tree causes Runner readOnlyViolation flag even with 0 edits by agent) |
| **Artifact Directory** | `C:\Users\Geny\AppData\Local\Temp\masarak-workflow-20261203-030617-515` |

---

# COLLAB-01: Visual Identity Boundaries & Design System Dependencies Report (Read-Only)

**Inspection Scope:** Read-only audit of `docs/improvement/BRAND-01/*` and Angular styling/shell entrypoints (`tailwind.config.js`, `src/styles.css`, `src/index.html`, `angular.json`, `app.routes.ts`, `dashboard-layout.*`, `landing.*`, `auth/*`, and subscription/student/parent templates). Zero files were modified, zero binary assets (`.svg`/`.png`/`.ico`) were opened, and no creative direction, palette, logo, or typography was selected on behalf of the founders.

---

## 1. Status of Paused `BRAND-01` Assets & Provisional Token Warnings

### 1.1 Exact `BRAND-01` Pause Status
Per [README.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/BRAND-01/README.md) and [06-RECOMMENDATION-AND-ROADMAP-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/BRAND-01/06-RECOMMENDATION-AND-ROADMAP-v1.0.md):
- **Zero Application Integration:** All `BRAND-01` deliverables sit exclusively in `docs/improvement/BRAND-01/` with **zero changes to Angular application source files, npm dependencies, or Git history**.
- **Pending Joint Founder Selection:** No creative direction or logo has been finalized. Decision remains open between:
  - **3 Creative Directions** ([03-CREATIVE-DIRECTIONS-MOODBOARDS-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/BRAND-01/03-CREATIVE-DIRECTIONS-MOODBOARDS-v1.0.md)):
    - **Direction A (`Modern Academic`):** `#0C3B3E` Nile Pine, `#1A5E63` Slate, `#B97D19`/`#8A5A09` Antique Brass, `#F9F7F3` Warm Alabaster, `Noto Naskh Arabic` / `Amiri` + `IBM Plex Sans Arabic`.
    - **Direction B (`Future Learners`):** `#18296B` Ultramarine, `#2251FF` Royal Azure, `#C23B22`/`#E25034` Signal Coral, `#F5F7FA` Cloud Mist, `Readex Pro` + `IBM Plex Sans Arabic` + `Plus Jakarta Sans` + `JetBrains Mono`.
    - **Direction C (`Roots & Journeys`):** `#124E54` Oasis Teal, `#BA482E` Cairene Terracotta, `#D89526`/`#8C5C08` Nile Sun, `#FBF8F2` Papyrus Cream, `Noto Kufi Arabic` + `Alexandria`.
  - **3 Vector Logo Concepts** ([04-LOGO-EXPLORATION-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/BRAND-01/04-LOGO-EXPLORATION-v1.0.md)): Concept 1 (*أفق المسار*), Concept 2 (*البوصلة الحرفية: ميم-كاف*), and Concept 3 (*الصلة المتدرّجة*). No legal trademark clearance has been executed yet.
- **`BrandLogoComponent` Does Not Exist Yet:** `src/app/shared/components/brand-logo/` is absent; all existing `"Masarak"` marks are provisional HTML spans/SVGs.
- **Prototype & Baseline Audit Status ([05-HIGHFI-PROTOTYPES-AND-AUDIT-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/BRAND-01/05-HIGHFI-PROTOTYPES-AND-AUDIT-v1.0.md)):** The 15 exploratory HTML/Chromium prototypes passed `@axe-core/playwright` (`0` violations) and `15/15` RTL overflow checks using illustrative placeholder data only. They are design exploration artifacts, not live Angular templates.

### 1.2 Provisional Palette, Typography & CSS Conflict Warnings
Neither Developer A nor Ahmed Mehran should build permanent CSS assumptions or component contracts onto the current tokens because the codebase currently exhibits **five structural styling hazards** that `BRAND-01` Phase 1 will intentionally replace:

1. **Duplicate `module.exports` in [tailwind.config.js](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/tailwind.config.js):**
   - Lines 2–10 define an empty `module.exports`, which is **silently overwritten** by a second `module.exports` at lines 12–42.
   - The second block defines provisional Material-like navy tokens (`primary: "#002045"`, `"primary-container": "#1a365d"`, `"on-primary-container": "#86a0cd"`, `"primary-fixed": "#d6e3ff"`, `surface: "#f7f9fb"`, etc.) that **conflict** with the hardcoded `blue-600`/`blue-700`/`indigo-600` classes used across [styles.css](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/styles.css), [dashboard-layout.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.html), and [my-subscription-component.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/subscription/components/my-subscription-component/my-subscription-component.html#L49), as well as with [landing.css](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/landing/landing.css#L8-L26) (`--primary: #2563eb`).
   - All three `BRAND-01` directions explicitly move away from provisional royal/corporate blue (`#1E3A8A` / `#2563EB` / `#002045`).

2. **Global `@layer base` Overreach & RTL Letter-Spacing Distortion in [styles.css](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/styles.css):**
   - `* { text-decoration: none !important; }` (lines 6–8) and `a:hover { text-decoration: none !important; }` (lines 33–36) override utility classes such as `hover:underline` in [dashboard.component.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/student/pages/dashboard/dashboard.component.html#L62) and strip link affordances globally.
   - `h1, h2, h3, h4, h5, h6 { @apply font-bold tracking-tight text-slate-900; }` (lines 16–18) applies negative `letter-spacing` (`tracking-tight`) to connected Arabic glyphs (explicitly prohibited in [02-BRAND-STRATEGY-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/BRAND-01/02-BRAND-STRATEGY-v1.0.md#L54)), alongside hardcoded global margins (`h1–h4`, `p { @apply mb-4 ...; }`) that leak into flex/card headers.

3. **Bootstrap 5.3.8 Cascade Collision ([angular.json](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/angular.json#L28-L32)):**
   - `angular.json` loads `src/styles.css` **before** `node_modules/bootstrap/dist/css/bootstrap.min.css` and `bootstrap-icons.css`.
   - Unscoped component classes in `styles.css` (`.card`, `.input-field`, `.btn-primary`, `.clickable-item` at lines 39–63) and utility-styled elements like `.breadcrumb` ([dashboard-layout.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.html#L232)) sit directly in the path of Bootstrap 5.3.8 global rules (which are also LTR-oriented). Do not rely on `.card` or `.btn-primary` as stable contracts.

4. **Four-Way Provisional Font Drift:**
   - [index.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/index.html#L4) loads external Google Fonts `Inter`, `Tajawal`, and `Material Symbols Outlined` (plus Font Awesome 6.4.0 on line 10).
   - `tailwind.config.js` (line 35) and `styles.css` (line 11) declare `'Inter', 'Tajawal', sans-serif`.
   - [landing.ts](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/landing/landing.ts#L201-L207) dynamically injects/removes `<link id="masarak-landing-fonts">` with `Inter` + `Noto Sans Arabic`, while [landing.css](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/landing/landing.css#L61) sets `'Inter', 'Noto Sans Arabic', system-ui, sans-serif` and [landing.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/landing/landing.html#L12) hardcodes `system-ui, sans-serif` on the brand span.
   - [reset-password-component.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/auth/reset-password-component/reset-password-component.html#L15) uses `font-display`, which is undefined in `tailwind.config.js`.
   - All of these will be replaced by self-hosted SIL OFL `.woff2` fonts under `public/fonts/` once a `BRAND-01` direction is chosen.

5. **Placeholder Brand Marks & Pre-Existing Shell/RTL Bugs:**
   - [dashboard-layout.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.html#L43-L47) renders a graduation-cap SVG inside `bg-blue-600`, and [landing.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/landing/landing.html#L59-L105) renders decorative book/graduation-cap SVGs—both flagged under `BRAND-01`'s anti-cliché rules.
   - Known `ui-ux-auditor` defects (`text-slate-400` contrast failures, missing mobile drawer `role="dialog"` / `aria-modal="true"` / focus trap in `dashboard-layout.html`, `dir="ltr"` wrappers on Arabic empty states in `dashboard.component.html`) remain queued for `BRAND-01` Phase 2 / `STU-01`.

---

## 2. Shared Ownership & Conflict Boundary Rules for Plan C

To keep **Plan A** and **Plan B** unblocked on functional deliverables without creating future `BRAND-01` merge conflicts, all shared design/shell entrypoints follow strict boundary rules under the single-writer sequential workflow ([AGENTS.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/AGENTS.md), [PERMANENT_AGENT_RULES-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/PERMANENT_AGENT_RULES-v1.0.md)):

| Shared Surface / File | **FROZEN (Pending `BRAND-01` Joint Decision)** | **Safe for Plan A / Plan B Functional Edits (If Explicitly Allowlisted & Sequential)** |
|---|---|---|
| [tailwind.config.js](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/tailwind.config.js) | Deduplicating `module.exports`, changing `colors`, `fontFamily`, `fontSize`, `spacing`, or adding brand/display tokens. | **None.** Leave untouched; use standard Tailwind structural utilities (`flex`, `grid`, `gap-*`, `p-*`, `min-h-11`) and neutral `slate-*` classes in feature templates. |
| [src/styles.css](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/styles.css) & [angular.json](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/angular.json) | Adding `:root` variables, `@font-face` rules, modifying `@layer base` or `@layer components` (`.card`, `.input-field`, `.btn-primary`), or reordering/removing Bootstrap 5.3.8 in `angular.json`. | **None.** Do not add custom global CSS classes or depend on `.card` / `.btn-primary` in new functional markup. |
| [src/index.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/index.html) | Editing font `<link>` tags, Font Awesome CDN, `<title>`, `<link rel="icon">`, or adding `public/fonts/*` / `favicon.svg`. Also keep [landing.ts](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/features/landing/landing.ts#L201-L207) font injection untouched. | **None.** Preserve `lang="ar" dir="rtl"` on `<html>`; do not edit `index.html`. |
| `BrandLogoComponent` & Auth/Landing Header Marks | Creating `src/app/shared/components/brand-logo/*`, copying `docs/improvement/BRAND-01/assets/logos/*.svg` into `src/`/`public/`, or editing header brand spans in `landing.html`, `login.html`, `signup.html`, `forgot-password-component.html`, `reset-password-component.html`. | **None.** Leave all brand wordmarks/icons as-is until `BRAND-01` Phase 1 introduces `BrandLogoComponent` in one sweep. |
| [app.routes.ts](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/app.routes.ts) (`student.routes.ts`, `parent.routes.ts`) | Changing the `DashboardLayoutComponent` shell route (`path: 'dashboard'`), renaming existing routes, or restructuring public `/plans` / `/auth` layout hierarchy. | Adding genuinely new functional feature routes or fixing broken functional route targets (e.g., `/schedule` -> `/dashboard/student/schedule`) **only** when explicitly allowlisted and sequenced by one author at a time. |
| `dashboard-layout.*` ([.ts](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.ts), [.html](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.html), [.css](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.css)) | **All** of `dashboard-layout.css`; **all** branding, colors (`bg-blue-*`/`text-blue-*`), sidebar/header/footer markup, and drawer visual styling in `dashboard-layout.html`. | **Strictly limited to `dashboard-layout.ts` only** when a functional task adds a new route requiring a `NavItem` (`adminNavItems`/`teacherNavItems`/`studentNavItems`/`parentNavItems`) or `computeBreadcrumbs()` entry—never concurrently by Plan A and Plan B. Defer `dashboard-layout.html` mobile drawer A11y/overlap rework to Plan C / Phase 2 unless explicitly serialized. |

### Feature-Level Guardrails for Plan A & Plan B
1. **No New Hardcoded Brand Styling:** Do not introduce `from-blue-500 to-indigo-600` gradients, new `#1E3A8A`/`#002045` hex values, `BRAND-01` candidate colors (`#0C3B3E`, `#18296B`, `#124E54`, `#BA482E`), or inline `<style>` / component `.css` color overrides in feature components.
2. **Functional Logic & Contracts Stay Decoupled from Visuals:** Plan A and Plan B may safely modify feature TypeScript services, models, interceptors, guards, unit tests, Playwright specs, and **functional** template bindings (e.g., `(viewDetails)` handlers, `[handleCheckout]` state fixes, `PlansComponent` / `ParentSubscriptionsComponent` / `StudentDashboardPageComponent` data wiring, and removing `dir="ltr"` on Arabic empty states per [STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md#L9)).
3. **Avoid `tracking-tight` on New Arabic Text:** Do not add `tracking-tight` or `letter-spacing` to Arabic labels/headings in any newly added functional markup.

---

## 3. Clean Handoff Prerequisites After Joint `BRAND-01` Approval

Once **Developer A** and **Ahmed Mehran** jointly approve a `BRAND-01` direction and logo, execute these prerequisites before modifying any application files:

1. **Recorded Joint Decision & Brand Lock:**
   - Capture explicit written sign-off specifying:
     - Approved **Creative Direction** (`A`, `B`, or `C`, or an explicit hybrid rule such as Direction C with `#FFFFFF` Teacher/Admin operational tables and `#0F172A` Live Classroom stage).
     - Approved **Logo Concept** (`1`, `2`, or `3`) plus any vector optical refinements and trademark-clearance status acknowledgement ([04-LOGO-EXPLORATION-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/BRAND-01/04-LOGO-EXPLORATION-v1.0.md#L10-L11)).
2. **Locked Design System Specification (`docs/improvement/`):**
   - Publish the approved token contract mapping `:root` CSS variables and `tailwind.config.js` semantic keys (`primary`, `accent`, `surface`, `ink`, status semantics), verified WCAG 2.1 AA contrast ratios (`>= 4.5:1` body, `>= 3:1` headings/UI controls), SIL OFL `.woff2` font subset inventory, and `BrandLogoComponent` anatomy (RTL/LTR lockups, `<= 480px` mobile compact, `64px` collapsed sidebar, `16px` favicon variant).
3. **Clean Repository Synchronization & Allowlist Manifest:**
   - Ensure Plan A and Plan B active edits are settled/merged so only one agent touches shared shell files at a time.
   - Generate pre-implementation SHA-256 hashes and a strict file allowlist per [PERMANENT_AGENT_RULES-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/PERMANENT_AGENT_RULES-v1.0.md#L34-L37) for:
     - **Phase 1 (Foundation):** `tailwind.config.js`, `src/styles.css`, `src/index.html`, `angular.json` (if Bootstrap cascade scoping/removal is approved), `public/fonts/*`, `public/favicon.svg`, `BrandLogoComponent`, `dashboard-layout.*`, `landing.*`, and `auth/*` headers.
     - **Phase 2 (`STU-01` & A11y Remediation):** Update [STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md](file:///D:/ITI/MVC/final%20project/Masarak/Masarak/docs/improvement/STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md) with locked tokens and remediate `CRIT-01`–`CRIT-07` + mobile drawer `role="dialog"`/`aria-modal="true"`/focus trap/`#mobileToggleBtn` overlap.
     - **Phase 3 (Full Rollout & Verification Gates):** Reskin Parent, Teacher, Admin, and `/plans` surfaces, then require exit code `0` on `npm run build`, `npm test -- --watch=false`, and Playwright (`1280×800`, `768px`, `390×844`) with `@axe-core/playwright` (`0` Critical/Serious violations, `0` RTL horizontal overflow).