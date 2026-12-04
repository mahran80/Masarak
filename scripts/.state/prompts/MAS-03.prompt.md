### Context & Objective:
Task ID: MAS-03
Task Title: Backend Architecture and Business Logic Audit
Module: Masarak .NET Solution (Backend)

Current State:
- ASP.NET Core solution with clean architecture (Domain, Application, Infrastructure, Presentation/API).
- Entity Framework Core with SQL Server.
- Integrations: Stripe (payments), SignalR (live sessions/chat), Agora (video), MassTransit/RabbitMQ (messaging), Redis (caching).
- Prior discovery documented in `docs/improvement/MAS-00-Discovery-v1.0.md` flagged potential architecture risks: N+1 queries, untracked queries, unverified transaction boundaries, authorization policy gaps, and external webhook handling.

Requirements:
1. Establish a rigorous audit plan covering:
   - EF Core data access patterns: AsNoTracking usage, projection efficiency, index coverage, transaction atomicity, N+1 query identification.
   - Endpoint authorization and role-based policies: Ensure strict protection on Admin, Teacher, Student, Parent endpoints.
   - SignalR hub security: Connection authentication, group authorization, message validation.
   - MassTransit & RabbitMQ message contracts: Schemas, retry policies, idempotency, dead-letter handling.
   - Third-party integration posture: Stripe webhook signature verification, Agora token generation security, secret segregation.
2. Define audit inspection methodology (static analysis, dependency analysis, code review checklists).
3. Strict scope: Read-only audit methodology and risk inventory. Zero backend code or database migrations modified.
4. Gate commands: `dotnet build Masarak.slnx` or solution build verification must pass with exit code 0.
5. Provide a detailed '## TEST PLAN' defining automated API test scenarios, authorization matrix validation, and load/concurrency test cases.
6. Provide an implementer brief under '## ANTIGRAVITY BRIEF' for generating the audit report.

