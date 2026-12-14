# AI usage log

## 2026-11-24: MAUI app with mock data (step 6)

Tool: Claude Code. I asked it to set up the solution and build the MAUI app with mock data. It wrote the code, I tested it and asked questions about the parts I did not understand.

### The hard parts (AI and research)

1. Showing the PDF and knowing which slide is open (FR-06, FR-07)
	- First idea: show the PDF in a `WebView`. Rejected: a `WebView` scrolls through the document, so the app cannot know which slide is open, and the Android `WebView` cannot show PDFs at all.
	- What we use: draw one page at a time as an image with the PDF reader that is built into the system. Windows: `Windows.Data.Pdf`. Android: `Android.Graphics.Pdf.PdfRenderer`. Both are in `Platforms/<platform>/PdfPageRenderer.cs` behind the same interface `IPdfPageRenderer`, so the rest of the app does not care which platform it runs on.
	- Result: no extra package needed, and "next/previous slide" and "jump to slide" are just a page number.

2. Buttons inside a list item that call a command on the page's ViewModel
	- A button in a `CollectionView` item has the item as its binding context, not the page ViewModel.
	- Fix: `RelativeSource AncestorType` with `x:DataType` on the binding, so it finds the ViewModel and is still a compiled binding (0 warnings).

3. Hover highlight (FR-10)
	- MAUI has `PointerGestureRecognizer` with `PointerEnteredCommand` and `PointerExitedCommand`.
	- First version used a yellow background. Changed to an orange border, because the text was not readable in dark mode.
	- Limit: a phone has no hover. On the phone you tap a note to jump to its slide.

4. Split view on laptop and phone (FR-15)
	- `OnIdiom` in the XAML: two columns on the laptop, two rows (slides on top, notes below) on the phone.

5. Checking that an upload is really a PDF
	- Checking the extension is not enough. The file content must start with `%PDF-`, and the file is at most 50 MB.

### What was wrong or changed

- The first `dotnet sln add` failed because the MAUI workload was still installing. Done again after the install.
- The Android build is not tested yet: the Android SDK is not installed on my laptop.
