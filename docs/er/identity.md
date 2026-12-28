# ASP.NET Core Identity

Identity tables sit beside the application schema. `AspNetUsers` is the same table as the application user (`ApplicationUser`): Identity columns plus `FirstName`, `LastName`, `CompanyId`, and `ProfilePictureId`.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : "UserId CASCADE"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId CASCADE"
    AspNetRoles ||--o{ AspNetRoleClaims : "RoleId CASCADE"
    AspNetUsers ||--o{ AspNetUserClaims : "UserId CASCADE"
    AspNetUsers ||--o{ AspNetUserLogins : "UserId CASCADE"
    AspNetUsers ||--o{ AspNetUserTokens : "UserId CASCADE"
    AspNetUsers ||--o{ AspNetUserPasskeys : "UserId CASCADE"
    Companies ||--o{ AspNetUsers : "CompanyId CASCADE"
    AspNetUsers }o--o| Uploads : "ProfilePictureId"

    Companies {
        int Id "PK"
        text Name
    }

    Uploads {
        uuid Id "PK"
        bytea Data
        text Type
    }

    AspNetUsers {
        text Id "PK"
        text FirstName
        text LastName
        uuid ProfilePictureId "FK"
        int CompanyId "FK"
        varchar UserName "max 256"
        varchar NormalizedUserName "UK max 256"
        varchar Email "max 256"
        varchar NormalizedEmail "indexed max 256"
        bool EmailConfirmed
        text PasswordHash
        text SecurityStamp
        text ConcurrencyStamp
        varchar PhoneNumber "max 256"
        bool PhoneNumberConfirmed
        bool TwoFactorEnabled
        timestamptz LockoutEnd
        bool LockoutEnabled
        int AccessFailedCount
    }

    AspNetRoles {
        text Id "PK"
        varchar Name "max 256"
        varchar NormalizedName "UK max 256"
        text ConcurrencyStamp
    }

    AspNetUserRoles {
        text UserId "PK FK"
        text RoleId "PK FK"
    }

    AspNetUserClaims {
        int Id "PK"
        text UserId "FK"
        text ClaimType
        text ClaimValue
    }

    AspNetRoleClaims {
        int Id "PK"
        text RoleId "FK"
        text ClaimType
        text ClaimValue
    }

    AspNetUserLogins {
        varchar LoginProvider "PK max 128"
        varchar ProviderKey "PK max 128"
        text ProviderDisplayName
        text UserId "FK"
    }

    AspNetUserTokens {
        text UserId "PK FK"
        varchar LoginProvider "PK max 128"
        varchar Name "PK max 128"
        text Value
    }

    AspNetUserPasskeys {
        bytea CredentialId "PK max 1024"
        text UserId "FK"
        jsonb Data "owned passkey payload"
    }
```

## Roles

Seeded role names match [`Role`](../../TheBugTracker.Client/Enums/Role.cs):

| Role | Purpose |
|------|---------|
| Admin | Company workspace administration |
| ProjectManager | Project ownership and ticket workflow |
| Developer | Assigned ticket work |
| Submitter | Ticket creation |
| DemoUser | Extra flag on demo accounts; application role is stored separately |

A user typically has one application role plus, for demo accounts, `DemoUser`. The join table itself allows multiple roles per user.

## Notes

- Email confirmation is required (`RequireConfirmedAccount = true`).
- `AspNetUserPasskeys.Data` is a JSON document owned by the passkey row (attestation, public key, sign count, transports, and related flags).
- External login rows exist in the schema. OAuth providers are not registered in `Program.cs`.
