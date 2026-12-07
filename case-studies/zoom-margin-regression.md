# Case study · Wheel zoom outside the capture

In the initial Snip Lab 0.2.0 beta sweep, the mouse wheel zoomed and shifted a capture even when the pointer was over the empty canvas margin. This made it easy to change the view accidentally while reviewing or annotating an image.

## Reproduction

1. Load a synthetic capture and fit it to the canvas.
2. Move the pointer to a visible empty margin inside the canvas and scroll up.
3. Compare the image bounds before and after. The margin should leave the image unchanged.
4. Scroll over an off-centre point on the image. The point should stay under the pointer as the image zooms.

## Regression design

The canvas harness starts with a 200 × 120 synthetic bitmap displayed at half scale with a 16-pixel inset. The margin test first verifies that (4, 4) is inside the canvas and outside the image, then sends one wheel step and compares the full image bounds. A companion test checks pointer anchoring, wheel reversal, and both zoom limits. The fix limits wheel zoom to the visible snip.

## Evidence

- **13 November 2026, Windows 11 26H2 Home x64, build 26300.9974.** The initial ST-18 sweep found the margin defect. The historical retest recorded ST-18 passing after the fix and 14 harness checks passing with clipboard enabled. Source extracted from the corrected ZIP passed all 13 default checks.
- **4 December 2026, Windows 11 26H2 Home, build 26300.10075.** Compiled the 0.2.0 zoom-fix baseline from source and ran the default PowerShell/C# harness. **13 passed, 0 failed**, including both wheel tests. The clipboard check was omitted. This run covered component behaviour. Manual release-package checks remain open.

## Next evidence

Run the [release smoke test](../test-plans/windows-release-smoke.md) with the actual ZIP. Record before-and-after synthetic evidence for the margin and pointer checks, including the monitor scaling and candidate hash.

