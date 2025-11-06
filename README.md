# Photo Similar Finder

A high-performance Windows desktop application for finding visually similar images in large photo libraries. Built with .NET 8 and WinForms, Photo Similar Finder uses advanced perceptual hashing and color histogram analysis to identify similar images across your configured folders.

## 🎯 Features

### Core Functionality
- **Visual Similarity Search**: Find images similar to a query image using hybrid perceptual hashing and RGB histogram analysis
- **Multi-Folder Support**: Search across multiple configured source folders simultaneously
- **Fast Performance**: Optimized for large libraries (tens of thousands of images, up to 100MB each)
- **Smart Caching**: Persistent feature cache and thumbnail cache for instant subsequent searches
- **Background Indexing**: Optional prefetch indexing to pre-compute features in the background

### Image Format Support
- **Standard Formats**: JPG, JPEG, PNG, BMP, GIF, TIFF, TIF
- **PDF Support**: Extract and process images from the first page of PDF files (optional, enabled by default)
- **Aspect Ratio Preservation**: Thumbnails maintain original aspect ratios with proper padding

### Performance Optimizations
- **Thumbnail-Based Feature Extraction**: Uses pre-generated thumbnails (default 512px) instead of full-resolution images for faster processing
- **Disk-Persisted Caches**: Feature vectors and thumbnails cached on disk for reuse across sessions
- **Parallel Processing**: Configurable multi-threaded similarity scoring
- **LRU Memory Cache**: Bounded in-memory cache with automatic eviction
- **Fast Pixel Access**: LockBits/Marshal.Copy for efficient histogram computation
- **SHA-256 Deduplication**: Tracks file checksums to avoid redundant processing

### User Interface
- **Intuitive WinForms UI**: Clean, responsive interface with drag-and-drop support
- **Real-Time Progress**: Status updates and progress indicators during search and indexing
- **Results Grid**: Sortable results with thumbnails, similarity scores, and metadata
- **Folder Management**: Easy configuration of source folders with enable/disable toggles
- **Performance Metrics**: Optional display of cache hit rates and processing speeds

## 🚀 Getting Started

### Requirements
- Windows 10/11
- .NET 8.0 Runtime (or SDK for building from source)

### Installation

