# Invite and join

Only an Admin can invite someone. The invite page creates the invite, then sends it. The invitee registers from the emailed link, joins the company as a Submitter, and is added to the invited project. Confirmed accounts are required, so the new user still has to confirm the email before signing in.

```mermaid
sequenceDiagram
    actor Admin
    actor Invitee
    participant Page as Invite page
    participant WASM as WASM invite service
    participant API as Invites API
    participant Repo as Invite repository
    participant DB as PostgreSQL
    participant Mail as Brevo
    participant Register as Invite register page
    participant Identity as UserManager
    participant Projects as Project repository

    Admin->>Page: Submit invitee, email, and project
    Page->>WASM: CreateInviteAsync
    WASM->>API: POST /api/invites
    API->>Repo: CreateInviteAsync
    Repo->>DB: Reject an email that is already registered
    Repo->>DB: Insert a valid invite with a new company token
    DB-->>Repo: Invite saved
    API-->>Page: Created invite

    Page->>WASM: SendInviteAsync
    WASM->>API: POST /api/invites/{id}/send
    API->>Repo: SendInviteAsync
    Repo->>DB: Load the valid invite, company, invitor, and project
    Repo->>Mail: Send the registration link
    Mail-->>Invitee: Invite email
    API-->>Page: 204 No Content
    Page-->>Admin: Return to the company page

    Invitee->>Register: Open /Account/Register/Invite
    Register->>Repo: GetValidInviteAsync
    Repo->>DB: Unprotect the token and load the invite
    alt Invite is missing or expired
        Register-->>Invitee: Show the invite error
    else Invite is valid
        Invitee->>Register: Submit name, email, and password
        Register->>Identity: CreateAsync
        Identity->>DB: Insert the user on the invite company
        Register->>Identity: AddToRoleAsync(Submitter)
        Register->>Mail: Send confirmation link
        Mail-->>Invitee: Confirm your email
        Register->>Projects: AddProjectMemberAsync
        Projects->>DB: Add the user to the project and notify the new member
        Register->>Repo: AcceptInviteAsync
        Repo->>DB: Mark the invite used and notify company admins
        Register-->>Invitee: Redirect to RegisterConfirmation
    end
```
