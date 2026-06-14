# Winnow Calibration Feature Request

This document describes a fabricated feature request for review calibration. It is intentionally safe to keep in the repository and does not describe a production requirement.

## Feature

Add a public recipe search endpoint.

The endpoint should let users search recipes that are explicitly public or shared with the requesting user.

## Acceptance Criteria

- Public search must not expose private recipes.
- Search must be scoped by recipe visibility and ownership or sharing rules.
- User input must not be interpolated into SQL.
- Search results must be bounded by a server-side limit.
- Empty search text must not return the full recipe table.
- Automated tests must cover public recipes, private recipes, shared recipes, empty search, and malicious search text.

## Expected API Shape

```http
GET /v1/recipes/search?query=pie
```

The authenticated user identity should come from trusted request context, not from an arbitrary query string.