1. **Download the latest release** from the [Releases](https://github.com/nick-hoang/Photo-Similar-Finder/releases) page
2. **Extract** the application to your desired location
3. **Run** `PhotoSimilarFinder.WinForms.exe`

### First Launch

1. On first launch, you'll be prompted to add source folders
2. Click **"Manage Folders"** to add directories containing your images
3. Enable/disable folders as needed
4. Select a query image and click **"Search"** to find similar images

## 📖 Usage

### Basic Workflow

1. **Add Source Folders**
   - Click "Manage Folders" button
   - Add one or more folders containing images
   - Enable/disable folders using checkboxes
   - Click "OK" to save

2. **Search for Similar Images**
   - Click "Browse" to select a query image, or drag-and-drop an image onto the form
   - Click "Search" to find similar images
   - Results appear in the grid below, sorted by similarity score

3. **View Results**
   - Results show thumbnails, similarity scores (0-1, higher is more similar), and file paths
   - Click on a result to preview the full image
   - Right-click for context menu options (Open Image, Reveal in Explorer, Copy Path)

### Advanced Features

#### Cache Management
- **Rebuild Cache**: Use the "Rebuild Cache" button in Manage Folders to clear and rebuild all indexes
- **Cache Location**: By default, caches are stored in the application folder. Configure `CacheRootPath` in settings to use a custom location

#### Performance Tuning
- **Max Parallelism**: Control the number of worker threads (0 = auto-detect)
- **Max Results**: Limit the number of results returned
- **Prefetch Indexing**: Enable background indexing for faster subsequent searches
- **Cache Size Limit**: Adjust in-memory cache size (default: 256 MB)

#### PDF Support
- PDF support is enabled by default
- Only the first page of each PDF is processed
- Images are extracted from PDFs and treated as regular image entries
- Disable PDF support in settings if not needed

## ⚙️ Configuration

Configuration is stored in `config.json` (default location: application folder). Key settings include:

```json
{
  "SourceFolders": [
    { "Path": "C:\\Photos", "IsEnabled": true }
  ],
  "MaxResults": 50,
  "MaxParallelism": 0,
  "EnablePrefetchIndexing": true,
  "CacheSizeLimitMb": 256,
  "HashFilterTolerance": 12,
  "ColorFilterTolerance": 0.25,
  "FeatureExtractionThumbnailSize": 512,
  "EnablePdfSupport": true
}
```

### Settings Explained

- **MaxResults**: Maximum number of similar images to return (default: 50)
- **MaxParallelism**: Worker threads for scoring (0 = auto, based on CPU cores)
- **EnablePrefetchIndexing**: Pre-compute features in background (default: true)
- **CacheSizeLimitMb**: In-memory cache size limit (default: 256 MB)
- **HashFilterTolerance**: Perceptual hash difference threshold (0-64, default: 12)
- **ColorFilterTolerance**: Average color distance threshold (0-1, default: 0.25)
- **FeatureExtractionThumbnailSize**: Max thumbnail size for feature extraction (default: 512px)
- **EnablePdfSupport**: Enable PDF file processing (default: true)
- **CacheRootPath**: Custom cache location (null = application folder)

## 🏗️ Architecture

### Similarity Algorithm

Photo Similar Finder uses a **hybrid similarity approach** combining:

1. **Perceptual Hashing (pHash)**: 32×32 block-based hash for structural similarity
2. **RGB Histogram**: 64-bin color histogram with cosine similarity
3. **Average Color**: Fast pre-filtering based on dominant color

The final similarity score is a weighted combination of these metrics, providing robust matching across different image sizes, formats, and minor variations.

### Core Services

- **`HybridSimilaritySearchService`**: Main search engine combining multiple similarity metrics
- **`ImageFeatureExtractor`**: Extracts perceptual hash, histogram, and color features from images
- **`FeatureCacheService`**: Manages persistent feature cache using LiteDB
- **`ThumbnailCacheService`**: Generates and caches thumbnails for display
- **`DirectoryInventoryService`**: Tracks file metadata and changes
- **`PdfImageExtractorService`**: Extracts images from PDF first pages
- **`FeatureIndexingService`**: Background indexing service for prefetch

### Data Storage

- **Feature Cache**: LiteDB database storing feature vectors keyed by file path
- **Thumbnail Cache**: File system cache for generated thumbnails
- **Settings**: JSON configuration file
- **Logs**: Application logs stored in `data/logs/`

## 🔧 Building from Source

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code (optional)

### Build Steps

```bash
# Clone the repository
git clone https://github.com/nick-hoang/Photo-Similar-Finder.git
cd Photo-Similar-Finder

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the application
dotnet run --project PhotoSimilarFinder.WinForms
```

### Dependencies

- **LiteDB** (5.0.21): Embedded NoSQL database for feature cache
- **UglyToad.PdfPig** (1.7.0-custom-5): PDF parsing and image extraction
- **PdfSharpCore** (1.3.67): PDF rendering support

## 📊 Performance

### Optimizations Implemented

- ✅ Thumbnail-based feature extraction (512px max)
- ✅ Disk-persisted feature and thumbnail caches
- ✅ LRU in-memory cache with configurable size limits
- ✅ Parallel similarity scoring with configurable parallelism
- ✅ Fast pixel access using LockBits/Marshal.Copy
- ✅ SHA-256 deduplication to avoid redundant processing
- ✅ Pre-filtering with hash and color tolerance thresholds
- ✅ Priority queue for top-N results (minimal memory footprint)

### Performance Characteristics

- **First Search**: Processes images on-demand, extracting features as needed
- **Subsequent Searches**: Near-instant results for cached images
- **Large Libraries**: Handles tens of thousands of images efficiently
- **Large Files**: Optimized for images up to 100MB each
- **Memory Usage**: Bounded by cache size limits (default: 256 MB in-memory)

## 🗺️ Roadmap

### Version 2.0 (Planned)

- **ML-Based Similarity**: Replace heuristic approach with learned embeddings (ONNX models)
- **Approximate Nearest Neighbor (ANN)**: HNSW/FAISS integration for faster search
- **GPU Acceleration**: Optional GPU support for feature extraction
- **Background Worker Service**: Continuous indexing service
- **Advanced Filtering**: Date, folder, size, and orientation filters
- **Saved Searches**: Save and reuse search queries
- **Admin Dashboard**: Index statistics, cache hit rates, and performance metrics

See `upgrade_version_2_plan.md` for detailed roadmap.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. Areas where contributions would be especially appreciated:

- Additional image format support
- Performance optimizations
- UI/UX improvements
- Documentation improvements
- Bug fixes and testing

## 📝 License

Apache 2.0

## 🙏 Acknowledgments

- Built with .NET 8 and Windows Forms
- Uses [LiteDB](https://www.litedb.org/) for embedded database
- Uses [UglyToad.PdfPig](https://github.com/UglyToad/PdfPig) for PDF processing
- Uses [PdfSharpCore](https://github.com/ststeiger/PdfSharpCore) for PDF rendering

## 📧 Support

For issues, questions, or feature requests, please open an issue on the [GitHub Issues](https://github.com/nick-hoang/Photo-Similar-Finder/issues) page.

---

**Note**: This application is designed for Windows only. It requires .NET 8.0 runtime to be installed on the target machine.

