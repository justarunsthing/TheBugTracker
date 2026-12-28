# Projects and tickets

Projects belong to a company. Tickets belong to a project and carry comments, history, and attachments.

```mermaid
erDiagram
    Companies ||--o{ Projects : "CompanyId CASCADE"
    Projects ||--o{ Tickets : "ProjectId CASCADE"
    Projects ||--o{ ApplicationUserProject : "ProjectsId CASCADE"
    AspNetUsers ||--o{ ApplicationUserProject : "MembersId CASCADE"

    AspNetUsers ||--o{ Tickets : "SubmitterUserId CASCADE"
    AspNetUsers |o--o{ Tickets : "DeveloperUserId"

    Tickets ||--o{ Comments : "TicketId CASCADE"
    Tickets ||--o{ TicketHistory : "TicketId CASCADE"
    Tickets ||--o{ Attachments : "TicketId CASCADE"

    AspNetUsers ||--o{ Comments : "UserId CASCADE"
    AspNetUsers ||--o{ TicketHistory : "UserId CASCADE"
    AspNetUsers ||--o{ Attachments : "UserId CASCADE"
    Attachments }o--|| Uploads : "UploadId CASCADE"

    Companies {
        int Id "PK"
        text Name
    }

    Projects {
        int Id "PK"
        text Name "required"
        text Description "required"
        timestamptz Created
        timestamptz StartDate
        timestamptz EndDate
        int Priority "0 Low to 3 Urgent"
        bool IsArchived
        int CompanyId "FK"
    }

    ApplicationUserProject {
        text MembersId "PK FK"
        int ProjectsId "PK FK"
    }

    AspNetUsers {
        text Id "PK"
        text FirstName
        text LastName
        int CompanyId "FK"
    }

    Tickets {
        int Id "PK"
        text Title "required"
        text Description "required"
        timestamptz Created
        timestamptz Updated "nullable"
        bool IsArchived
        bool IsArchivedByProject
        int Priority "0 Low to 3 Urgent"
        int Type "see README enum map"
        int Status "0 New to 3 Resolved"
        int ProjectId "FK"
        text SubmitterUserId "FK required"
        text DeveloperUserId "FK nullable"
    }

    Comments {
        int Id "PK"
        text Content "required"
        timestamptz Created
        int TicketId "FK"
        text UserId "FK"
    }

    TicketHistory {
        int Id "PK"
        text Description "required"
        timestamptz Created
        int TicketId "FK"
        text UserId "FK"
    }

    Attachments {
        int Id "PK"
        text FileName "required"
        text Description "nullable"
        timestamptz Created
        uuid UploadId "FK"
        int TicketId "FK"
        text UserId "FK"
    }

    Uploads {
        uuid Id "PK"
        bytea Data
        text Type
    }
```

## Notes

- Archiving a project sets `Projects.IsArchived`. Tickets archived because their project was archived are flagged with `Tickets.IsArchivedByProject`.
- `Tickets.DeveloperUserId` is optional so a ticket can be unassigned. The submitter is required.
- Deleting a ticket cascades to comments, history, and attachments. Deleting an attachment cascades to its `Uploads` row.
- Ticket attachment downloads go through `/api/attachments/{uploadId}`; profile and company images use `/uploads/{id}`.
