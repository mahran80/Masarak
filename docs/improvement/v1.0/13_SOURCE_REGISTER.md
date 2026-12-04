# COLLAB-01 Source Register v1.0

Use current source and sealed refs for candidate facts. Preserve historical plans and verdicts. Record approved deviations in an ADR with the adoption decision, original source, impact and gate.

| Family | Local source and use |
|---|---|
| Original architecture | [Roadmap](../../../../00_Master_Roadmap.md), [integration map](../../../../IntegrationMap.md), [phase progress](../../../../Phaseprogress.md) and the [Phase 1](../../../../Phase1_Identity_Access_Subscriptions.md), [Phase 2](../../../../Phase2_AcademicCore.md), [Phase 3](../../../../Phase3_Assessment_Grading.md), [Phase 4](../../../../Phase4_Attendance_Content_Chat.md), [Phase 5](../../../../Phase5_AI_Analytics.md), [Phase 6](../../../../Phase6_Notifications_Admin_Shell.md) and [secondary teacher](../../../../Future_Plan_SecondaryTeacher.md) plans. |
| Inventory and sequence | [MAS-00 discovery](../../MAS-00-Discovery-v1.0.md) and [master improvement plan](../../MASTER_PLAN-v1.0.md). |
| Baseline verification | [MAS-01.2 bounded closure](../../MAS-01.2-CYCLE04-CLOSURE-PLAN-v1.0.md), [MAS-02.1 shell plan](../../MAS-02.1-PLAN-v1.0.md), [shell tests](../../MAS-02.1-TEST-PLAN-v1.0.md), [shell final review](../../MAS-02.1-FINAL-REVIEW-v1.0.md), [MAS-03 plan](../../MAS-03-PLAN-v1.1.md) and [QA-02 review](../../QA-02-FINAL-CODEX-REVIEW-v1.0.md). |
| SEC-01 | [Remediation](../../SEC-01-FINAL-REMEDIATION-PLAN-v1.6.md), [tests](../../SEC-01-FINAL-TEST-PLAN-v1.6.md), [Cycle 3 review](../../SEC-01-v1.6-CODEX-FINAL-REVIEW.md), [whiteboard addendum](../../SEC-01-WB-01-IMPLEMENTATION-ADDENDUM-v1.2.md), [whiteboard tests](../../SEC-01-WB-01-TEST-ADDENDUM-v1.2.md), [whiteboard review](../../SEC-01-WB-01-CODEX-FINAL-REVIEW.md) and [publication risks](../../SEC-01-PUBLICATION-RISK-REGISTER-v1.0.md). |
| Agora | [Integration plan](../../AGORA_INTEGRATION_PLAN-v1.0.md), [verification](../../AGORA_INTEGRATION_VERIFICATION_REPORT-v1.0.md) and [closure](../../AGORA_INTEGRATION_CLOSURE_REPORT-v1.0.md). Distinguish adapter, RTC and connected evidence. |
| ENR | [Backlog](../../ENR-01-HYBRID-ENROLLMENT-PLANNING-BACKLOG-v1.0.md), [implementation](../../ENR-01-IMPLEMENTATION-PLAN-v1.0.md), [implementation tests](../../ENR-01-IMPLEMENTATION-TEST-PLAN-v1.0.md), [system tests](../../ENR-01-SYS-TEST-PLAN-v1.0.md) and [release review](../../ENR-01-RELEASE-REVIEW-v1.0.md). |
| EXM | [Diagnostics](../../EXM-01-DIAGNOSTICS-v1.0.md), [implementation](../../EXM-01-IMPLEMENTATION-PLAN-v1.0.md), [architecture tests](../../EXM-01-ARCH-TEST-PLAN-v1.0.md) and [implementation tests](../../EXM-01-IMPLEMENTATION-TEST-PLAN-v1.0.md). |
| STU and brand | [Dashboard addendum](../../STU-01-PERSUBJECT-DASHBOARD-ADDENDUM-v1.0.md), [UI preparation](../../STU-01-UIUX-DESIGN-PREP-v1.0.md) and [BRAND-01 handoff roadmap](../../BRAND-01/06-RECOMMENDATION-AND-ROADMAP-v1.0.md). |
| INT-GATE-01 | Fixture readiness and connected acceptance are defined in [INTEGRATION-TEST-PLAN.md](integration/INTEGRATION-TEST-PLAN.md). Ownership and sequencing rationale are in [system-design-architect.md](specialist-reports/system-design-architect.md). |
| Publication | [Prior publication plan](../../GIT_PUBLICATION_PLAN-v1.1.md), [delivery policy](../../GIT_DELIVERY_POLICY-v1.0.md), [backup verification](../../BACKUP_VERIFICATION_REPORT-v1.0.md) and the [candidate security audit](integration/PUBLICATION-SECURITY-AUDIT.md). |
| Governance | [AGENTS.md](../../../../AGENTS.md), [permanent rules](../../PERMANENT_AGENT_RULES-v1.0.md), [role routing](../../../../.delegate/role-routing.json) and the [task tracker](task-tracker.csv). |

## Cross-review evidence

[Backend](reviews/cross-review-backend-developer.md), [frontend](reviews/cross-review-frontend-developer.md), [performance](reviews/cross-review-performance-engineer.md), [QA](reviews/cross-review-qa-e2e-engineer.md), [security](reviews/cross-review-security-engineer.md), [system design](reviews/cross-review-system-design-architect.md), [UI/UX](reviews/cross-review-ui-ux-auditor.md), [unit tests](reviews/cross-review-unit-test-engineer.md) and [visual design](reviews/cross-review-visual-design-specialist.md). Treat the reported authoring runner exit codes and read-only flags as recorded telemetry. Use fresh candidate evidence for implementation or release approval.

## Architecture deviations awaiting approval

| Original intent | Candidate decision | Proof and approval |
|---|---|---|
| Custom clock interface | Inject framework `TimeProvider` and pass explicit UTC instants to domain methods. | Founder approves UTC and release rules. Verify equality, offset normalization and legacy caller compatibility. |
| MediatR CQRS | Keep current controller, application interface and infrastructure service boundaries for these slices. | Founder approves bounded service delivery. Verify DI, authorization and transactions through normal entry points. |
| Preserve legacy Git ancestry | Use `publish/masarak-clean@c5a4ad2` as reconciliation input. Prefer a clean private publication root. | Founders approve the selected option and signed historical dispositions. [Publication plan](10_GITHUB_PUBLICATION_PLAN.md) |
