# Sequence diagrams

These diagrams show the main request flows in The Bug Tracker. They follow the code, not a generic bug-tracker design.

GitHub, GitLab, and many Markdown viewers render the Mermaid `sequenceDiagram` blocks. If a viewer does not, open the `.md` file in an editor with Mermaid support.

## Diagrams

| File | Flow |
|------|------|
| [register-company.md](register-company.md) | Register a new company and confirm the admin email |
| [login.md](login.md) | Password login and demo login |
| [invite-and-join.md](invite-and-join.md) | Admin invite, Brevo email, and invite registration |
| [create-project.md](create-project.md) | Create a project and notify admins and members |
| [submit-ticket.md](submit-ticket.md) | Submit a ticket, write history, and notify the project manager and developer |
| [update-ticket.md](update-ticket.md) | Update a ticket, record history, and notify the submitter and developer |
| [comment-and-attachment.md](comment-and-attachment.md) | Add a comment or upload a ticket attachment |
| [dashboard.md](dashboard.md) | Load company-scoped dashboard metrics |
| [notifications.md](notifications.md) | Load the notification menu and mark a notification as read |
| [reset-password.md](reset-password.md) | Request a password reset and set a new password |

## Request path

Account pages run on the server and talk to Identity, the database, and Brevo directly.

App pages use Blazor Interactive Auto. The diagrams below show the WebAssembly path: the page calls a WASM service, the service calls an authorized API, and the API uses the signed-in user's company and role. During server interactivity, the same page calls the DTO service directly and skips the HTTP hop.

```mermaid
sequenceDiagram
    actor User
    participant Page as Blazor page
    participant WASM as WASM service
    participant API as API controller
    participant Service as DTO service
    participant Repo as Repository
    participant DB as PostgreSQL

    User->>Page: Open page or submit form
    Page->>WASM: Call ITicketDTOService or similar
    WASM->>API: HTTP request with auth cookie
    API->>API: Read UserInfo from the signed-in user
    API->>Service: Call the matching service method
    Service->>Repo: Load or save company-scoped data
    Repo->>DB: Query or update
    DB-->>Repo: Rows
    Repo-->>Service: Entities
    Service-->>API: DTOs
    API-->>WASM: JSON response
    WASM-->>Page: Result
    Page-->>User: Render the page
```

## Notes

- Every signed-in user belongs to one company. API queries filter by that company.
- Roles are Admin, Project Manager, Developer, and Submitter.
- In-app notifications are rows in PostgreSQL. The notification menu loads them over HTTP.
- Transactional email goes through Brevo: account confirmation, password reset, and invites.
- Ticket file bytes are stored in `Uploads`.
