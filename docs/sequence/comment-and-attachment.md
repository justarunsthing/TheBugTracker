# Comment and attachment

Comments and attachments are added from the ticket details page. Only the submitter, assigned developer, project manager, or an admin can add them. A comment notifies the submitter, the developer, and earlier commenters, except the author. An attachment stores the file bytes in `Uploads` and notifies the submitter and developer, except the uploader.

## Add a comment

```mermaid
sequenceDiagram
    actor User
    participant Page as Ticket details page
    participant WASM as WASM ticket service
    participant API as Tickets API
    participant Repo as Ticket repository
    participant DB as PostgreSQL

    User->>Page: Submit a comment
    Page->>WASM: CreateCommentAsync
    WASM->>API: POST /api/Tickets/comments/{ticketId}
    API->>Repo: CreateCommentAsync
    Repo->>DB: Check that the user can edit the ticket
    alt User cannot comment
        API-->>Page: 403 Forbidden
    else User can comment
        Repo->>DB: Insert the comment
        Repo->>DB: Notify the submitter, developer, and earlier commenters except the author
        API-->>WASM: Created comment
        Page->>WASM: GetTicketByIdAsync
        WASM->>API: GET /api/Tickets/{id}
        API-->>Page: Ticket with the new comment
        Page-->>User: Show the updated ticket
    end
```

## Upload an attachment

```mermaid
sequenceDiagram
    actor User
    participant Page as Ticket details page
    participant WASM as WASM ticket service
    participant API as Tickets API
    participant Repo as Ticket repository
    participant DB as PostgreSQL

    User->>Page: Choose a file and upload
    Page->>Page: Read the file bytes
    Page->>WASM: CreateTicketAttachmentAsync
    WASM->>API: POST /api/Tickets/{ticketId}/attachments
    API->>API: Reject a file over the size limit
    API->>Repo: CreateTicketAttachmentAsync
    Repo->>DB: Check that the user can edit the ticket
    Repo->>DB: Insert the Upload bytes and the attachment
    Repo->>DB: Notify the submitter and developer except the uploader
    API-->>WASM: Created attachment
    Page->>WASM: GetTicketByIdAsync
    WASM->>API: GET /api/Tickets/{id}
    API-->>Page: Ticket with the new attachment
    Page-->>User: Show the updated ticket
```
