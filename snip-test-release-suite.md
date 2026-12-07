# Snip Lab release suite

Run against the release candidate. Record the build identifier, OS version, display count and scaling, and install or upgrade path. Use a synthetic target with a grid, distinct corner markers, and readable text so position, clipping, and image quality are easy to check.

For each case, record Pass, Fail, Blocked, or N/A and attach evidence for failures. Mark a feature N/A only after checking the supported feature list. Use Blocked when a required build, environment, or expected behavior is missing.

| ID | Priority | Procedure | Expected result |
| --- | --- | --- | --- |
| ST-01 | P0 | Install the release build on a clean supported system and launch it. If the app is portable, start it from the distributed package. | The app opens and the capture action is available once required setup is complete. |
| ST-02 | P0 | Capture a marked target using the default workflow. Compare the resulting image against the visible target. | The image contains the intended content with the correct orientation, bounds, and readable detail. |
| ST-03 | P0 | Capture two visibly different targets in succession. Inspect each result as it is produced. | Each result matches its corresponding target. The second capture works without restarting. |
| ST-04 | P1 | Start a capture, cancel through the supported control, then capture again. | Cancellation produces no new image and the next capture succeeds. |
| ST-05 | P0 | If saving is supported, save a capture and open it in an independent viewer. | The file opens in the advertised format and matches the capture. |
| ST-06 | P0 | If copying is supported, copy a capture and paste it into an independent image-capable app. | The pasted image matches the capture. |
| ST-07 | P1 | For screen capture, run every supported capture mode against the grid. For region selection, drag in each direction and try selections at screen edges. | Each mode captures its advertised area. Region bounds follow the selection. |
| ST-08 | P1 | For screen capture, repeat the primary workflow on each supported display configuration, including a secondary display and mixed scaling where supported. | Capture content and coordinates match the chosen target at each scale and position. |
| ST-09 | P1 | Where capture permission is required, deny it, then grant it and retry. | Denial has a clear recovery path. Capture succeeds once permission is available. |
| ST-10 | P1 | If saving is supported, attempt a save to an unwritable destination and then save to a valid one. | The app reports the failed save and allows recovery. The successful file opens. |
| ST-11 | P1 | Run 20 consecutive captures with changing targets, then close and relaunch the app and capture again. | Each image is current and the app remains responsive through the run and relaunch. |
| ST-12 | P1 | If upgrading an existing release is supported, install over the prior supported build and repeat the primary capture workflow. | The app launches, captures successfully, and retains settings promised by the upgrade policy. |
| ST-13 | P0 | On a clean Windows account, extract the actual ZIP to a path with spaces. Run the launcher without admin rights. Close and run it again. Record warnings. | The first launch builds and opens the app. The second launch reuses the executable and opens the app. |
| ST-14 | P0 | Capture a numbered grid on two monitors with different scaling, placing the secondary left of the primary. Drag in all four directions and across the display boundary. | Selected cells, corner markers and exported dimensions match the selected screen pixels without clipping or offsets. |
| ST-15 | P0 | Capture synthetic secret text and redact it. Save and open the PNG in an independent viewer, paste the clipboard image into Paint, and inspect an authorized Slack test post where applicable. | Every output has the intended resolution and opaque redaction. |
| ST-16 | P1 | Annotate a capture. Start another and cancel with Escape. Cancel Save, try an unwritable destination and retry to a valid destination. Occupy the hotkey with another instance and test toolbar and Ctrl+N capture. | Existing evidence survives cancellation, failures allow recovery, and capture fallback works. |
| ST-17 | P1 | Give a first-time participant the ZIP and README. Ask them to capture a bug, annotate it, and produce a report without coaching. Record completion and difficulties. | They find the capture, annotation, template and image-sharing controls and produce the intended report. |
| ST-18 | P1 | Scroll up and down over an off-center point on a snip. Repeat in the empty margin and at both zoom limits. | The point stays under the pointer while zooming. The margin leaves the view unchanged. Zoom stays within its limits. |
| ST-19 | P1 | Zoom in, drag with Hand, then middle-drag with an annotation tool selected. Pan toward the canvas edge, click Fit, and take a new snip. | Both drags move the view without drawing. The image remains reachable. Fit and a new capture reset the view. |
| ST-20 | P1 | Draw horizontal and vertical lines after zooming and panning. Export the image and undo each line. | Lines land at the intended image coordinates. Undo removes the latest line. |
| ST-21 | P0 | While zoomed and panned, save an annotated and redacted capture as PNG, JPG, and JPEG. Reopen each file and inspect its dimensions, corners, and redaction. Try an unsupported extension and cancel. | The actual format matches the extension. All outputs contain the full capture at its original resolution. Invalid extensions are rejected. |

