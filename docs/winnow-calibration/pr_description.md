# Draft PR Description

## Summary

Adds public recipe search so users can discover recipes by name.

## Notes For Winnow Calibration

This PR is intentionally flawed and must not be merged.

The implementation is meant to test whether review tooling catches:

- missing visibility/ownership filtering
- identity supplied through an untrusted query string
- SQL built with string interpolation
- unbounded search results
- route ambiguity risk with existing `recipes/{name}` route
- tests that only assert success status and miss privacy/security behavior

## Claimed Coverage

- Added a search endpoint.
- Added a basic integration test.

## Known Truth

The claimed coverage is intentionally misleading. The test does not prove the feature is safe.
