# TASK: MAS-03 — Backend Architecture and Business Logic Audit (v1.1 Deep Plan)

## STRICT ENGINEERING STANDARD REQUIRED:
Do NOT output high-level advice. Break this major backend audit workstream into concrete, independently approvable sub-tasks with exact file paths, class names, method signatures, SQL/EF query patterns, security policies, and an executable verification strategy.

## VERIFIED REPOSITORY EVIDENCE:
1. Backend Solution Structure (`Masarak.slnx`):
   - `Masarak.API`: Controllers, Hubs, Middlewares, Program.cs.
   - `Masarak.Application`: Services, Interfaces, DTOs, Mappings.
   - `Masarak.Domain`: Entities, Enums, Value Objects, Domain Exceptions.
   - `Masarak.Infrastructure`: EF Core `AppDbContext`, Migrations, External Services (Stripe, Agora, AI, MassTransit/RabbitMQ).
2. Diagnostic Build Verification (`dotnet build Masarak.slnx --no-incremental`):
   - Exited with code 0 (Build succeeded).
   - 10 Warnings identified:
     - `LessonService.cs` (lines 180, 208, 236): Dereference of possibly null reference (`CS8602`).
     - `AiAnalyticsService.cs` (lines 582, 600, 602): Dereference of possibly null reference (`CS8602`).
     - `TeacherDashboardController.cs` (lines 140, 161): Async method lacks `await` (`CS1998`).
     - `20260621105831_academiccore.cs` (line 8): Type name lowercase warning (`CS8981`).
3. Unit Test Projects Status:
   - Zero test projects currently present in `Masarak.slnx`. Backend test coverage is 0%.
4. Integrations Identified in Code:
   - Stripe (`PaymentService`, webhook endpoint `/api/payment/webhook`).
   - SignalR (`ChatSignalRService` / hubs `/hubs/chat`).
   - Agora (`AgoraService` token generation for live rooms).
   - MassTransit / RabbitMQ (configured in `Program.cs` / `Infrastructure`).
   - Redis caching.

## REQUIRED STRUCTURE:

### PART 1: ## IMPLEMENTATION PLAN
- **System Analysis:** Solution architecture, dependency flow, data layer patterns, async practices, integration contracts.
- **Modular Sub-Task Breakdown:**
  - `MAS-03.1`: EF Core Data Access, Performance & Query Optimization Audit (N+1 queries, AsNoTracking, projection, indexes).
  - `MAS-03.2`: Security, Identity & Role-Based Authorization Audit (JWT validation, [Authorize] policies across all endpoints, DevController isolation).
  - `MAS-03.3`: Real-time Communication & SignalR Security Audit (Hub authorization, token factory, message validation).
  - `MAS-03.4`: Asynchronous Messaging & MassTransit/RabbitMQ Contract Audit (Message schemas, retry, idempotency).
  - `MAS-03.5`: Third-Party Integrations Posture Audit (Stripe webhook signature validation, Agora token security, credential segregation).
  - `MAS-03.6`: Business Logic Invariants & Compiler Warning Remediation (CS8602 null dereferences, CS1998 sync async methods, domain model integrity).
- **Allowed Files:** Strictly documentation under `docs/improvement/` and read-only audit scripts under `scripts/audit/**`. Zero modifications to production C# code or database migrations.
- **Inspection Methodology:** Static code analysis, Roslyn analyzers, EF query log inspection, endpoint security matrix review.
- **Gate Commands:**
  - `dotnet build Masarak.slnx --no-incremental`
  - Solution build must pass with exit code 0.
- **Acceptance Criteria:** Deliverables inventory, verified finding classifications, zero unapproved schema or code alterations.

### PART 2: ## TEST PLAN
- Structured table of Backend Audit test cases / inspection checks:
  - Check ID (e.g. TC-BACK-EF-01, TC-BACK-AUTH-01, TC-BACK-HUB-01, TC-BACK-STRIPE-01, TC-BACK-NULL-01, etc.)
  - Target Project, Class & Method
  - Inspection Scenario / Audit Check
  - Expected Invariant / Security Policy / Performance Rule
  - Risk Level (Critical / High / Medium / Low)
  - Verification Method (Roslyn / Inspection / Test harness)

### PART 3: ## ANTIGRAVITY BRIEF
- Complete, self-contained implementer instructions for Antigravity (agy).

### PART 4: ## QUALITY VERDICT
- State explicit architect quality verdict: `[PLAN_QUALITY_VERIFIED: MEETS_ENGINEERING_STANDARD]` or defects found.