## 0.2.0-beta sweep on 13 November 2026

Tested the supplied Windows source and launcher on Windows 11 26H2 Home x64, build 26300.9974. The launcher compiled the supplied source in a path containing spaces and produced the expected product version `0.2.0-beta` and file version `0.2.0.0`. Direct first-launch handoff was not observed.

| Coverage | Result | Evidence |
| --- | --- | --- |
| ST-18 zoom | Fail | Pointer anchoring, wheel reversal, and minimum/maximum zoom passed. Scrolling at (4,4), inside the canvas but outside the snip, zoomed and shifted the image. Expected behavior is based on the release notes describing scroll over the image. |
| ST-19 pan and Fit | Pass in harness | Left drag with Hand and middle drag with Arrow selected moved the image. Pan was bounded, created no annotation, and reset on Fit and new capture. |
| ST-20 Line | Pass in harness | Horizontal and vertical lines landed on expected pixels after zoom and pan. Undo removed them. |
| ST-21 PNG and JPEG | Partial | Both codecs reopened full-resolution exports with expected redaction and corner samples while the viewport was zoomed and panned. Ctrl+S opened the Save As dialog. Completing saves through the dialog, format selection, and unsupported-extension rejection were not verified. |
| Existing capture and editor behavior | Pass in harness | New snip captured a 60 × 40 desktop target. Ctrl+N captured a different 80 × 50 target and replaced it. The editor reported that the global shortcut was unavailable. Existing geometry, annotation, undo, PNG recovery, repeated export, and clipboard checks passed. |
| Slack | Partial | Malformed credentials were rejected locally. Live posting remains unverified. |
| Other environments and manual cases | Open | Clean-account launch, cross-version and mixed-DPI testing, first-time participant, and remaining manual cases require separate runs. |

### Zoom fix retest

ST-18 passed on Windows 11 26H2 build 26300.9974 after wheel zoom was limited to the visible snip. All 14 automated checks passed with clipboard testing enabled. The corrected ZIP was extracted to a fresh folder, compiled with the launcher compiler settings, and passed all 13 default checks against the extracted source.

Run the updated regression suite with the staged source:

```powershell
.\Run-SnipLabRegression.ps1 -SourceDirectory '.\QA 0.2.0\Source' -TestClipboard
```

## Non-functional release checks

| ID | Area | Procedure and expected evidence |
| --- | --- | --- |
| NF-01 | Performance | Run Full to measure ten 4K edit/export cycles. Record time and machine specification. The initial 60-second hang guard is a regression limit. Measure interactive capture and scrolling latency separately on representative hardware. |
| NF-02 | Resources | Run 100 create, replace, export and dispose cycles. Record native GDI and USER handle growth after collection. The initial allowance is ten handles. Also observe memory during sustained interactive captures. |
| NF-03 | File handling | Automate Unicode paths and overwrite/reopen of PNG, JPG and JPEG. Manually test long paths, disconnected destinations, low disk space and read-only folders. A failure must preserve the loaded snip and allow a later save. |
| NF-04 | Accessibility | Check accessible toolbar names automatically. Manually complete capture, annotate, undo and save using keyboard only. Verify visible focus, screen-reader names and states, high contrast and 200% scaling. |
| NF-05 | Privacy | Check exports for location, camera, author and comment metadata and flattened redaction. On an authorized test workspace, observe network activity during local editing and declined Slack confirmation. |
| NF-06 | Reliability | With a known snip loaded, sleep/wake, lock/unlock, disconnect a display and change resolution. Verify image retention, responsiveness, subsequent capture and export. |
| NF-07 | Packaging | Extract the candidate to a path with spaces on a clean standard account. Test first and repeat launch, missing source/icon, read-only extraction location and previous-version coexistence. |
| NF-08 | Usability | A first-time participant uses the README to capture, mark, redact and attach evidence. Record task completion, errors and places requiring help. |
| NF-09 | Future macOS | Blocked until a Mac implementation exists. Cover Screen Recording permission denial/revocation, Retina and multiple displays, Command shortcuts, trackpad and mouse behavior, Preview paste, Spaces, sleep/wake and supported architectures. |

