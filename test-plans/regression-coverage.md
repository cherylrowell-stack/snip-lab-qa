# Snip Lab regression coverage

This matrix turns the current focused checks into a risk-based regression plan for the Windows screenshot and annotation tool. It separates component evidence from checks that still need to run against a release ZIP.

## Current evidence

On 7 December 2026, the expanded suite passed four smoke checks and 17 Full
checks locally, or 18 with clipboard enabled. GitHub Full and user-triggered
Smoke jobs passed on Windows Server 2022 and 2025. The runnable harness is
in `tests/`, with the source snapshot in `Source/`.
[Latest evidence](../evidence/2026-12-07-results.md)

The 0.2.0 zoom-fix baseline passed 13 of 13 default component checks on 4 December 2026 on Windows 11 26H2 Home, build 26300.10075. This includes the zoom component checks. It does not establish that the release ZIP, clean-account launch, timer flow, or all export formats have passed. The existing [Windows release smoke test](windows-release-smoke.md) is awaiting execution against the candidate package.

## Regression matrix

| ID | Risk area | Scenario and expected result | Priority | Method | Status |
| --- | --- | --- | --- | --- | --- |
| CAP-01 | Capture | Trigger a region capture with the keyboard shortcut; the selection flow opens and the chosen image appears in the editor without retaining an earlier capture. | P0 | Manual release check | Planned |
| CAP-02 | Timed capture | Set a countdown and start capture; the countdown completes once, the intended screen region is captured, and cancel or restart does not create a duplicate capture. | P1 | Manual release check | Planned; verify on a candidate that includes the timer |
| ZOOM-01 | Zoom | Scroll over an off-centre point on the image; that point stays anchored. Reversing the wheel reverses zoom, and minimum and maximum limits hold. | P0 | Component harness | Passed in the 13-check baseline |
| ZOOM-02 | Zoom boundary | Scroll over visible empty canvas margin; the image bounds do not change. | P0 | Component harness | Passed in the 13-check baseline |
| PAN-01 | Pan | At a zoomed view, drag the image; it follows the pointer and remains usable for selecting, annotating, and saving. | P1 | Manual release check | Planned |
| ANN-01 | Annotation | Draw a line across a known point; it is visible on the canvas and remains in the saved image. | P1 | Manual release check | Planned |
| ANN-02 | Redaction | Cover a known detail with an opaque redaction and export; the detail is not visible in the saved output when opened independently. | P0 | Manual release check | Planned |
| EXP-01 | Export formats | Save the same annotated capture as PNG, JPG, and JPEG; each file opens independently, has the requested format, preserves the original pixel dimensions and includes the expected content. | P0 | Manual release check | Planned; included in ST-21 |
| EXP-02 | Export errors | Try an unsupported extension and cancel a Save As operation; no misleading or partial output is left behind, and the editor remains usable. | P1 | Manual release check | Planned; included in ST-21 |
| PKG-01 | Portable launch | On a clean standard Windows account, extract the candidate to a path containing spaces and launch it twice; both launches work and the second reuses the generated executable. | P0 | Manual release check | Planned; included in ST-13 |
| COMP-01 | Display scaling | Repeat capture, zoom, pan, and selection checks at 100%, 125%, and 150% display scaling; pointer locations continue to match the visible image. | P1 | Manual compatibility check | Planned |
| STAB-01 | Repeat use | Repeat capture, annotate, and export cycles; no stale image, lost annotation, duplicate output, or unresponsive editor appears. | P2 | Manual release check | Planned |

## Recording a run

For each release run, record the candidate version and ZIP SHA-256, Windows edition/build/architecture, account type, display resolution and scaling, date, result (Pass, Fail, Blocked, or N/A), and evidence. For failures, capture expected versus actual behaviour and steps to reproduce. Keep component-harness results separate from package-level results.

## Related work

- [Full functional and non-functional release suite](../snip-test-release-suite.md)
- [Automated workflow](../.github/workflows/qa.yml)

- [Zoom-margin regression case study](../case-studies/zoom-margin-regression.md)
- [Windows release smoke test](windows-release-smoke.md)

