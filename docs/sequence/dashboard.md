# Load the dashboard

The dashboard loads after the first render. The API returns metrics for the signed-in user's company only: project and ticket counts, the five most recently updated tickets, and the chart series.

```mermaid
sequenceDiagram
    actor User
    participant Page as Dashboard page
    participant WASM as WASM company service
    participant API as Company API
    participant Repo as Company repository
    participant DB as PostgreSQL

    User->>Page: Open /dashboard
    Page-->>User: Show the loading state
    Page->>WASM: GetDashboardDataAsync
    WASM->>API: GET /api/company/dashboard
    API->>API: Read CompanyId from the signed-in user
    API->>Repo: GetDashboardDataAsync
    Repo->>DB: Count unarchived projects and tickets for the company
    Repo->>DB: Load the five most recently updated tickets
    Repo->>DB: Build the monthly and category chart data
    DB-->>Repo: Company-scoped rows
    Repo-->>API: DashboardDTO
    API-->>WASM: JSON dashboard
    WASM-->>Page: DashboardDTO
    Page-->>User: Render counts, recent tickets, and charts
```
