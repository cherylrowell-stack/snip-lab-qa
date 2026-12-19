# Lightning: Snip Lab QA coverage review and run catalogue
Review date: 19 December 2026. Source inspection, not a new test execution.

## Current baseline
The native WinForms harness in tests/Run-SnipLabRegression.ps1 exposes Smoke (4 checks), Regression (13 default checks), Full (17 default checks), and optional clipboard (+1); the source harness uses legacy .NET Framework compiler. The suites cover geometry, annotations, redaction, undo/reset, locked-file recovery, repeated export, empty gestures, zoom/pan/Fit, PNG/JPEG, malformed Slack credentials, Unicode output, 4K performance, native handles and accessible control names. The QA repo also has FallbackCaptureCheck.cs (not run by the ordinary runner). Windows Server 2022/2025 CI compiles and runs Full on PRs, but does not establish interactive client/ZIP/display compatibility. Existing ST-01–21 and NF-01–09 plans document partial/blocked manual and compatibility scenarios. The source repository also contains the runner and C# tests; validate the actual source revision, not only the QA snapshot.

## Additional runs
| ID | Priority | Run and oracle |
|---|---|---|
| QS-01 | P0 | PR component smoke and Full using existing runner against the candidate source; compare source hashes and record counts. |
| QS-02 | P0 | Package-level release smoke on clean non-admin Windows client: actually launch extracted ZIP twice and verify visible editor/process and compile reuse. Record hash and build. Existing ST-13 remains open until fully verified. |
| QS-03 | P0 | Mixed-DPI multi-monitor matrix (secondary left/right/above, across boundaries, four drag directions; 100/125/150/200% where supported). Capture numbered grid; compare exact dimensions, corners and selected coordinates. Extend ST-14. |
| QS-04 | P0 | Real Save As UI: PNG/JPG/JPEG, wrong extension, cancel/overwrite/locked destination, recover; verify file signature, decode, dimensions and opaque redaction using independent viewer. |
| QS-05 | P0 | Redaction state machine: overlapping redactions, zoom/pan then copy/save, undo and new capture. Pixel comparison checks that redaction is flattened in all retained outputs; synthetic secret only. Clipboard requires approved isolated desktop. |
| QS-06 | P1 | Timed capture boundary and race (if available in candidate): cancel near expiry, restart, rapid shortcut, close editor; exactly one appropriate capture and no stale state. |
| QS-07 | P1 | Accessibility and keyboard-only UI: focus traversal, annotation/save/actions, high contrast and scaling, screen reader; component label check remains insufficient. |
| QS-08 | P1 | Native UI automation pilot (e.g. FlaUI/UI Automation) against supported interactive Windows: toolbar/dialog/focus, overlay if exposed; use manual grid evidence for inaccessible overlay. No framework installation without review. |
| QS-09 | P1 | Recovery across sleep/wake, lock/unlock, display disconnect and resolution change while editing; preserve image, capture again and export. |
| QS-10 | P1 | Soak and resource test on representative hardware: 100 capture/edit/export/dispose cycles, monitor GDI/USER/memory and latency; compare against established baseline rather than treating initial limits as universal. |
| QS-11 | P2 | Property-based seeded drag/annotation coordinates, zero-sized and edge/out-of-bounds selections, repeated transforms. Compare normalized expected rectangles and raster pixels; store failing seed. |
| QS-12 | P1 | Privacy and integration: offline local editing should not unexpectedly transmit image, decline Slack dialog; stub failure responses and confirm recovery. Live posting separately authorised on test channel. |
| QS-13 | P2 | Time-boxed exploratory Windows bug bash: rapid shortcuts, switching tools, resizing, interrupted export, focus loss; record reproducible steps and screenshots. |

## Execution and gates
Use Smoke for fast PR feedback, Full for component regression, and the existing release smoke/compatibility matrices on interactive Windows before release. Repeat focused harness checks on the same build; no declaration of zero flakiness. Require applicable P0 coverage and explicit acceptance of residual failures/blocked cases. Do not automate production Slack calls or capture private desktop content. Keep synthetic evidence, source hashes, ZIP fingerprint, environment, counts and actual logs. Jira creation/update needs explicit approval.

Use planner/generator/reviewer roles as a workflow within Codex; do not use browser Playwright to claim native Windows GUI coverage. Implement QS-11 at component level and QS-06 if the candidate contains timed capture; prioritise QS-02–05 on actual release builds. See existing test-plans/ and snip-test-release-suite.md for established cases; avoid duplicating identifiers.
