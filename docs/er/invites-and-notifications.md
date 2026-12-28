# Invites and notifications

Invites bring a person into a company and a project. Notifications record activity for a recipient and may point at a project or ticket.

```mermaid
erDiagram
    Companies ||--o{ Invites : "CompanyId CASCADE"
    Projects ||--o{ Invites : "ProjectId CASCADE"
    AspNetUsers |o--o{ Invites : "InvitorId"
    AspNetUsers |o--o{ Invites : "InviteeId"

    AspNetUsers ||--o{ Notifications : "RecipientId CASCADE"
    AspNetUsers ||--o{ Notifications : "SenderId CASCADE"
    Projects |o--o{ Notifications : "ProjectId"
    Tickets |o--o{ Notifications : "TicketId"

    Companies {
        int Id "PK"
        text Name
    }

    Projects {
        int Id "PK"
        text Name
        int CompanyId "FK"
    }

    Tickets {
        int Id "PK"
        text Title
        int ProjectId "FK"
    }

    AspNetUsers {
        text Id "PK"
        text Email
        int CompanyId "FK"
    }

    Invites {
        int Id "PK"
        timestamptz InviteDate
        timestamptz JoinDate "nullable until accepted"
        uuid CompanyToken
        text InviteeEmail "required"
        text InviteeFirstName "required"
        text InviteeLastName "required"
        text Message "nullable"
        bool IsValid
        int CompanyId "FK"
        int ProjectId "FK"
        text InvitorId "FK nullable"
        text InviteeId "FK nullable until registered"
    }

    Notifications {
        int Id "PK"
        text Title "required"
        text Message "required"
        timestamptz Created
        int Type "0 Company 1 Project 2 Ticket"
        bool HasBeenViewed
        int TicketId "FK nullable"
        int ProjectId "FK nullable"
        text RecipientId "FK required"
        text SenderId "FK required"
    }
```

## Notes

- An invite always belongs to both a company and a project. `InviteeId` stays null until the invitee registers.
- `InvitorId` and `InviteeId` do not cascade on user delete in the migration.
- A notification always has a sender and a recipient. `ProjectId` and `TicketId` are optional so company-level events can omit them.
- Marking a notification read sets `HasBeenViewed`; the API deletes or updates those rows rather than using a separate read-receipt table.
