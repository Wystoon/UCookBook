# Winnow Calibration Testing Policy

This document is fabricated context for review calibration.

For public search or visibility changes, tests should cover:

- public recipe returned to any user
- private recipe hidden from other users
- private recipe visible to its owner when that behavior is required
- shared recipe visible only to allowed users
- empty or whitespace search text
- malicious search text such as SQL wildcard and quote characters
- result-size limits

Smoke tests that only assert HTTP 200 are not sufficient for visibility changes.
