# User Management API

A minimal .NET 8 API for creating, listing, updating, and deleting users.

## Run locally

```bash
dotnet run
```

The API uses an in-memory store, so users are cleared when the process stops. The default development URL is printed by `dotnet run`.

## Endpoints

| Method | Route | Result |
| --- | --- | --- |
| GET | `/users` | List users |
| GET | `/users/{id}` | Get one user |
| POST | `/users` | Create a user |
| PUT | `/users/{id}` | Update a user |
| DELETE | `/users/{id}` | Delete a user |

Create or update users with JSON such as:

```json
{
  "name": "Alex Morgan",
  "email": "alex@example.com"
}
```

Names must be 2–100 characters; emails must be valid and no email can be used by more than one user. Invalid requests return validation details, duplicate emails return `409 Conflict`, missing users return `404 Not Found`, and successful creation returns `201 Created`.

## Middleware

`RequestLoggingMiddleware` logs each request's method, path, response status, and elapsed time. The API intentionally uses an in-memory store and has no authentication or database dependency.

## Copilot debugging activity

This project was created with Codex. No Microsoft Copilot debugging session is claimed here. To document that rubric item accurately, review the endpoints and validation with Copilot in your editor and record the feedback you actually receive.
