# Snip Lab QA portfolio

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

## Evidence and limits

On 4 December 2026, the 0.2.0 zoom-fix baseline passed **13 of 13 default component checks** on Windows 11 26H2 Home (build 26300.10075). This is component-level evidence; it does not show that the candidate ZIP has passed release validation.

The Windows release smoke test is documented but still needs to be run against the exact candidate ZIP on a clean standard account. The broader matrix marks unexecuted cases as planned. Results should be updated with the candidate version, ZIP SHA-256, Windows environment, and supporting evidence.

This repository contains QA plans and case studies. It does not currently include the Snip Lab application source or the component-test harness, so the recorded harness results cannot yet be reproduced by cloning this repository.
