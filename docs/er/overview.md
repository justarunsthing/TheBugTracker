# Overview

High-level relationships for the application tables. Identity satellite tables are in [identity.md](identity.md). Column-level detail is in the domain diagrams and [schema.dbml](schema.dbml).

```mermaid
erDiagram
    Companies ||--o{ AspNetUsers : "members (CASCADE)"
    Companies ||--o{ Projects : "owns (CASCADE)"
    Companies ||--o{ Invites : "issues (CASCADE)"
    Companies }o--o| Uploads : "logo ImageId"

    AspNetUsers }o--o| Uploads : "avatar ProfilePictureId"
    AspNetUsers }o--o{ Projects : "ApplicationUserProject"
    AspNetUsers ||--o{ Tickets : "submits SubmitterUserId (CASCADE)"
    AspNetUsers |o--o{ Tickets : "assigned DeveloperUserId"
    AspNetUsers ||--o{ Comments : "writes (CASCADE)"
    AspNetUsers ||--o{ TicketHistory : "records (CASCADE)"
    AspNetUsers ||--o{ Attachments : "uploads (CASCADE)"
    AspNetUsers |o--o{ Invites : "sends InvitorId"
    AspNetUsers |o--o{ Invites : "accepts InviteeId"
    AspNetUsers ||--o{ Notifications : "receives (CASCADE)"
    AspNetUsers ||--o{ Notifications : "sends (CASCADE)"

    Projects ||--o{ Tickets : "contains (CASCADE)"
    Projects ||--o{ Invites : "targets (CASCADE)"
    Projects |o--o{ Notifications : "optional ProjectId"

    Tickets ||--o{ Comments : "has (CASCADE)"
    Tickets ||--o{ TicketHistory : "has (CASCADE)"
    Tickets ||--o{ Attachments : "has (CASCADE)"
    Tickets |o--o{ Notifications : "optional TicketId"

    Attachments }o--|| Uploads : "file (CASCADE)"

    Companies {
        int Id "PK"
        text Name
        text Description
        uuid ImageId "FK"
    }

    AspNetUsers {
        text Id "PK"
        text FirstName
        text LastName
        uuid ProfilePictureId "FK"
        int CompanyId "FK"
        varchar Email
    }

    Projects {
        int Id "PK"
        text Name
        int CompanyId "FK"
        int Priority
        bool IsArchived
    }

    ApplicationUserProject {
        text MembersId "PK FK"
        int ProjectsId "PK FK"
    }

    Tickets {
        int Id "PK"
        text Title
        int ProjectId "FK"
        text SubmitterUserId "FK"
        text DeveloperUserId "FK"
        int Status
        int Priority
        int Type
    }

    Comments {
        int Id "PK"
        int TicketId "FK"
        text UserId "FK"
        text Content
    }

    TicketHistory {
        int Id "PK"
        int TicketId "FK"
        text UserId "FK"
        text Description
    }

    Attachments {
        int Id "PK"
        int TicketId "FK"
        uuid UploadId "FK"
        text UserId "FK"
        text FileName
    }

    Uploads {
        uuid Id "PK"
        bytea Data
        text Type
    }

    Invites {
        int Id "PK"
        int CompanyId "FK"
        int ProjectId "FK"
        text InvitorId "FK"
        text InviteeId "FK"
        text InviteeEmail
        bool IsValid
    }

    Notifications {
        int Id "PK"
        text RecipientId "FK"
        text SenderId "FK"
        int ProjectId "FK"
        int TicketId "FK"
        int Type
        bool HasBeenViewed
    }
```

## Cardinality summary

| From | To | Cardinality | Foreign key |
|------|----|-------------|-------------|
| Companies | AspNetUsers | 1 to many | `AspNetUsers.CompanyId` |
| Companies | Projects | 1 to many | `Projects.CompanyId` |
| Companies | Invites | 1 to many | `Invites.CompanyId` |
| Companies | Uploads | many to 0..1 | `Companies.ImageId` |
| AspNetUsers | Uploads | many to 0..1 | `AspNetUsers.ProfilePictureId` |
| AspNetUsers | Projects | many to many | `ApplicationUserProject` |
| Projects | Tickets | 1 to many | `Tickets.ProjectId` |
| AspNetUsers | Tickets | 1 to many | `Tickets.SubmitterUserId` (required) |
| AspNetUsers | Tickets | 0..1 to many | `Tickets.DeveloperUserId` (optional) |
| Tickets | Comments | 1 to many | `Comments.TicketId` |
| Tickets | TicketHistory | 1 to many | `TicketHistory.TicketId` |
| Tickets | Attachments | 1 to many | `Attachments.TicketId` |
| Attachments | Uploads | many to 1 | `Attachments.UploadId` |
| Projects | Invites | 1 to many | `Invites.ProjectId` |
| Notifications | AspNetUsers | many to 1 | `RecipientId`, `SenderId` |
| Notifications | Projects | many to 0..1 | `Notifications.ProjectId` |
| Notifications | Tickets | many to 0..1 | `Notifications.TicketId` |
