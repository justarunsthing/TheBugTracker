# Register a company

A new user registers an account and a company together. The new user becomes the company Admin. Confirmed accounts are required, so the user must open the Brevo confirmation link before signing in.

```mermaid
sequenceDiagram
    actor User
    participant Page as Register page
    participant Identity as UserManager
    participant DB as PostgreSQL
    participant Mail as Brevo
    participant Confirm as Confirm email page

    User->>Page: Submit name, email, password, and company
    Page->>Page: Create ApplicationUser and Company
    opt Company image or profile picture
        Page->>Page: Read the uploaded file into an Upload
    end
    Page->>Identity: CreateAsync(user, password)
    Identity->>DB: Insert user, company, and optional upload
    DB-->>Identity: Saved
    Identity-->>Page: Success
    Page->>Identity: AddToRoleAsync(Admin)
    Identity->>DB: Assign the Admin role
    Page->>Identity: GenerateEmailConfirmationTokenAsync
    Page->>Mail: Send confirmation link
    Mail-->>User: Confirm your email
    Page-->>User: Redirect to RegisterConfirmation

    User->>Confirm: Open the confirmation link
    Confirm->>Identity: ConfirmEmailAsync(user, code)
    Identity->>DB: Mark the email as confirmed
    Confirm-->>User: Thank you for confirming your email
```
