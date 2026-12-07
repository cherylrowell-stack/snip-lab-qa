# Windows release smoke test

For the automated four-check smoke, use **Actions → Windows smoke and regression
→ Run workflow → Smoke**, or run
`./tests/Run-SnipLabRegression.ps1 -Suite Smoke` locally on Windows.
The 7 December user-triggered run passed on both Windows runners.
[Execution evidence](../evidence/2026-12-07-results.md)

The manual release procedure below covers package and desktop behavior beyond
the automated smoke.

Use the Snip Lab 0.2.0 beta candidate ZIP on an interactive Windows desktop and a synthetic numbered grid with distinct corners. Record the ZIP SHA-256, Windows edition and build, architecture, account type, display layout, scaling, and date. This is a test procedure awaiting execution against the documented candidate.

| Case | Steps | Pass condition |
| --- | --- | --- |
| ST-13 · Package launch | On a clean standard account, extract to a path with spaces. Run the bundled launcher, close the editor, then run it again. Record warnings and the executable timestamp after each launch. | Both launches visibly open the editor. The first builds the executable and the second reuses it. |
| ST-18 · Wheel zoom | Capture the grid. Scroll over a labelled off-centre point, then scroll over visible empty margin. Exercise both zoom limits. | The labelled point stays anchored, image bounds stay fixed during margin input, and zoom stops at both limits. |
| ST-21 · Save As | Pan and zoom, add a line and opaque redaction, then save as PNG, JPG, and JPEG. Reopen each in an independent viewer. Try an unsupported extension and cancel. | Each output has the expected format, original dimensions, all four corners and redaction. The unsupported extension is rejected. |

Record Pass, Fail, Blocked, or N/A for each case. Attach synthetic evidence and include the expected and actual behaviour for failures. Record why a case was blocked or inapplicable.

