# Reset a password

The forgot-password page does not reveal whether an email is registered or confirmed. A matching confirmed account receives a Brevo reset link. The reset page then replaces the password with Identity.

```mermaid
sequenceDiagram
    actor User
    participant Forgot as Forgot password page
    participant Identity as UserManager
    participant DB as PostgreSQL
    participant Mail as Brevo
    participant Reset as Reset password page

    User->>Forgot: Submit an email address
    Forgot->>Identity: FindByEmailAsync
    Identity->>DB: Look up the user
    alt User is missing or the email is not confirmed
        Forgot-->>User: Redirect to ForgotPasswordConfirmation
    else User exists and the email is confirmed
        Forgot->>Identity: GeneratePasswordResetTokenAsync
        Forgot->>Mail: Send the reset link
        Mail-->>User: Reset your password
        Forgot-->>User: Redirect to ForgotPasswordConfirmation
    end

    User->>Reset: Open the reset link and submit a new password
    Reset->>Identity: FindByEmailAsync
    alt User is missing
        Reset-->>User: Redirect to ResetPasswordConfirmation
    else User exists
        Reset->>Identity: ResetPasswordAsync(user, code, password)
        Identity->>DB: Store the new password hash
        alt Reset succeeded
            Reset-->>User: Redirect to ResetPasswordConfirmation
        else Token or password is invalid
            Reset-->>User: Show the Identity errors
        end
    end
```
