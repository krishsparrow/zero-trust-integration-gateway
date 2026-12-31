# Zero-Trust Enterprise Integration Gateway — Build Roadmap

> Reference file for daily `/plan` sessions. Do NOT jump ahead to future days unless explicitly requested.

## Tier 1: Beginner — End-to-End Working API (`v1-beginner`)
- [x] **Day 1:** ASP.NET Core Web API (`Gateway.Api`), immutable domain model, request DTO, thread-safe `InMemoryEventStore`, DI lifetimes, `.http` harness, xUnit tests.
- [ ] **Day 2:** Entity Framework Core (`GatewayDbContext`, unique index on `EventId`), local SQL Server via Docker, `SqlEventStore` (Scoped DI), EF migrations.
- [ ] **Day 3:** Custom `CorrelationIdMiddleware` (`X-Correlation-ID` propagation + `ILogger.BeginScope`), clean pipeline ordering.
- [ ] **Day 4:** First Azure deployment (App Service + Azure SQL with standard firewall rules), live smoke test, `git tag v1-beginner`.

## Tier 2: Intermediate — Event-Driven & Resilient (`v2-intermediate`)
- [ ] **Day 5:** Decouple `POST /api/events` with Azure Service Bus (`events-inbound`), `DefaultAzureCredential`, `202 Accepted`.
- [ ] **Days 6–7:** Add `.NET` isolated-worker Azure Function (`Gateway.Function`) with Service Bus trigger (`AutoCompleteMessages = false`), SQL-enforced idempotency, and explicit DLQ routing for poison payloads.
- [ ] **Day 8:** Archive malformed payloads to Azure Blob Storage (`failed-events`) and wire Application Insights for end-to-end `CorrelationId` tracing.
- [ ] **Day 9:** Refactor core decision logic for unit testing with xUnit + NSubstitute, `git tag v2-intermediate`.

## Tier 3: Advanced — Zero-Trust Enterprise Architecture (`v3-advanced`)
- [ ] **Day 10:** Key Vault (RBAC), User-Assigned Managed Identities (`id-gateway-api`, `id-gateway-worker`), least-privilege RBAC, disable SAS/local auth and remove all connection strings.
- [ ] **Day 11:** Hub-and-Spoke VNet (`vnet-hub`, `vnet-spoke-prod`), NSGs, Private Endpoints + Private DNS Zones (`privatelink.*`), disable public network access (Portal lab first).
- [ ] **Day 12:** Multi-stage Dockerfiles, ACR (`AcrPull`), VNet-integrated Azure Container Apps Environment (`snet-app` delegated to `Microsoft.App/environments`).
- [ ] **Day 13:** Tear down Portal lab; codify all infra in modular Bicep (`infra/modules/`), Deployment Stacks, OIDC GitHub Actions CI/CD, and `infra/teardown.sh`.
- [ ] **Day 14:** Architecture diagram (`docs/architecture.md` with CAF Landing Zone / ExpressRoute / WAF extensions) and 3 ADRs in `docs/adr/`.
- [ ] **Day 15:** Execute Deliberate Break drills (public IP block, RBAC revocation, poison payload/idempotency), log in `docs/troubleshooting-runbook.md`, `git tag v3-advanced`.
