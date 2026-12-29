# Create a project

An Admin or Project Manager can create a project. If the creator is a Project Manager, they are added as a project member. Company admins and project members, other than the creator, receive a notification.

```mermaid
sequenceDiagram
    actor User
    participant Page as Create project page
    participant WASM as WASM project service
    participant API as Projects API
    participant Repo as Project repository
    participant DB as PostgreSQL

    User->>Page: Submit project details
    Page->>WASM: CreateProjectAsync
    WASM->>API: POST /api/projects
    API->>API: Require Admin or Project Manager
    API->>Repo: CreateProjectAsync
    Repo->>Repo: Set CompanyId from the signed-in user
    opt Creator is a Project Manager
        Repo->>DB: Add the creator as a project member
    end
    Repo->>DB: Insert the project
    Repo->>DB: Notify company admins and project members except the creator
    DB-->>Repo: Saved
    API-->>WASM: 201 Created with the project
    WASM-->>Page: ProjectDTO
    Page-->>User: Open the new project
```
