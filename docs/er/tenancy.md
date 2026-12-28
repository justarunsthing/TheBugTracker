# Tenancy, users, and uploads

Each company is an isolated tenant. Users, projects, and invites hang off `Companies`. File bytes live in `Uploads`.

```mermaid
erDiagram
    Companies ||--o{ AspNetUsers : "CompanyId CASCADE"
    Companies ||--o{ Projects : "CompanyId CASCADE"
    Companies ||--o{ Invites : "CompanyId CASCADE"
    Companies }o--o| Uploads : "ImageId"
    AspNetUsers }o--o| Uploads : "ProfilePictureId"
    AspNetUsers }o--o{ Projects : "membership"
    AspNetUsers ||--o{ ApplicationUserProject : "MembersId CASCADE"
    Projects ||--o{ ApplicationUserProject : "ProjectsId CASCADE"

    Companies {
        int Id "PK"
        text Name "required"
        text Description "nullable"
        uuid ImageId "FK nullable"
    }

    AspNetUsers {
        text Id "PK"
        text FirstName "required"
        text LastName "required"
        uuid ProfilePictureId "FK nullable"
        int CompanyId "FK required"
        varchar UserName "max 256"
        varchar NormalizedUserName "UK max 256"
        varchar Email "max 256"
        varchar NormalizedEmail "UK indexed max 256"
        bool EmailConfirmed
        text PasswordHash
        text SecurityStamp
        text ConcurrencyStamp
        varchar PhoneNumber "max 256"
        bool PhoneNumberConfirmed
        bool TwoFactorEnabled
        timestamptz LockoutEnd "nullable"
        bool LockoutEnabled
        int AccessFailedCount
    }

    Uploads {
        uuid Id "PK"
        bytea Data "required"
        text Type "MIME type required"
    }

    Projects {
        int Id "PK"
        text Name
        int CompanyId "FK"
    }

    ApplicationUserProject {
        text MembersId "PK FK"
        int ProjectsId "PK FK"
    }

    Invites {
        int Id "PK"
        int CompanyId "FK"
    }
```

## Notes

- Deleting a company cascades to its users, projects, and invites.
- `Companies.ImageId` and `AspNetUsers.ProfilePictureId` are optional and do not cascade on delete in the migration.
- `ApplicationUserProject` is a composite primary key. A user can belong to many projects; a project can have many members.
- Project manager assignment is not a column on `Projects`. The application treats a project member with the `ProjectManager` role as the manager.
- Default avatars and company images that are not uploaded are generated from DiceBear URLs in application code; those URLs are not stored as rows.
