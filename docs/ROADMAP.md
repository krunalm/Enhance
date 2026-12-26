# Audit & remediation roadmap

Covers a full read of the source (every project, build file and vendored binary) across four
audits: code review, bugs, security and performance.

**How to read this.** Each finding has an ID, a severity and its evidence:

- **Reproduced** - observed by running the code (Mono, with the real AForge package).
- **By inspection** - follows from the source, or from the decompiled Phoenix framework.
- **Needs hardware** - depends on WIA scanner behaviour; no scanner was available for the audit.

Severity: **High** = data loss, a broken feature, or blocks all work. **Medium** = failure or
exposure under realistic conditions. **Low** = maintainability or an edge case.

Status: `Open`, `Done`, `Done, unconfirmed on a scanner`, or `Deferred` (with a reason).

## Phase 0 - Make it buildable and verifiable

| ID | Sev | Finding | Evidence | Status |
|----|-----|---------|----------|--------|
| BLD-1 | High | A clean checkout cannot restore. Restore shells out to the vendored NuGet 1.6 (2012), which predates TLS 1.2; nuget.org no longer accepts older TLS. | By inspection | Done |
| BLD-2 | High | Projects target .NET 4.0, whose targeting pack is no longer shipped with Visual Studio. .NET 4.0 has been out of support since 2016. | By inspection | Done |
| BLD-3 | Medium | `build.cmd` never runs the tests, although the README says it does: `build.proj` defaults to `Compile`. | By inspection | Done |
| BLD-4 | Medium | The solution's `Any CPU` configuration silently skips the WPF app, and `x86` skips the tests. | By inspection | Done |
| BLD-5 | Medium | No CI, so none of the above was noticed. | By inspection | Done |

## Phase 1 - Data loss and broken features

| ID | Sev | Finding | Evidence | Status |
|----|-----|---------|----------|--------|
| BUG-1 | High | `FileSystem.Save` deletes the existing file *before* writing. If the write fails, the original is gone. | Reproduced | Done |
| BUG-2 | High | `FileSystem.Save` ignores the extension: `.bmp`, `.jpg` and `.tif` all contain PNG data. | Reproduced | Done |
| BUG-3 | High | The Manage Documents tree is always empty. `ItemsSource` is bound to a `Root` object, which is not a collection, there is no item template, and the text is white on white. | By inspection | Done |
| BUG-4 | High | `CropAndStraighten` throws on 32bpp and 1bpp images. `ScannerService` always returns 32bpp, so it could never process a real scan. | Reproduced | Done |
| BUG-5 | Medium | Contrast, Brightness and FixColours throw a raw AForge exception on 1bpp images (black-and-white scans). | Reproduced | Done |
| BUG-6 | Medium | Requested scan area and resolution are not checked against the device. A3 on an A4 flatbed, or the hard-coded 50 dpi preview on a scanner with a 75 dpi minimum, is sent as-is and rejected. | Needs hardware | Done, unconfirmed on a scanner |
| BUG-7 | Medium | Scan intent is set *after* resolution. Setting `Current Intent` lets the driver reset resolution and depth, so the user's choice can be overwritten. | Needs hardware | Done, unconfirmed on a scanner |
| BUG-8 | Medium | If WIA is unavailable, "scan image" and "scan document" silently do nothing: Phoenix only writes the exception to the trace log. | By inspection | Done |
| BUG-9 | Medium | "Copy to Clipboard" crashes the app if another program holds the clipboard. | By inspection | Done |
| BUG-10 | Medium | Errors after a scan completes (for example out of memory) are swallowed; the user sees nothing. | By inspection | Done |
| BUG-11 | Low | `Scan(...)` dereferences null `pageSize`, `orientation`, `colorDepth` or `resolution`, and throws a COM error if the device has no items. | By inspection | Done |
| BUG-12 | Low | `ToBitmapSource` disposes the caller's bitmap, and catches an exception type `GetHbitmap` does not throw. | By inspection | Done |
| BUG-13 | Low | Scans lose their DPI and pixel format when copied, so a 300 dpi scan reports screen DPI. | Reproduced | Done |
| BUG-14 | High | `CropAndStraighten` turns photos that are already straight by 90 degrees: AForge returns -90 when it finds no lines to measure. Found by the new tests. | Reproduced | Done |

## Phase 2 - Security

There is no network surface and no untrusted input, so nothing here is critical. No package in use
has a known advisory in the NuGet vulnerability database.

