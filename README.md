# Snip Lab QA

A QA portfolio for Snip Lab, a Windows desktop application for region capture, annotation, and image export. The portfolio follows defects from reproduction through regression coverage and records what still needs Windows release validation.

| Work sample | What it shows |
| --- | --- |
| [Zoom-margin regression](case-studies/zoom-margin-regression.md) | A defect reproduction, boundary test design, and a verified retest. |
| [Windows release smoke test](test-plans/windows-release-smoke.md) | Repeatable checks for the portable launcher, pointer behaviour, and original-resolution image output. |

On 4 December 2026, the 0.2.0 zoom-fix baseline passed **13 of 13 default component checks** on Windows 11 26H2 Home (26300.10075). The next evidence to collect is a clean-account smoke test using the exact candidate ZIP.