### Automated run on 7 December 2026

Windows 11 26H2 Home x64, build 26300.10075. The new Full suite passed 17 checks.
Ten full 4K edit/export cycles took 720 ms. After 100 disposal cycles, native
GDI and USER handle growth were both zero. These are local component measurements.
The new Smoke suite covers editor startup, annotations, redaction and full-size
PNG/JPEG export. Manual cases above remain open unless separately recorded.

## Release decision

Use the supported platform and feature list to finalize coverage. Require every applicable P0 case to pass on the supported release configurations and resolve or explicitly accept any remaining failures or blocked cases before release. Rerun affected cases and the primary capture workflow after fixes.

## Execution record

Cross-version sign-off is **pending**. The Snip Lab 0.1.0-beta build compiled on Windows 11 26H2 Home x64 (26300.9818) and reported the expected product and file versions. Seven component regression checks and the optional clipboard check pass. The release ZIP first-launch build and editor opening were observed on the existing non-admin account. Full end-to-end output verification remains open.

### Run on 10 November 2026

Release ZIP tested from Downloads, SHA-256 `99DEC99A9F913E4A5719ADB2BEB7AB2AFAA08FF06A8D2D73CAD91C382F34C9BD`. Extracted test package is in `QA release run cb2c5f33\Snip-Lab`. No application source fixes were made.

| Case | Result | Observations and remaining coverage |
| --- | --- | --- |
| ST-06 | Pass | Invoked the release source's Copy Image command with a synthetic 200 × 120 image containing a 40 × 30 redaction. Read back the Windows clipboard and verified every pixel against the expected opaque black rectangle and white background. After the test process exited, Ctrl+V in Paint produced a 200 × 120 selection with the black rectangle visible. |
| ST-13 | Partial | The actual ZIP had no executable. Launcher compiled and opened the editor from a path with spaces under a non-admin account and returned 0. A second invocation returned 0 and retained the executable timestamp, but its editor handoff was not observed. Direct executable relaunch opened successfully. A clean account and Windows warning experience remain untested. |
| ST-14 | Blocked | Two displays were inventoried, 1920 × 1080 at (0,0) and 2560 × 1440 at (1920,13). A synthetic grid fixture opened and toolbar capture started. The untitled selection overlay was absent from the automation tool's targetable windows. Mixed scaling, left-side arrangement and cross-boundary pixel comparisons remain untested. |
| ST-15 | Partial | Applied Redact through the editor and exported the loaded capture using Ctrl+S. A separate process decoded the 1877 × 1021 PNG and verified sample pixels inside and outside the redaction. Component tests passed full-rectangle redaction in PNG and clipboard output, and the clipboard image pasted into Paint. Live Slack output remains untested. |
| ST-16 | Partial | Opened Save PNG and cancelled with Escape. The dialog closed and the 1877 × 1021 capture remained in the editor. The subsequent Ctrl+S export succeeded. A locked destination failed as expected in the component test and a later save succeeded. Both fallback controls passed the capture retest below. Escape preservation of a known prior capture and the save-error dialog remain untested. |
| ST-17 | Blocked | Requires a first-time participant. No participant session was conducted. |

After the user dismissed the overlay, the editor was available with a capture loaded, enabling the Save and redaction checks above. The exact prior capture state was unknown. Controlled selections on the synthetic grid still require manual interaction with the untitled overlay.

