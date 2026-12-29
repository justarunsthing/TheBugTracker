# Update a ticket

Saving a ticket compares the old and new values. Each changed field becomes a history entry. If the developer changes, the previous developer is notified of the unassignment and the new developer is notified of the assignment. Other changes notify the assigned developer when someone else made them. The submitter is notified when someone else changed the ticket.

```mermaid
sequenceDiagram
    actor User
    participant Page as Edit ticket page
    participant WASM as WASM ticket service
    participant API as Tickets API
    participant Repo as Ticket repository
    participant DB as PostgreSQL

    User->>Page: Save ticket changes
    Page->>WASM: UpdateTicketAsync
    WASM->>API: PUT /api/Tickets/{id}
    API->>Repo: UpdateTicketAsync
    Repo->>DB: Load the current ticket for the user's company
    Repo->>Repo: Compare status, type, priority, title, description, and developer
    Repo->>DB: Save the ticket and history entries

    opt Developer changed
        Repo->>DB: Notify the previous developer if there was one
        Repo->>DB: Notify the new developer if one was assigned
    end
    opt Other fields changed and a different developer is assigned
        Repo->>DB: Notify the assigned developer
    end
    opt Any field changed and the editor is not the submitter
        Repo->>DB: Notify the submitter
    end

    API-->>WASM: 204 No Content
    WASM-->>Page: Success
    Page-->>User: Return to the ticket details
```
