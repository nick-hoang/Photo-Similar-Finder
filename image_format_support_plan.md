# Image Format Support & PDF Extraction Plan

## Overview
Extend Photo Similar Finder to support additional image formats (.tiff, .png, .bmp) and extract/process images from PDF files for printing purposes.

## Current Status
- ✅ Basic image formats already supported in `HybridSimilaritySearchService.SupportedExtensions`: `.jpg`, `.jpeg`, `.png`, `.bmp`, `.gif`, `.tif`, `.tiff`
- ✅ File dialog filter in `MainForm` includes these formats
- ⚠️ Need to verify all formats work correctly with thumbnail generation and feature extraction
- ❌ PDF support not implemented

## Implementation Plan

### 1. Image Format Support Verification & Enhancement
**Status**: Mostly complete, but need verification

#### Tasks:
- [ ] Verify `.tiff`, `.png`, `.bmp` work correctly with `ImageFeatureExtractor`
- [ ] Test thumbnail generation for all formats
- [ ] Ensure `System.Drawing.Image.FromStream` handles all formats correctly
- [ ] Add error handling for unsupported image variants (e.g., CMYK TIFF, 16-bit PNG)
- [ ] Update `DirectoryInventoryService` to filter by supported extensions (currently enumerates all files)

### 2. PDF Support Architecture
**Status**: New feature

#### Requirements:
- Extract images from the **first page only** of PDF files
- Process first page as a single image entry per PDF
- Cache extracted first page to avoid re-extraction
- Handle PDFs with embedded images vs. rendered first page
- Skip multi-page processing (only first page matters)

#### PDF Library Options:
1. **PdfPig** (recommended)
   - Pure .NET, no native dependencies
   - Open source (Apache 2.0)
   - Good for extracting embedded images
   - Can render pages to images (requires additional library)

2. **PdfSharp** or **PdfSharpCore**
   - Pure .NET
   - Good for basic PDF rendering
   - MIT license (PdfSharpCore)

