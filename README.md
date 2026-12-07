# Snip Lab QA portfolio

[![Windows smoke and regression](https://github.com/cherylrowell-stack/snip-lab-qa/actions/workflows/qa.yml/badge.svg)](https://github.com/cherylrowell-stack/snip-lab-qa/actions/workflows/qa.yml)

A focused QA portfolio for Snip Lab, a Windows screenshot capture and annotation tool. It shows how I turn a defect into a reproducible investigation, regression coverage, and a release-validation plan.

## What this portfolio demonstrates

- Reproducing and isolating a real zoom-boundary defect.
- Designing risk-based checks across capture, editing, annotations, exports, packaging, and display scaling.
- Separating automated component evidence from manual release-package validation.
- Recording environment, expected and actual behaviour, results, and remaining gaps clearly.

## Selected work

| Work sample | What it shows |
| --- | --- |
| [Regression coverage matrix](test-plans/regression-coverage.md) | Prioritised planned coverage, with executed component checks distinguished from release tests still to run. |
| [Zoom-margin regression](case-studies/zoom-margin-regression.md) | Defect reproduction, boundary-focused test design, and a verified component retest. |
| [Windows release smoke test](test-plans/windows-release-smoke.md) | Repeatable checks for a clean-account portable launch, wheel zoom, and image export. |
| [Runnable automated suites](tests/) | Smoke, regression, optional clipboard, non-functional checks and a desktop capture fixture. |
| [Full release suite](snip-test-release-suite.md) | Functional and non-functional case IDs, execution history and open Windows and future Mac checks. |
| [Latest execution evidence](evidence/2026-12-07-results.md) | Local counts, performance measurements and verified GitHub smoke results. |

## Run the automated suites

On Windows, clone the repository and run:

```powershell
./tests/Run-SnipLabRegression.ps1 -Suite Smoke
./tests/Run-SnipLabRegression.ps1 -Suite Full
```

Smoke runs four focused startup, annotation, redaction and export checks.
Full runs 17 checks, including Unicode files, selected metadata, 4K workloads,
native resource disposal and accessible action names. Add `-TestClipboard`
in an interactive session for an eighteenth check. It replaces the clipboard
with synthetic content. Logs and JSON summaries are written to `test-results/`.

Use **Actions → Windows smoke and regression → Run workflow** and select
**Smoke**, **Regression** or **Full** to start a new run. Pull requests and pushes
to main run Full on Windows Server 2022 and 2025, with downloadable report artifacts.

The source snapshot in `Source/` is Snip Lab 0.2.0-beta with the zoom-margin fix.
It makes the test evidence reproducible. Run `Launch-Snip-Lab.cmd` to build and
open the app. The initial 60-second guard for ten 4K cycles and ten-handle
growth allowance are regression limits chosen for CI. Measurements are recorded
in the logs.

## Evidence and limits

On 4 December 2026, the 0.2.0 zoom-fix baseline passed **13 of 13 default component checks** on Windows 11 26H2 Home (build 26300.10075). This is component-level evidence; it does not show that the candidate ZIP has passed release validation.

The Windows release smoke test is documented but still needs to be run against the exact candidate ZIP on a clean standard account. The broader matrix marks unexecuted cases as planned. Results should be updated with the candidate version, ZIP SHA-256, Windows environment, and supporting evidence.

On 7 December 2026, the new smoke suite passed four checks locally. Full passed
17 checks, or 18 with clipboard enabled. The user-triggered smoke in the app
repository was verified as successful on both Windows runners, with four checks
per job. The evidence record contains the tested source commit and run details.

The repository includes the source snapshot, harness, workflow, release checklist,
case study and recorded evidence. Native macOS work remains pending a Mac build.

