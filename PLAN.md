## Photo Similar Finder Implementation Plan

### Overview
- Build a Windows desktop application using WinForms on .NET (8 preferred; 6 acceptable) that finds images similar to a selected query image.
- Provide a main form where users choose a query image, trigger a search, manage one or more source folders, and review results in a grid.
- Combine perceptual hashing and colour histogram analysis for higher quality similarity scoring, while preserving responsive UI/UX and consistent aspect ratios.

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
- Implement a `HybridSimilaritySearchService` that blends perceptual hash distance and RGB histogram cosine similarity, weighting both signals to produce stable scores.
- Reuse `ImageFeatureExtractor` to compute reusable features (64-bin RGB histogram + 32×32 pHash) and `FeatureCacheService` to persist vectors keyed by file metadata.
- Allow future upgrades (e.g., ML.NET embeddings or LPIPS re-ranking) by keeping the interface contract intact and encapsulating feature logic inside dedicated services.
- Run similarity search asynchronously and report progress while scoring, ensuring UI updates happen on the main thread.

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
2. Create shared services: `SettingsService`, `ThumbnailCacheService`, `ImageFeatureExtractor`, `FeatureCacheService`, and `HybridSimilaritySearchService` implementing `ISimilaritySearchService`.
3. Build `MainForm` layout with query image picker, status strip, results grid, preview pane, and command buttons.
4. Implement folder management dialog, configuration persistence, and drag/drop for query images.
5. Wire search button to the hybrid similarity service, streaming results asynchronously and prefetching thumbnails.
6. Add custom cell painting/formatting to maintain thumbnail aspect ratios and caching support; hook preview panel to selection changes.
7. Integrate context menu actions, status updates, error handling, and feature cache persistence.
8. Plan automated/unit tests for settings, thumbnail cache, feature extraction, and hybrid scoring; add hooks for future ML-based ranking enhancements.

### Validation & Testing
- Manual tests: multiple folders, missing folders, large images, repeated searches, drag/drop scenarios, and visual inspection of top-ranked matches.
- Automated tests: unit tests for settings persistence, thumbnail cache, feature extraction accuracy, and hybrid similarity scoring edge cases.
- Optional UI automation via WinAppDriver for smoke testing main flow; add offline evaluation dataset for regression tracking if ML enhancements are introduced.

