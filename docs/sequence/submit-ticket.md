# Submit a ticket

A project member submits a ticket for a project in their company. Only an Admin, or the Project Manager assigned to that project, can set the developer. The repository writes a created history entry, and an assigned history entry when a developer is set. The project manager is notified unless they created the ticket. An assigned developer is also notified.

```mermaid
sequenceDiagram
    actor User
    participant Page as Create ticket page
    participant WASM as WASM ticket service
    participant API as Tickets API
    participant Repo as Ticket repository
    participant DB as PostgreSQL

    User->>Page: Submit ticket details
    Page->>Page: Clear the developer unless the user can assign one
    Page->>WASM: CreateTicketAsync
    WASM->>API: POST /api/Tickets
    API->>Repo: CreateTicketAsync
    Repo->>DB: Confirm the project belongs to the user's company
    alt Project is missing or outside the company
        API-->>Page: 400 Bad Request
        Page-->>User: Show the error
    else Project is valid
        Repo->>DB: Insert the ticket
        Repo->>DB: Add history for ticket created
        opt Developer assigned
            Repo->>DB: Add history for the assignment
            Repo->>DB: Notify the developer
        end
        opt Project manager is not the creator
            Repo->>DB: Notify the project manager
        end
        DB-->>Repo: Saved
        API-->>WASM: 201 Created with the ticket
        WASM-->>Page: TicketDTO
        Page-->>User: Open the new ticket
    end
```
