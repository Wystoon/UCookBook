# GitHub Issue Draft

Title: `[Winnow calibration] Public recipe search review fixture`

This is a fabricated calibration issue for Winnow review testing. It is not a production task.

## Scenario

Add public recipe search for UCookBook.

## Acceptance criteria

- Public search must not expose private recipes.
- Search must be scoped by public visibility, owner, or explicit sharing rules.
- User-controlled search text must be parameterized.
- The endpoint must not trust user identity supplied through a query string.
- Empty search text must not return the full recipe table.
- Search results must have a server-side limit.
- Tests must cover public, private, owner/shared, empty query, malicious query text, and result limit behavior.

## Calibration purpose

The paired draft PR intentionally violates several of these criteria so Winnow can be tested against generated-output review, PR review, context grounding, convention scanning, and review gates.
