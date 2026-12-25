# Contributing to Motora

Thank you for your interest in Motora! Motora is a workshop management platform for automotive repair businesses, built as a monorepo with an ASP.NET Core backend and a Vue.js frontend.

Whether you are fixing a typo, reporting a bug, or implementing a feature, contributions are welcome. You do not need to be an expert to help — clear issues, documentation improvements, and well-scoped pull requests are all valuable. Please read this guide before opening a Pull Request so we can review and merge your work smoothly.

## Getting started

Motora is a monorepo containing two independently deployed applications:

- `Backend/` — ASP.NET Core 8 Web API (`net8.0`), EF Core, SQL Server, JWT/RBAC, Docker.
- `Frontend/` — Vue 3 + Vite single-page application using Vue Router, Pinia, Axios, and Tailwind CSS.
- `.github/workflows/` — GitHub Actions automation (currently the Azure backend deployment workflow).

All Pull Requests should target the **`V1`** branch.

### 1. Fork and clone

1. Fork the repository on GitHub: <https://github.com/IslamTaleb11/Motora/fork>
2. Clone your fork and add the upstream repository:

   ```bash
   git clone https://github.com/<your-username>/Motora.git
   cd Motora
   git remote add upstream https://github.com/IslamTaleb11/Motora.git
   git fetch upstream
   ```

3. Create a branch from the latest `V1` branch:

   ```bash
   git checkout -b feature/<short-description> upstream/V1
   ```

### 2. Set up the backend

Prerequisites:

- The .NET 8 SDK (`8.0.x`) capable of building `net8.0` projects (the Docker image uses `mcr.microsoft.com/dotnet/sdk:8.0`).
- A SQL Server 2019 or later instance for the database and SSMS or `sqlcmd`.
- Docker (optional, only needed if you work on the container build).

For local development, configure the required backend settings as environment variables in your shell (or as local user environment variables). Do not put real credentials in tracked files such as `appsettings.json` or `appsettings.Development.json`. Production values belong in the hosting platform's environment variables, not in this repository.

In PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=<server>;Database=<database>;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
$env:JwtOptions__SecurityKey = "<strong-random-signing-key>"
$env:FrontendUrl = "http://localhost:5173"
```

In bash/zsh:

```bash
export ConnectionStrings__DefaultConnection="Server=<server>;Database=<database>;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
export JwtOptions__SecurityKey="<strong-random-signing-key>"
export FrontendUrl="http://localhost:5173"
```

Registration verification emails require Brevo. Before creating the first account, configure `BrevoSettings__ApiKey` (or `BREVO_API_KEY`), `BrevoSettings__SenderEmail`, and a verified sender in Brevo as described in the [installation guide](README.md#3-configure-the-backend). Initial registration fails and rolls back if Brevo delivery fails; the SMTP fallback is not used for initial registration.

Prepare the database by following [`Database/README.md`](Database/README.md): run all baseline scripts in `Database/Scripts/Baseline/` in order, then every incremental update in `Database/Scripts/Updates/` in ascending version order. Optionally run `Database/Scripts/Seed/SeedReferenceData.sql` for canonical roles and lookup data. After the app is running, create and promote the first verified admin account as described in [`Database/README.md`](Database/README.md#initial-and-reference-data).

Then build and run the API from the repository root:

```bash
dotnet build Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj
dotnet run --project Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj --launch-profile http
```

The HTTP launch profile sets `ASPNETCORE_ENVIRONMENT=Development`, listens on `http://localhost:5267`, and exposes Swagger at `/swagger`. Build the startup project directly with the .NET 8 SDK; `Backend/Motora.slnx` requires .NET SDK 9.0.200 or later to build through the CLI.

### 3. Set up the frontend

Prerequisites:

- Node.js `^20.19.0 || >=22.12.0` and npm (required by Vite 8). Use `npm ci` rather than `npm install` so the committed `Frontend/package-lock.json` is respected.

```bash
cd Frontend
npm ci
```

Create `Frontend/.env` from `Frontend/.env.example` (the file is gitignored):

```bash
cp .env.example .env
```

Set `VITE_API_URL` to your backend origin, for example `http://localhost:5267` when running the API locally, or the Azure App Service URL when testing against the hosted backend. Start the dev server:

```bash
npm run dev
```

The app runs at `http://localhost:5173`. In development, Vite proxies `/api` to `VITE_API_URL` to avoid CORS; in production builds, Axios calls `${VITE_API_URL}/api` directly.

To verify a production build:

```bash
npm run build
```

The output is written to `Frontend/dist`. You can preview it locally with `npm run preview`.

### 4. Build the Docker image (when relevant)

If your change affects the backend container, validate it with:

```bash
docker build -f Backend/Dockerfile -t motora-api Backend
```

The build context must be `Backend/`.

## Project structure

```text
Motora/
├── Database/
│   ├── README.md
│   ├── Changelog.md
│   └── Scripts/
│       ├── Baseline/
│       │   ├── 01_CreateDatabase.sql
│       │   ├── 02_Tables.sql
│       │   └── 03_ConstraintsAndIndexes.sql
│       ├── Seed/
│       │   └── SeedReferenceData.sql
│       └── Updates/
│           └── .gitkeep
├── Backend/
│   ├── Motora.slnx
│   ├── BusinessLayer/          # Services, DTOs, RBAC, email, storage, exceptions
│   ├── DataAccessLayer/        # EF Core AppDbContext, entities, repositories
│   ├── PresentationLayer/
│   │   └── PresentationLayer/  # Controllers, middleware, Program.cs, appsettings
│   ├── Shared/                 # Shared enums and models
│   ├── Dockerfile
│   ├── .dockerignore
│   ├── motora.sql
│   └── BusinessLayer/Motora-Schema.sql
├── Frontend/
│   ├── public/
│   ├── src/
│   │   ├── api/                # Axios modules; shared client in http.js
│   │   ├── assets/
│   │   ├── components/
│   │   ├── composables/
│   │   ├── documentation/
│   │   ├── enums/
│   │   ├── router/
│   │   ├── stores/             # Pinia stores
│   │   ├── utils/
│   │   ├── views/
│   │   ├── App.vue
│   │   ├── main.js
│   │   └── permissions.js
│   ├── package.json
│   ├── package-lock.json
│   ├── vite.config.js
│   ├── vercel.json
│   └── .env.example
├── .github/
│   └── workflows/
│       └── azure-deploy.yml
├── CONTRIBUTING.md
├── README.md
├── LICENSE
└── .gitignore
```

See [README.md](README.md) for the step-by-step installation and configuration guide, architecture overview, environment variable reference, and deployment details.

## Branch naming conventions

Create branches in your fork, not in the upstream repository. Start from the latest `V1` branch and use a short, descriptive, lowercase kebab-case name:

| Prefix | Use for | Example |
| --- | --- | --- |
| `feature/` | New functionality | `feature/invoice-export-filter` |
| `fix/` | Bug fixes | `fix/payroll-period-end-date` |
| `docs/` | Documentation only | `docs/contributing-guide` |
| `refactor/` | Behavior-preserving cleanup | `refactor/repair-order-mapping` |
| `chore/` | Maintenance and tooling | `chore/update-frontend-dependencies` |

Avoid vague names such as `changes`, `test`, or `my-branch`. Keep one logical change per branch.

## Development guidelines

- Preserve existing behavior and public contracts unless the change intentionally modifies them.
- Follow the naming, folder, DTO, service, and repository patterns already used in the codebase.
- Keep changes focused and minimal. Do not introduce unnecessary architectural changes, new frameworks, or dependencies.
- Do not rename namespaces, classes, controllers, services, database objects, or API endpoints as part of an unrelated change.
- Do not edit generated files or build output (`bin/`, `obj/`, `node_modules/`, `dist/`), and do not commit them.
- Update `README.md` or other documentation when you change configuration, commands, environment variables, or user-facing behavior.
- Keep secrets and environment-specific values out of source files, documentation, screenshots, and logs.

## Commit message conventions

Use clear, focused commits with an imperative summary. The recommended format is:

```text
<type>(<optional-scope>): <short summary>
```

Common types:

- `feat` — new feature or capability
- `fix` — bug fix
- `docs` — documentation changes
- `refactor` — code restructuring without behavior changes
- `chore` — maintenance, dependencies, or tooling

Examples:

```text
feat(frontend): add supplier filter to parts list
fix(backend): validate payroll period end date
docs: add contributing guide
refactor(backend): simplify repair order mapping
```

Keep the summary concise and in the imperative mood (for example, "add", not "added"). Use the commit body, when needed, to explain **why** the change was made and reference related issues. Rebase or squash work-in-progress commits before requesting final review if your branch history is noisy.

## Pull Request requirements and review process

1. Rebase your branch onto the latest upstream `V1` branch before opening or updating a Pull Request:

   ```bash
   git fetch upstream
   git rebase upstream/V1
   git push --force-with-lease origin <your-branch>
   ```

2. Open the Pull Request against **`IslamTaleb11/Motora`** branch **`V1`** — not against your fork's default branch.
3. Describe the change clearly:
   - What problem does it solve?
   - What did you change, and why?
   - How did you test it?
   - Which parts of the repository are affected (`Backend/`, `Frontend/`, or both)?
   - Link related issues (for example, `Closes #123`).
