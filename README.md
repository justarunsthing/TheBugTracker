# The Bug Tracker

A multi-tenant bug tracker built with Blazor. Companies register a workspace, invite teammates, manage projects, and track tickets with comments, attachments, history, dashboards, and real-time notifications.

**Live site:** [https://justarunsthing-thebugtracker.onrender.com](https://justarunsthing-thebugtracker.onrender.com)

The live app runs on Render. A sleeping free instance can take a short time to wake on the first visit.

## Links

| | |
| --- | --- |
| Live site | [justarunsthing-thebugtracker.onrender.com](https://justarunsthing-thebugtracker.onrender.com) |
| Source | [github.com/justarunsthing/TheBugTracker](https://github.com/justarunsthing/TheBugTracker) |
| API docs | [Scalar UI](https://justarunsthing-thebugtracker.onrender.com/scalar/v1) |
| OpenAPI | [openapi/v1.json](https://justarunsthing-thebugtracker.onrender.com/openapi/v1.json) |
| GitHub | [github.com/justarunsthing](https://github.com/justarunsthing) |
| Instagram | [instagram.com/justarunsthing](https://instagram.com/justarunsthing) |

## Demo login

Open [Login](https://justarunsthing-thebugtracker.onrender.com/Account/Login) and choose a demo role. No password is required.

| Role | What you can try |
| --- | --- |
| Admin | Company workspace, members, invites, projects, and tickets |
| Project Manager | Assigned projects, team tickets, and project updates |
| Developer | Tickets assigned for development |
| Submitter | Tickets submitted to a project |

You can also [register a company](https://justarunsthing-thebugtracker.onrender.com/Account/Register) and invite users by email.

## Features

- **Multi-tenancy.** Each company has its own workspace, members, projects, and tickets.
- **Role-based access.** Admin, Project Manager, Developer, and Submitter roles control what each person can see and change.
- **Projects.** Create projects with dates and priority, assign a project manager, and manage the team.
- **Tickets.** Submit, assign, update, resolve, and archive tickets. Each ticket has type, priority, status, comments, attachments, and history.
- **Dashboard.** Company metrics, recent tickets, deadlines, and ApexCharts summaries.
- **Notifications.** In-app alerts for project, ticket, and company activity, delivered over SignalR.
- **API.** Cookie-authenticated endpoints used by the WebAssembly client, documented with Scalar.

## Screenshots

### Home

![Home page](docs/screenshots/home.png)

### Login

![Login and demo login](docs/screenshots/login.png)

### Dashboard

![Admin dashboard](docs/screenshots/dashboard.png)

### Projects

![Active projects](docs/screenshots/projects.png)

### Project details

![Project details](docs/screenshots/project-details.png)

### Tickets

![Open tickets](docs/screenshots/tickets.png)

### Ticket details

![Ticket details](docs/screenshots/ticket-details.png)

### Company

![Company details and members](docs/screenshots/company.png)

### API documentation

![Scalar API documentation](docs/screenshots/api-spec.png)

## Tech stack

- .NET 10, Blazor Interactive Auto, and WebAssembly
- ASP.NET Core Identity and Web API
- PostgreSQL with EF Core, hosted on Neon
- MudBlazor, Bootstrap, and ApexCharts
- SignalR notifications
- Brevo transactional email
- Scalar OpenAPI docs
- Render hosting

## Documentation

- [Entity-relationship diagrams](docs/er/README.md)
- [Sequence diagrams](docs/sequence/README.md)

## Run locally

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Set a PostgreSQL connection string and a Brevo API key:

```bash
dotnet user-secrets set "ConnectionStrings:DbConnection" "Host=localhost;Database=TheBugTracker;Username=postgres;Password=YOUR_PASSWORD" --project TheBugTracker
dotnet user-secrets set "Brevo:ApiKey" "YOUR_BREVO_API_KEY" --project TheBugTracker
```

3. Start the app:

```bash
dotnet run --project TheBugTracker --launch-profile https
```

The app applies migrations and seeds demo data on startup. Open [https://localhost:7112](https://localhost:7112).