| ID | Sev | Finding | Evidence | Status |
|----|-----|---------|----------|--------|
| SEC-1 | Medium | Scanned pages can be left in `%TEMP%`: the temp file is only deleted if every step succeeds. | By inspection | Done |
| SEC-2 | Medium | Unverifiable binaries run during the build: `NotifyPropertyWeaverMsBuildTask.dll` rewrites our assemblies, plus `NuGet.exe` and 14 xunit binaries. | By inspection | Done |
| SEC-3 | Low | The temp file name is created, deleted, then reused, leaving a window to substitute it. | By inspection | Done |
| SEC-4 | Low | No package source is pinned, so restore uses whatever feeds the machine has configured. | By inspection | Done |

## Phase 3 - Performance

Memory figures are calculated for an A4 colour page. The app is a 32-bit process (about 2 GB).

| ID | Sev | Finding | Evidence | Status |
|----|-----|---------|----------|--------|
| PERF-1 | High | Each scan is held about five times over (32bpp conversion, second copy, BMP stream, decoded image, WIA buffer): ~780 MB at 600 dpi, and more than the process can address at 1200 dpi. | By inspection | Done |
| PERF-2 | Medium | The first copy of each scan is never disposed; nor is the last image when leaving a scan screen. | By inspection | Done |
| PERF-3 | Medium | The display image is re-encoded, on the UI thread, every time the binding is read, including on every "back" navigation. | By inspection | Done |
| PERF-4 | Medium | `CropAndStraighten` leaks every intermediate bitmap: at least four per page and four per detected photo. | By inspection | Done |
| PERF-5 | Medium | 9600 dpi is offered for everything. A4 at that setting is ~27 GB of pixels, with no check beforehand. | By inspection | Done |
| PERF-6 | Low | Folder enumeration would run on the UI thread once BUG-3 is fixed. | By inspection | Done |

## Phase 4 - Code quality

| ID | Sev | Finding | Evidence | Status |
|----|-----|---------|----------|--------|
| QUAL-1 | Medium | `ScanDocumentViewModel` and `DocScanDocumentViewModel` are near-copies, as are `Drive` and `Directory`. | By inspection | Done |
| QUAL-2 | Medium | Change notification depends on the opaque IL weaver in SEC-2. | By inspection | Done |
| QUAL-3 | Low | WIA COM types leak through `IScannerService` into the UI, so nothing above it can be tested without a scanner. | By inspection | Done |
| QUAL-4 | Low | `WPFCommonDialog` implements a COM interface with 7 of 8 methods throwing `NotImplementedException`, only to forward one call. | By inspection | Done |
| QUAL-5 | Low | Shared model constants (`PageSizes.A4`, ...) are publicly reassignable and mutable. | By inspection | Done |
| QUAL-6 | Low | No feedback while scanning: `IsScanning` is tracked but never shown and buttons stay enabled. | By inspection | Done |
| QUAL-7 | Low | Imaging tests only assert "does not throw"; `CropAndStraighten` has no tests. | By inspection | Done |
| QUAL-8 | Low | Stale content: unused Caliburn.Micro redirect, dead README links, NCrunch file. | By inspection | Done |

## How the fixes were verified

Every push builds the solution and runs all tests on Windows (`.github/workflows/build.yml`). That
includes starting the real application and opening each screen.

The application tests also caught a hang introduced by the move to .NET 4.8 (BLD-2): on a slow start the
app stayed on "Loading...". `App.xaml.cs` explains the cause and the compatibility setting that prevents it.

What this does **not** cover, because no scanner was available:

- An actual scan. Before releasing, scan with a real device in each colour mode, use Preview, and try
  a resolution the scanner does not support. Check BUG-6 and BUG-7 in particular.
- Copying to the clipboard while another program holds it (BUG-9).
- The memory figures in Phase 3, which are calculated rather than measured.

Remaining limits: a temporary scan file still survives if the process is killed mid-scan (SEC-1), and
scans over 512 MB are refused rather than supported (PERF-5).

## Deferred - needs a product decision

These are not defects in existing behaviour, so they are recorded rather than changed.

| ID | Item | Why it is deferred |
|----|------|--------------------|
| PROD-1 | There is no way to save a scan: `FileSystem.Save` works but no screen calls it. | New feature: needs a decision on formats, location and naming. |
| PROD-2 | Choosing a folder in Manage Documents does nothing (`Files` and `SelectedFile` are never filled). | Unfinished feature; needs design. |
| PROD-3 | The Enhance.Imaging filters have no UI. | New feature. |
| PROD-4 | Phoenix, AForge, MahApps.Metro 0.7 and Autofac 2.6 are abandoned or many major versions old. | No known advisories. Replacing them means rewriting navigation and restyling every screen, which needs hands-on UI testing. |