4. Include screenshots or a short recording for visible frontend changes, especially for layout, responsive, or permission-related UI updates.
5. Keep the Pull Request focused. Split unrelated changes into separate Pull Requests.
6. Ensure the required validation commands pass (see [Testing requirements](#testing-requirements)).
7. **A Pull Request must be reviewed and approved by a maintainer before merging.** Address review feedback promptly; maintainers may request changes, additional tests, or a smaller scope.
8. Do not commit local environment files, credentials, or build artifacts. Do not include secrets in Pull Request descriptions, screenshots, or logs.

Pull Requests should not be merged by external contributors. Maintainers handle merging after approval.

## Backend-specific contribution guidelines

The backend uses a layered architecture. Keep responsibilities in their existing layers:

- **`PresentationLayer/PresentationLayer/`** — thin controllers, request/response plumbing, middleware, authentication/authorization configuration, and `Program.cs`. Keep business logic out of controllers.
- **`BusinessLayer/`** — services, DTOs (`DTOs/`), authorization policies and permissions (`Authorization/`), email (`Brevo/`), blob storage (`Storage/`), models, enums, and custom exceptions.
- **`DataAccessLayer/`** — EF Core `AppDbContext`, entity classes (`Entities/`), models, and repositories (`Repositories/`).
- **`Shared/`** — shared enums and models.

Guidelines:

- Follow the existing service/repository patterns and constructor-injection style.
- Put new DTOs in the appropriate `BusinessLayer/DTOs/<Feature>/` folder and keep validation attributes consistent with existing DTOs.
- Keep permission definitions synchronized. Backend permissions live in `Backend/BusinessLayer/Authorization/Permissions.cs` and `RolePermissions.cs`; the frontend mirror lives in `Frontend/src/permissions.js`. Cite and check both sides when changing RBAC behavior.
- Do not rename existing routes, controllers, namespaces, entity/table names, or database objects in unrelated changes.
- Avoid breaking changes to existing API contracts. If a contract must change, document it in the Pull Request and update the frontend client in the same change where applicable.
- Keep `Backend/Dockerfile` and `.dockerignore` paths consistent with the solution structure if you touch container configuration. The Docker build context is `Backend/`.

## Database-specific contribution guidelines

Motora is Database-First and uses an immutable **Baseline + Incremental SQL Updates** workflow. SQL scripts are the source of truth; EF Core migrations are not used.

- Never modify the published baseline scripts in `Database/Scripts/Baseline/` to introduce a new schema change.
- Add every schema change as the next numbered script in `Database/Scripts/Updates/` (for example `V001_AddVehicleRegistrationNumber.sql`), with transaction handling and, once version tracking is initialized, a `dbo.DatabaseVersion` insert.
- Add a matching entry to `Database/Changelog.md` in the same Pull Request, and include any necessary backend changes.
- Test the new update against a database created from the baseline and all previous updates, and verify the complete fresh-install chain.
- Never modify or delete published updates or historical changelog entries; correct published changes with a new numbered update.
- Keep optional reference-data seed scripts under `Database/Scripts/Seed/`; they must be idempotent, transactional, contain only non-sensitive reference data (never users, credentials, or production data), and be documented in `Database/Changelog.md`.
- Call out any required local database changes in your Pull Request, and never commit production data, credentials, or `.bak` backups.
- See [`Database/README.md`](Database/README.md) for the full installation, existing-developer update, version-tracking, transaction/failure, and contributor workflows.

## Frontend-specific contribution guidelines

The frontend is a Vue 3 single-page application using Vite, Vue Router, Pinia, Axios, and Tailwind CSS.

- Follow the existing Vue Single File Component style, primarily `<script setup>` with Composition API patterns.
- Place route-level pages in `src/views/`, reusable UI in `src/components/`, shared state in `src/stores/`, and API wrappers in `src/api/`.
- Use the shared Axios instance in `src/api/http.js` rather than creating separate Axios clients. It attaches the JWT bearer token and handles token refresh.
- Keep API calls in `src/api/` modules instead of scattering request logic across views.
- Respect the existing permission helpers in `src/permissions.js` and route/UI guards when adding or changing screens. Keep permission names aligned with the backend definitions.
- Follow the existing Tailwind CSS and component styling conventions rather than adding a new styling library.
- Preserve SPA routing and `Frontend/vercel.json` rewrites. Do not remove them or change the deployment configuration in unrelated Pull Requests.
- `VITE_API_URL` is the only frontend environment variable. It is public and embedded at build time — never put secrets, private API keys, or server credentials in `VITE_*` variables or anywhere in `Frontend/`.
- Do not commit `Frontend/.env`, `Frontend/dist/`, or `node_modules/`.

## Testing requirements

The repository currently does **not** include an automated test project or frontend lint/unit-test scripts. Contributors are expected to validate their changes with the builds below and with appropriate manual checks.

### Required checks

Run the checks relevant to your change, and both if you changed shared behavior or both applications:

- Backend build (works with the .NET 8 SDK; `Backend/Motora.slnx` requires .NET SDK 9.0.200+ if you prefer building the solution):

  ```bash
  dotnet build Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj
  ```

- Frontend dependency install and production build:

  ```bash
  cd Frontend
  npm ci
  npm run build
  ```

- Backend container build (when `Backend/Dockerfile`, project references, or dependencies change):

  ```bash
  docker build -f Backend/Dockerfile -t motora-api Backend
  ```

### Manual verification

- For backend changes, run the API locally and exercise the affected endpoints, including authentication/authorization behavior when relevant. Confirm the API starts cleanly and Swagger loads in Development.
- For frontend changes, run `npm run dev` and verify the affected screens, navigation, forms, error states, and permission-gated actions. Check that requests target the configured `VITE_API_URL` backend.
- For RBAC changes, verify both the backend enforcement and the frontend UI behavior for allowed and denied actions.
- For deployment-related configuration changes, keep them minimal and do not hardcode credentials.

## Security guidelines

Security issues and leaked credentials are taken seriously. Never commit or publish:

- `.env` files or any environment-specific configuration
- Database passwords or connection strings
- JWT signing keys
- Brevo API keys, SMTP usernames/passwords, or other email credentials
- Azure credentials, storage connection strings, SAS tokens, or publish profiles
- Any other secret, token, private key, or production configuration

Use the tracked `.env.example` files and placeholder values in documentation. Configure real values through local untracked environment files, user-level environment variables, GitHub Secrets, Azure App Service application settings, or Vercel environment variables as appropriate.

If you accidentally expose a secret, do not open a public issue with the value. Remove it from your branch, notify the maintainers privately, and rotate the affected credential. External contributors do not have access to deployment secrets or production infrastructure, and should not request or attempt to access them.

## Deployment workflow

Deployments are handled by the maintainers and the connected hosting platforms. External contributors only need to open and update Pull Requests; they must not modify GitHub Actions workflows, repository secrets, deployment configurations, or production infrastructure.

- **Backend (`Backend/`)**: Pushes that change files under `Backend/**` (or the workflow file itself) on the `V1` branch trigger `.github/workflows/azure-deploy.yml`. The workflow builds the Docker image with context `Backend/` and Dockerfile `Backend/Dockerfile`, pushes `ghcr.io/islamtaleb11/motora-api:<commit-sha>` to GitHub Container Registry using the automatic `GITHUB_TOKEN`, and deploys that image to the existing Azure App Service `motora-api` using the repository secret `AZURE_WEBAPP_PUBLISH_PROFILE`. The workflow can also be started manually by maintainers.
- **Frontend (`Frontend/`)**: Vercel is connected to the repository with its project root set to `Frontend/`. Changes under `Frontend/` are built with `npm run build` and deployed by Vercel independently of Azure. Production configuration includes the public `VITE_API_URL` environment variable and the existing custom domains.
- **Documentation and other root files**: Changes outside `Backend/` and `Frontend/` do not trigger the Azure backend workflow. Do not rely on a Pull Request to deploy anything; deployment happens only after changes are merged into `V1` by a maintainer.

Do not attempt to add, read, or change secrets in a Pull Request. Do not modify workflows or deployment configs unless a maintainer explicitly asks for that change in a dedicated issue or Pull Request.

## Reporting bugs and suggesting features

Use GitHub Issues: <https://github.com/IslamTaleb11/Motora/issues>. Search existing issues first to avoid duplicates.

### Reporting a bug

Include:

- A concise, specific title.
- Steps to reproduce the problem.
- Expected behavior and actual behavior.
- Whether the issue affects the backend, frontend, or both.
- Environment details (browser, operating system, .NET/Node versions where relevant).
- Screenshots, console output, or error messages with secrets and personal data removed.

### Suggesting a feature

Describe:

- The problem or workflow need the feature addresses.
- Your proposed behavior or solution.
- Which area it affects (`Backend/`, `Frontend/`, or both).
- Any alternatives you considered or additional context.

For security vulnerabilities, do not open a public issue with exploit details or credentials. Report the issue privately to the repository maintainers through GitHub instead.

## Thank you

Thank you for helping improve Motora. Clear communication, focused Pull Requests, and respectful reviews make the project better for everyone.
