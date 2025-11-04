## Photo Similar Finder Implementation Plan

### Overview
- Build a Windows desktop application using WinForms on .NET (8 preferred; 6 acceptable) that finds images similar to a selected query image.
- Provide a main form where users choose a query image, trigger a search, manage one or more source folders, and review results in a grid.
- Ensure smooth handling of images with varying aspect ratios through thumbnail scaling and preview techniques.

### User Workflow
- Launch app → load persisted folder configuration → prompt if none configured.
- User selects or drops a query image onto the main form.
- User presses `Search`; application executes similarity search across configured folders asynchronously.
- Results stream into grid with thumbnails, similarity score, and metadata; user can preview or open image locations.

### UI Design (WinForms)
- **MainForm**
  - Top: query image `PictureBox`, `Browse` button, `Clear` button, `Search` button, `Manage Folders` button.
  - Middle: `StatusStrip` with progress indicator, status text, and result count.
  - Bottom: `DataGridView` bound to results; includes custom image column, similarity score column, file path column.
  - Optional right pane: selected image preview with zoom (`PictureBox`).
- **Folder Management Dialog**
  - List of configured folders with enable/disable checkbox.
  - Buttons to `Add`, `Remove`, `Refresh`.
  - Validation for duplicates, missing directories; highlight missing entries.

### Aspect Ratio Handling
- Generate thumbnails using high-quality downscaling to a fixed bounding box (e.g., 256×256).
- Store thumbnails with transparent padding to preserve aspect ratios.
- Use `DataGridView` custom cell painting or `DataGridViewImageColumn` with `ImageLayout.Zoom` to maintain proportions.
- Preview pane uses `PictureBoxSizeMode.Zoom` and displays original dimensions metadata.

### Configuration & Persistence
- Implement `SettingsService` persisting configuration using `System.Text.Json` under `%AppData%/PhotoSimilarFinder/config.json`.
- Configuration schema stores:
  - List of source folders and enabled state.
  - Thumbnail cache directory (optional) and search parameters (e.g., max results, similarity threshold).
- On startup, load settings; if none, prompt user to add folders.

### Similarity Search Architecture
- Define `ISimilaritySearchService` interface returning ranked `SimilarityResult` objects (path, score, dimensions, thumbnail path).
- Provide initial mock implementation returning random results for UI development.
- Later integrate real similarity engine (e.g., ML.NET or external embedding service) without altering UI layer.
- Run similarity search asynchronously (`Task.Run`) and marshal progress back to UI thread via `SynchronizationContext.Post` or `BeginInvoke`.

### Thumbnail & Metadata Handling
- Implement `ThumbnailCacheService` storing cached thumbnails keyed by file hash + timestamp.
- During search, check cache before generating new thumbnail; update cache when source file changes.
- Supply metadata (file size, dimensions) for display in detail panel/status.

### Error Handling & UX
- Display `MessageBox` alerts for invalid query image, missing folders, unsupported formats.
- Disable search controls during active search; enable cancellation if feasible.
- Provide context menu on grid rows for `Open Image`, `Reveal in Explorer`, `Copy Path`.
- Log errors to local text log for diagnostics.

### Implementation Steps
1. Scaffold WinForms solution (`PhotoSimilarFinder.sln`) with `PhotoSimilarFinder.WinForms` project targeting `net8.0-windows`.
2. Create core services: `SettingsService`, `ThumbnailCacheService`, `SimilarityServiceMock`.
3. Build `MainForm` layout with query image picker, status strip, results grid, preview pane.
4. Implement folder management dialog and settings persistence integration.
5. Wire search button to async mock similarity service; populate results grid with data binding.
6. Add custom cell painting/formatting to maintain thumbnail aspect ratios and caching support.
7. Implement detailed preview panel and context menu actions.
8. Integrate logging, error handling, and unit tests for services.
9. Prepare for future similarity backend integration (define interfaces, dependency injection setup).

### Validation & Testing
- Manual tests: multiple folders, missing folders, large images, repeated searches, drag/drop scenarios.
- Automated tests: unit tests for settings persistence, thumbnail cache, and similarity service stubs.
- Optional UI automation via WinAppDriver for smoke testing main flow.

