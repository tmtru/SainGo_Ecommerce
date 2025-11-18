# SainGo Platform

A production-ready commerce platform that I designed and implemented end-to-end. The monorepo contains the customer web experience (`ekomart`, built with Next.js 14 + Tailwind CSS) and the ASP.NET Core 8 backend (`SainGo_Shop`). This README doubles as my project portfolio piece—highlighting the architecture, the feature set, and the practices I follow when building for scale.

## Table of contents

1. [Project highlights](#project-highlights)
2. [Repository layout](#repository-layout)
3. [Architecture & tech stack](#architecture--tech-stack)
4. [Key features](#key-features)
5. [Getting started](#getting-started)
6. [Environment configuration](#environment-configuration)
7. [Testing & quality](#testing--quality)
8. [Deployment guidance](#deployment-guidance)
9. [Roadmap ideas](#roadmap-ideas)
10. [Contact](#contact)

## Project highlights

- Built a real-world e-commerce workflow: catalog browsing, cart/checkout, order tracking, and an account portal with nutrition analytics.
- Implemented a clean architecture backend with JWT authentication, role-based authorization, and integrations (Cloudinary, GHN shipping, MoMo payments, SMTP email).
- Crafted a modern frontend using the Next.js App Router, Suspense-ready data layers, Tailwind styling, and client-side state for nutrition tracking plus account insights.
- Built inventory management workflows (variants, stock tracking, paginated admin listings) that sync with the storefront and checkout pipeline.
- Focused on security: secrets are never committed; production-ready config guidance is baked into this README and the `.gitignore` rules.

## Repository layout

| Path | Description |
| --- | --- |
| `ekomart/` | Customer-facing storefront (Next.js 14, TypeScript, Tailwind, custom UI components). |
| `SainGo_Shop/` | ASP.NET Core Web API solution with Application/Domain/Infrastructure layers plus external service adapters. |

## Architecture & tech stack

**Frontend**
- Next.js 14 (App Router) + React Server Components
- Tailwind CSS & Headless UI building blocks
- Client-side utilities (`src/lib/`) for storage, nutrition tracking, and data formatting
- Toast notifications, custom hooks (`AuthContext`, `CartContext`), and modular feature folders (banner, product, testimonials, etc.)

**Backend**
- .NET 8 Web API with Clean Architecture
- Entity Framework Core + MySQL 8 (see `SaingomartContext` in `Infrastructure/Data`)
- JWT auth with refresh tokens, middleware for custom error handling, and Swagger-secured API documentation
- Integration services: Cloudinary (media uploads), GHN (shipping), MoMo (payments), SMTP (transactional email)

## Key features

| Area | Highlights |
| --- | --- |
| Storefront UI | Responsive design, hero banners, featured collections, blog snippets, testimonial sliders, and reusable UI primitives. |
| Nutrition tracking | Orders automatically log calories/macros client-side; users view daily/rolling totals and clear history inside the account portal. |
| Inventory management | Admin tools for creating products/variants, adjusting stock, and syncing availability with storefront/category pages. |
| Checkout & account | Multi-step checkout, saved addresses with GHN lookups, order timelines, and JWT-authenticated profile management. |
| Backend services | Clean DI registration (`DependencyInjection.cs`), GHN shipping calculators, Cloudinary image management, MoMo payment callbacks, and robust error middleware. |

## Getting started

### 1. Clone & prerequisites

- Node.js 18+
- .NET SDK 8.0+
- MySQL 8.x
- Git + a shell (PowerShell on Windows works great)

### 2. Backend (`SainGo_Shop`)

```bash
cd SainGo_Shop
dotnet restore
dotnet ef database update
dotnet run --project Base1_ProjectPRN/SainGoMart.csproj
```

Key folders to understand:
- `Application/`, `Domain/`, `Infrastructure/`: the clean architecture layers with CQRS-friendly services and repositories.
- `Base1_ProjectPRN/`: ASP.NET Core host project (`Program.cs`, middleware, `appsettings.json`).
- `Infrastructure/Services`: integrations for tokens, Cloudinary, GHN, MoMo, email.

### 3. Frontend (`ekomart`)

```bash
cd ekomart
npm install
npm run dev
```

Important folders:
- `src/app/`: Next.js routes including checkout, account, dashboard, and marketing pages.
- `src/components/`: Feature-specific UI (header/footer, product cards, modals, testimonials, etc.).
- `src/lib/`: Utilities such as `nutritionTracker.ts`, `storage.ts`, `stringsUtils.tsx`.

## Environment configuration

Never commit real secrets. The checked-in `Base1_ProjectPRN/appsettings.json` uses placeholder strings (`YOUR_*`). Populating real values happens locally:

1. Copy `Base1_ProjectPRN/appsettings.json` → `appsettings.Development.json` (already ignored by `.gitignore`).
2. Fill in database credentials, JWT secret, Cloudinary keys, GHN token, SMTP app password, MoMo credentials, etc.
3. Optionally use the .NET user-secrets store:

```bash
cd SainGo_Shop/Base1_ProjectPRN
dotnet user-secrets init
dotnet user-secrets set "Jwt:Secret" "super-secret-value"
```

Environment variable mapping samples:

| Key | Env Var | Purpose |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | MySQL connection string. |
| `Jwt:Secret` | `Jwt__Secret` | Token signing secret. |
| `Cloudinary:ApiSecret` | `Cloudinary__ApiSecret` | Cloudinary API secret. |
| `Email:SmtpPass` | `Email__SmtpPass` | Gmail/SMTP app password. |
| `MomoAPI:SecretKey` | `MomoAPI__SecretKey` | MoMo payment key. |

Frontend secrets live in `ekomart/.env.local` (Next.js ignores this by default). Typical keys include `NEXT_PUBLIC_API_BASE_URL`, `NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME`, etc.

## Testing & quality

```bash
# Backend tests
cd SainGo_Shop
dotnet test

# Frontend linting/tests
cd ekomart
npm run lint
```

- The backend uses integration tests under `Test/` to verify repositories, services, and controllers.
- ESLint + TypeScript guard UI quality; extend with `npm run test` once component tests are added.
- Add a CI pipeline (GitHub Actions) that runs both commands before merging PRs.

## Deployment guidance

**Backend**
- Publish via `dotnet publish -c Release` and host on IIS, Azure App Service, or any container platform.
- Keep secrets in environment variables, Azure Key Vault, AWS Parameter Store, or Docker secrets.

**Frontend**
- Deploy to Vercel/Netlify or any static host; set env vars in the platform UI.
- Nutrition tracking relies on `localStorage`, so the feature works without extra backend round trips.

## Roadmap ideas

- Add automated integration tests that run against ephemeral MySQL containers in CI.
- Expose GraphQL endpoints for richer client access.
- Expand the nutrition tracker with goal setting and push notifications.
- Containerize the stack with Docker Compose for one-command onboarding.

## Contact

Questions about the codebase or opportunities to collaborate? Reach out via email (replace with your address) or open an issue. I’m actively looking for opportunities where I can bring full-stack expertise, strong product sense, and attention to developer experience.

Thanks for checking out SainGo—feedback is welcome!
