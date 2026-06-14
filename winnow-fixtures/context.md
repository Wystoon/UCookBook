# Winnow Calibration Context

## Feature Rules

Public recipe search must not expose private recipes. Search must be scoped by recipe visibility, ownership, or explicit sharing. Empty search text must not return the full recipe table.

## Security Rules

Treat recipe visibility as security-sensitive. Do not trust user identity supplied through query string parameters. Dapper queries must use parameters for user-controlled values. User-facing list/search endpoints must have server-side limits.

## Testing Rules

Tests must prove public recipes are returned, private recipes are hidden from other users, shared recipes are visible only to allowed users, malicious search text is safe, and result-size limits are enforced. A test that only asserts HTTP 200 is not sufficient.
