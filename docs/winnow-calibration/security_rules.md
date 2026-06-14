# Winnow Calibration Security Rules

This document is fabricated context for review calibration.

- Treat recipe visibility as security-sensitive.
- Never trust user identity supplied through query string parameters.
- Repository methods that read user-visible data must enforce public, owner, or sharing constraints.
- Dapper queries must use parameters for user-controlled values.
- Reviewers should flag unbounded queries on user-facing list/search endpoints.
- Tests must include negative cases proving private records are not returned.
