# TASK BRIEF: ENR-01 VISUAL DESIGN HANDOFF & SCREEN AUDIT (READ-ONLY)

**Assigned Role**: `visual-design-specialist` (Role #7)
**Engine**: `agy`
**Model**: `gemini-3.8-flash-high`
**Lane**: `ui-audit`
**Filesystem Mode**: `READ_ONLY_STRICT` for application source; writes permitted ONLY to `scratch/qa02-evidence/ENR-01-VISUAL-HANDOFF.md`.

---

## 1. SPECIALIST SKILL INSTRUCTIONS
You MUST adhere strictly to your specialist skill definition at `.agents/skills/masarak-visual-design-specialist/SKILL.md`:
- You govern visual hierarchy, typography scales (Cairo / Amiri), 4px/8px spatial rhythm, Tailwind color palette tokens, and authentic Arabic Right-to-Left (RTL) composition.
- You must NOT modify any Angular source code (`.ts`, `.html`, `.css`).
- Deliver a comprehensive, production-ready Design Handoff Specification for the Frontend Engineer covering 6 key ENR-01 enrollment screens.

---

## 2. INSPECTION TARGETS
Inspect existing design tokens and layouts in:
1. `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.html`
2. `MasarkFront/MasarkFront-main/src/app/layouts/dashboard-layout/dashboard-layout.css`
3. `MasarkFront/MasarkFront-main/src/app/features/subscription/components/plans-component/plans-component.html`
4. `MasarkFront/MasarkFront-main/src/app/features/subscription/components/checkout-success-component/checkout-success-component.html`

---

## 3. AUDIT & SPECIFICATION REQUIREMENTS FOR 6 ENR-01 SCREENS
Write the design handoff specification to `scratch/qa02-evidence/ENR-01-VISUAL-HANDOFF.md` containing exact Tailwind classes, typography, spacing, RTL mirroring, and responsive layouts (1280px desktop, 768px tablet, 390px mobile) for:

1. **Parent Child & Subject Selection**:
   - Child selector dropdown / tabs.
   - Dynamic subject checkbox cards with grade tags, active teacher badges, and multi-select counters (`Plan.MaxSubjects`).
2. **Eligible Class / Schedule Picker**:
   - Card grid of compatible class sections.
   - Real-time remaining seat badges (`bg-emerald-50 text-emerald-700` vs `bg-amber-50 text-amber-700`).
   - Weekly timetable snippet previewing upcoming session days/times and teacher assignments.
3. **Seat Hold & Checkout Countdown**:
   - Floating / sticky top reservation banner: 30-minute countdown timer (`HoldUntilUtc`).
   - High-emphasis urgency styling (amber warning banner when < 5 mins remaining).
   - Clear CTA button for Stripe hosted checkout with lock icon.
4. **Pending Assignment / AdminReview Notice**:
   - Clean, reassuring empty-state / alert card when no class section has open capacity.
   - Explains that the request has entered `AdminReview` queue for manual section creation or capacity expansion.
   - Visual status pill: `bg-purple-100 text-purple-800 border-purple-200`.
5. **Enrollment Success Screen**:
   - Full replacement for current stub in `checkout-success-component`.
   - Celebratory confirmation badge (`bg-emerald-600`), enrolled student name, assigned class name, enrolled subjects list, and immediate action buttons ("عرض الجدول الدراسي" / "الانتقال إلى لوحة التحكم").
6. **Admin Placement Review Drawer**:
   - Slide-over drawer anchored to the left in RTL (`start-0` / `left-0` or RTL appropriate), backdrop `bg-black/50`, `z-50`.
   - Displays student name, grade, requested subjects, and compatible sections dropdown.
   - Action buttons: "تسكين الطالب" (Confirm placement) vs "إلغاء واسترداد" (Cancel & Refund).

---

## 4. OUTPUT CONTRACT
Generate `scratch/qa02-evidence/ENR-01-VISUAL-HANDOFF.md` and print your final report summarizing:
- Role verification
- Token mappings
- Verification against the 5 Quality Gates in `SKILL.md`
- Confirmation of ZERO application source code modifications.
