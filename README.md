# .NET 9 Multi-Tenant SaaS Clean Architecture Starter

Production-ready reference architecture for multi-tenant SaaS platforms in **ASP.NET Core (.NET 9)** featuring tenant isolation middleware, SignalR real-time event hubs, idempotent webhook guards, Docker + Traefik TLS deployment, and GitHub Actions CI.

```mermaid
flowchart LR
    C["Web / Mobile Clients"] --> T["Traefik TLS Edge"]
    T --> API["ASP.NET Core .NET 9 API"]
    API --> M["Tenant Resolution Middleware"]
    M --> APP["Application Layer (CQRS)"]
    APP --> DB["SQL Server / PostgreSQL"]
    API --> HUB["SignalR Real-Time Hub"]
```

## Key Production Patterns
- **Multi-Tenant Resolution (`TenantResolutionMiddleware.cs`):** Resolves `X-Tenant-Id` header or subdomain into a scoped `ITenantContext` per request.
- **Real-Time SignalR Hub (`NotificationsHub.cs`):** Per-tenant isolated SignalR groups (`tenant:{id}`) for live dashboards and alerts.
- **Idempotent Webhook Guard (`WebhookIdempotencyGuard.cs`):** Prevents duplicate Stripe / Telnyx webhook processing under concurrent retries.
- **Containerized Deployment:** Multi-stage `Dockerfile` + `docker-compose.yml` wired for Traefik Let's Encrypt TLS.

## Quick Start
```bash
dotnet restore src/SaaS.Api/SaaS.Api.csproj
dotnet run --project src/SaaS.Api/SaaS.Api.csproj
```
Or with Docker:
```bash
docker compose up --build
```

## Author
**Abdelrahman Mostafa** — Senior Full-Stack, Mobile, VoIP & AI Systems Engineer  
🌐 [abdoabudeif.me](https://abdoabudeif.me) · 💼 [LinkedIn](https://www.linkedin.com/in/abdelrahman-mohamed-978817273/) · ⭐ [Upwork (5.0★)](https://www.upwork.com/freelancers/~01448c570fc7f814d5)
