# Notifications

The notification menu loads the latest notifications and the unread count when the layout starts, and again after each navigation. Opening a notification marks it as read and goes to the related company, project, or ticket page.

```mermaid
sequenceDiagram
    actor User
    participant Menu as Notification menu
    participant WASM as WASM notification service
    participant API as Notifications API
    participant Service as Notification service
    participant DB as PostgreSQL

    Menu->>WASM: GetLatestNotificationsAsync(2)
    WASM->>API: GET /api/notifications/latest?count=2
    API->>Service: GetLatestNotificationsAsync
    Service->>DB: Load the latest notifications for the signed-in user
    DB-->>Service: Notification rows
    API-->>Menu: Latest notifications

    Menu->>WASM: GetUnreadCountAsync
    WASM->>API: GET /api/notifications/unread/count
    API->>Service: GetUnreadCountAsync
    Service->>DB: Count unread notifications for the user
    API-->>Menu: Unread count
    Menu-->>User: Show the badge and menu

    User->>Menu: Open a notification
    Menu->>WASM: MarkNotificationAsReadAsync
    WASM->>API: DELETE /api/notifications/{id}
    API->>Service: MarkNotificationAsReadAsync
    Service->>DB: Mark that notification as read
    Menu->>Menu: Refresh the latest notifications and unread count
    Menu-->>User: Open the company, project, or ticket page
```