3. **PdfiumSharp** / **Pdfium.NET**
   - Wrapper around PDFium (Chrome's PDF engine)
   - High quality rendering
   - Requires native binaries (distribution complexity)

4. **Ghostscript** wrapper
   - Industry standard for PDF rendering
   - Requires Ghostscript installation
   - Best quality but external dependency

**Recommendation**: Start with **PdfPig** for embedded image extraction, add **PdfSharpCore** for page rendering if needed.

### 3. PDF Processing Service
**New Service**: `PdfImageExtractorService`

#### Responsibilities:
- Extract images from PDF files
- Render PDF pages as images (for printing purposes)
- Cache extracted pages/images
- Handle multi-page PDFs
- Provide metadata (page number, dimensions)

#### Methods:
```csharp
public interface IPdfImageExtractor
{
    Task<Image?> ExtractFirstPageImageAsync(string pdfPath, CancellationToken cancellationToken);
    Task<IReadOnlyList<EmbeddedImage>> ExtractFirstPageEmbeddedImagesAsync(string pdfPath, CancellationToken cancellationToken);
}

public record EmbeddedImage(string SourcePath, string ImageId, Image Image, Size Dimensions);
```

**Note**: Only first page is processed. If multiple images exist on first page, extract all of them or render the page as a single composite image.

### 4. Integration Points

#### 4.1 Directory Inventory Service
- Update `DirectoryInventoryService` to:
  - Include `.pdf` files in enumeration
  - Optionally filter by supported extensions for performance
  - Track PDF files separately (may need special handling)

#### 4.2 File Entry Model
- Extend `FileEntry` to support:
  - PDF file detection (file extension)
  - Source file type (Image vs PDF)
  - Note: No page number needed since we only process first page
  - Each PDF file = one image entry (first page only)

#### 4.3 Feature Extraction
- Update `ImageFeatureExtractor` to:
  - Detect PDF files and extract first page only
  - Process PDF first page as a single image (render page or extract embedded images)
  - Cache extracted first page to avoid re-extraction
  - Handle PDF extraction errors gracefully
  - If multiple images on first page: render entire page as composite image OR extract all images and combine

#### 4.4 Thumbnail Generation
- Update `ThumbnailCacheService` to:
  - Handle PDF first page thumbnails
  - Cache key: `"path/to/file.pdf"` (no page number needed)
  - Generate thumbnails from rendered first page

#### 4.5 Similarity Search
- Update `HybridSimilaritySearchService` to:
  - Include `.pdf` in `SupportedExtensions`
  - Process PDF files through the extractor
  - Handle PDF page entries in search results

#### 4.6 UI Updates
- Update `MainForm`:
  - File dialog filter: Add `*.pdf` to supported formats
  - Result display: Show PDF indicator (e.g., "file.pdf" or "file.pdf (first page)")
  - Preview: Handle PDF first page preview correctly
  - Note: No page selection UI needed since only first page is processed

### 5. Caching Strategy for PDFs

#### PDF First Page Cache
- Cache extracted PDF first page as image
- Key format: `"{pdfPath}"` (same as regular image files)
- Store in thumbnail cache with same mechanism as regular images
- Invalidate when PDF file changes
- No page-specific caching needed (only first page)

#### Extraction Cache
- Cache first page extraction result
- Avoid re-extracting first page on every access
- Store in feature cache (same as regular images)

### 6. Performance Considerations

#### Lazy Extraction
- Extract PDF first page on-demand during search/indexing
- Don't pre-extract pages upfront
- Cache extracted first page for subsequent searches

#### Parallel Processing
- Extract PDF first pages in parallel (same as regular images)
- Use existing parallelism settings
- Each PDF file = one extraction task (first page only)
- Limit concurrent PDF extractions to avoid memory issues

#### Memory Management
- Dispose extracted images promptly
- Use streaming for large PDFs
- Consider page-by-page processing for very large PDFs

### 7. Error Handling

#### PDF-Specific Errors
- Corrupted PDF files
- Password-protected PDFs (skip or prompt)
- PDFs with no first page or empty first page
- Unsupported PDF features (forms, 3D, etc.)

#### Fallback Strategies
- Skip problematic PDFs with logging
- If first page extraction fails, skip the PDF entirely
- Provide user feedback on skipped files
- Log PDFs that couldn't be processed

### 8. Implementation Steps

#### Phase 1: Image Format Verification
1. Add extension filtering to `DirectoryInventoryService`
2. Test all image formats with thumbnail generation
3. Add format-specific error handling
4. Update file dialog filters

#### Phase 2: PDF Library Integration
1. Add PdfPig NuGet package
2. Create `PdfImageExtractorService` interface and implementation
3. Implement first page extraction only
4. Add first page rendering capability (render page or extract embedded images)

#### Phase 3: PDF Integration
1. Update `FileEntry` model to support PDF files (no page-specific changes needed)
2. Extend `ImageFeatureExtractor` to handle PDFs (first page only)
3. Update `ThumbnailCacheService` for PDF first pages
4. Modify `DirectoryInventoryService` to enumerate PDF files

#### Phase 4: UI & Search Integration
1. Update `HybridSimilaritySearchService` to include PDFs
2. Modify result display to indicate PDF files (optional: show "first page" indicator)
3. Update file dialog filters
4. Add PDF-specific error messages

#### Phase 5: Testing & Optimization
1. Test with various PDF types (text, images, mixed)
2. Test multi-page PDFs
3. Performance testing with large PDF files
4. Memory usage testing
5. Cache efficiency testing

### 9. Configuration Options

Add to `AppSettings`:
```csharp
public bool EnablePdfSupport { get; set; } = true;
public bool ExtractPdfEmbeddedImagesOnly { get; set; } = false; // vs render first page
public int MaxPdfPageResolution { get; set; } = 300; // DPI for rendering first page
// Note: No MaxPdfPagesToExtract needed (always first page only)
```

### 10. Dependencies

#### Required NuGet Packages:
- `UglyToad.PdfPig` - PDF parsing and embedded image extraction
- `PdfSharpCore` (optional) - PDF page rendering if PdfPig doesn't cover it

#### Alternative (if rendering needed):
- `Pdfium.NET` - High-quality rendering (requires native binaries)

### 11. Testing Checklist

- [ ] Single-page PDF extraction (first page only)
- [ ] Multi-page PDF (verify only first page is extracted)
- [ ] PDF with embedded images on first page
- [ ] PDF with rendered text/graphics on first page
- [ ] Large PDF files (>100MB) - first page extraction only
- [ ] Corrupted PDF handling
- [ ] Password-protected PDF handling
- [ ] PDF cache invalidation (first page cache)
- [ ] PDF first page thumbnail generation
- [ ] PDF first page similarity search
- [ ] Performance with many PDF files
- [ ] Memory usage with large PDFs (first page only)
- [ ] Verify subsequent pages are ignored

### 12. Future Enhancements

- PDF annotation support (extract annotations as separate images)
- OCR integration for scanned PDFs
- PDF form field extraction
- Batch PDF processing optimization
- PDF page preview in UI
- Support for other document formats (Word, PowerPoint)

## Notes

- **PDF support is simplified: Only first page is processed**
- PDF support is primarily for "printing purposes" - focus on first page rendering rather than embedded image extraction
- Each PDF file becomes a single image entry (first page only)
- No multi-page handling needed - simplifies implementation significantly
- Consider PDF first page extraction as a background process to avoid blocking UI
- Cache extracted first page aggressively to avoid re-processing
- Provide clear user feedback when PDF processing fails
- If PDF has no first page or empty first page, skip the file
