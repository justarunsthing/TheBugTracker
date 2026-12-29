# Login

Password login uses ASP.NET Core Identity. Demo login signs in a seeded account for the chosen role. After a successful sign-in, the page redirects to the return URL. An empty return URL lands on the home page, which sends a signed-in user to the dashboard.

```mermaid
sequenceDiagram
    actor User
    participant Page as Login page
    participant Identity as SignInManager
    participant DB as PostgreSQL
    participant Home as Home page

    alt Password login
        User->>Page: Submit email and password
        Page->>Identity: PasswordSignInAsync
        Identity->>DB: Find the user and check the password
        DB-->>Identity: User and password result
        alt Sign-in succeeded
            Identity-->>Page: Succeeded, auth cookie issued
            Page-->>User: Redirect to the return URL
        else Two-factor required
            Page-->>User: Redirect to LoginWith2fa
        else Invalid credentials
            Page-->>User: Show invalid login attempt
        end
    else Demo login
        User->>Page: Choose Admin, Project Manager, Developer, or Submitter
        Page->>Identity: FindByEmailAsync for the seeded demo account
        Identity->>DB: Load the demo user
        Page->>Identity: SignInAsync
        Identity-->>Page: Auth cookie issued
        Page-->>User: Redirect to the return URL
    end

    opt Return URL is empty
        User->>Home: Open /
        Home-->>User: Redirect to /dashboard
    end
```