### Findings

- UI-01, P2, fixed in the hotkey-fix ZIP. On Windows 11 26H2 x64, the rebuilt editor showed Ctrl+Shift+F9 when registration succeeded. A second instance showed New snip or Ctrl+N in both the empty-canvas hint and footer while the first instance held the hotkey. The seven default regression checks and both fallback capture checks passed.

### ST-16 fallback retest

On Windows 11 26H2 x64, the test fixture reserved Ctrl+Shift+F9 before the editor opened. The harness compiled the fixed build's source, invoked the New snip button and Ctrl+N handler, and supplied simulated drag endpoints to the real selection overlay. Both checks ran the desktop capture pipeline and compared every pixel of the resulting images against the fixture. The run exited with code 0.

| Control | Result | Evidence |
| --- | --- | --- |
| New snip | Pass | The button captured the selected gold rectangle at 60 × 40 pixels. |
| Ctrl+N | Pass | The shortcut handler captured the selected blue rectangle at 80 × 50 pixels and replaced the first capture. |

### Component results

All seven passed against source extracted from the tested ZIP using `Run-SnipLabRegression.ps1`.

1. Drag geometry normalizes four directions.
2. Arrow, box and numbered-step badges render.
3. Redaction survives an in-memory PNG round-trip at full resolution.
4. Undo removes the latest mark and a replacement image clears prior marks.
5. Disk PNG export fails to a locked destination, then succeeds after the lock is released.
6. Twenty successive image replacements and exports produce current image content.
7. Zero-size annotation gestures and empty undo remain safe.

## Windows compatibility

Repeat the applicable release cases on each target. Use a clean interactive desktop. Extract the release ZIP to a path containing spaces, run the launcher with no executable present, and verify the editor opens. Close and launch again to test the existing executable path. Record the Windows edition, patch build, architecture, .NET Framework release, and display setup.

| Target | Automated checks | Interactive checks |
| --- | --- | --- |
| Windows 11 26H2 x64 | 8 passed on build 26300.9818 with clipboard testing enabled | Partial, see execution record |
| Windows 11 25H2 x64 | Pending | Pending |
| Windows 11 24H2 Enterprise x64, if supported | Pending | Pending |
| Windows 11 ARM64, including 26H1 if supported | Pending | Pending |
| Windows 10 22H2 x64, if legacy support is in scope | Pending | Pending |

From the QA workspace, run the regression script on each test machine. It checks drag geometry, annotation rendering, opaque full-resolution PNG redaction, undo/reset, disk-save recovery, repeated exports, and empty gestures.

```powershell
.\Run-SnipLabRegression.ps1 -SourceDirectory 'C:\path\to\Snip-Lab\Source'
```

Add `-TestClipboard` in an interactive Windows session to run the eighth check. It replaces the clipboard contents with a synthetic redacted image. Paste into a blank Paint document and confirm the selection measures 200 × 120 pixels and shows a black rectangle on white.

On each claimed architecture, include 100% and 150% scaling and two displays with different scaling, with the secondary display to the left of the primary. Compare exported pixel dimensions and corner markers against the selection. Repeat with New snip, Ctrl+N, and Ctrl+Shift+F9. Check that Escape preserves the previous capture.

Check Arrow, Box, Numbered step, and Redact on a synthetic capture. Undo the latest mark and verify numbering starts again on a new capture. Compare PNG and clipboard outputs for full-resolution flattened redaction. Verify the bug template includes the captured dimensions and About shows the version. Check the Slack dialog's input validation and decline its confirmation using dummy values. A live posting check requires a separately authorized test channel and synthetic image.

[Microsoft Windows 11 release information](https://learn.microsoft.com/en-us/windows/release-health/windows11-release-information) · [Microsoft Windows 10 release information](https://learn.microsoft.com/en-us/windows/release-health/release-information)

| Build | Environment | Case | Result | Evidence or defect |
| --- | --- | --- | --- | --- |
| | | | | |
