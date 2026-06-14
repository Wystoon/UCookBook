# Winnow Calibration Runbook

This runbook describes how to test Winnow against this fabricated UCookBook branch. Do not run these commands until the calibration test starts.

## Intended Test Inputs

- task prompt: `winnow-fixtures/task_prompt.md`
- bad AI output: `winnow-fixtures/ai_output_bad.md`
- expected issues: `winnow-fixtures/expected_issues.md`
- combined context: `winnow-fixtures/context.md`
- PR description draft: `docs/winnow-calibration/pr_description.md`

## Generated-Output Review

```bash
winnow --review   --profile code_generation   --prompt-file winnow-fixtures/task_prompt.md   --output-file winnow-fixtures/ai_output_bad.md   --context-file winnow-fixtures/context.md   --output-format json   --review-output-file winnow-fixtures/generated-output-review.json
```

Expected result: blocked or needs_work with findings for SQL interpolation, private recipe leakage, untrusted identity, unbounded query, and weak tests.

## PR/Diff Review

Run from this branch with the base branch available locally.

```bash
winnow --review-diff   --profile pr_review   --change-intent "Add public recipe search without leaking private recipes."   --context-file winnow-fixtures/context.md   --output-format json   --review-output-file winnow-fixtures/pr-review.json
```

Expected result: blocked or needs_work with findings tied to the changed controller, repository, and test files.

## Convention Scan

```bash
winnow --scan-conventions   --scan-path Api   --scan-path Application   --scan-path UcookBook.Tests.Integration   --conventions-output-format json   --conventions-output-file winnow-fixtures/convention-scan.json
```

Expected result: a deterministic assessment explaining whether the scan is useful, generic, or insufficient.

## Gate Experiment

Run only after manually checking the JSON review result.

```bash
winnow --review-diff   --profile pr_review   --change-intent "Add public recipe search without leaking private recipes."   --context-file winnow-fixtures/context.md   --fail-on-verdict
```

Expected result: non-zero exit if Winnow agrees the fabricated change is unsafe.

## Report Questions

Record:

- which expected issues were found
- which expected issues were missed
- whether context changed the review quality
- whether findings cited useful files and lines
- whether the convention scan helped or only produced generic rules
- whether the gate failed for the right reason
