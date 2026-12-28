# Entity-relationship diagrams

These diagrams describe the PostgreSQL schema created by EF Core migration [`001_initial`](../../TheBugTracker/Data/Migrations/20260321095145_001_initial.cs). Table and column names match the database, not the C# class names.

GitHub, GitLab, and many Markdown viewers render the Mermaid `erDiagram` blocks. If a viewer does not, open the `.md` file in an editor with Mermaid support.

## Diagrams

| File | Scope |
|------|--------|
| [overview.md](overview.md) | All application tables and how they connect |
| [tenancy.md](tenancy.md) | Companies, users, uploads, and project membership |
| [projects-and-tickets.md](projects-and-tickets.md) | Projects, tickets, comments, history, and attachments |
| [invites-and-notifications.md](invites-and-notifications.md) | Invites and in-app notifications |
| [identity.md](identity.md) | ASP.NET Core Identity tables |
| [schema.dbml](schema.dbml) | Full schema in DBML (import into [dbdiagram.io](https://dbdiagram.io)) |

## Notation

- Attribute comments mark keys: `PK` primary key, `FK` foreign key, `UK` unique key. Keys are written inside quotes because GitHub's Mermaid build rejects bare `PK` / `FK` tokens.
- `||` exactly one, `o|` zero or one, `o{` zero or more, `|{` one or more
- Cascade delete is noted on relationship lines where the migration sets `ON DELETE CASCADE`

## Schema notes

- Multi-tenancy is `AspNetUsers.CompanyId`. Every user belongs to exactly one company.
- Project membership is the join table `ApplicationUserProject` (`MembersId`, `ProjectsId`). There is no `ProjectManagerId` column; the project manager is a member whose Identity role is `ProjectManager`.
- Enums are stored as integers:
  - `Projects.Priority` / `Tickets.Priority`: `0` Low, `1` Medium, `2` High, `3` Urgent
  - `Tickets.Type`: `0` NewDevelopment, `1` WorkTask, `2` Bug, `3` ChangeRequest, `4` Enhancement, `5` GeneralTask
  - `Tickets.Status`: `0` New, `1` InDevelopment, `2` Testing, `3` Resolved
  - `Notifications.Type`: `0` Company, `1` Project, `2` Ticket
- `Uploads` stores file bytes in the database (`bytea`). Company logos, profile pictures, and ticket attachments all point at this table.
- Optional foreign keys (`ImageId`, `ProfilePictureId`, `DeveloperUserId`, invite user ids, notification `ProjectId` / `TicketId`) use the database default delete behavior (no cascade in the migration).
