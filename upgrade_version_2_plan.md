## Upgrade Version 2 Plan

### Goal
Scale Photo Similar Finder to handle very large libraries (tens of thousands of images, each up to ~100 MB) with responsive UX and maintainable infrastructure.

### Milestones

#### 1. Infrastructure & Storage *(implementing now)*
- Migrate feature cache to a structured datastore (SQLite/LiteDB with hashed keys, paging, maintenance tooling).
- Persist thumbnails and artifacts in organized cache directories with quotas and cleanup utilities.
- Add cache maintenance commands (prune stale entries, rebuild indices), ensuring data integrity before search starts.
- Lay groundwork for remote storage support (design abstraction for file providers).
- Introduce centralized path management for data/log/thumbnail roots and expose configuration to relocate cache volumes.

#### 2. Feature Extraction Pipeline *(partially implemented)*
- ✅ **Use thumbnail cache for feature extraction**: Extract features from pre-generated thumbnails (default 512px max) instead of original images, dramatically reducing processing time and memory usage.
- ✅ **Disk-persisted thumbnail cache**: Thumbnails are cached on disk and reused across sessions, with automatic invalidation based on file modification time.
- Create background worker service to continuously scan configured folders, compute embeddings, thumbnails, and metadata.
- Track per-file checksums (SHA-256) to avoid redundant processing; detect moves/duplicates.
- Support GPU acceleration for embedding extraction; auto-detect hardware.
- ✅ **Fast pixel access**: Use LockBits/Marshal.Copy for histogram computation on cached thumbnails for optimal performance.

#### 3. Similarity Engine
- Replace hybrid heuristic with learned embeddings (ONNX model) and optional histogram fallback.
- Integrate approximate nearest-neighbor (ANN) index (HNSW/FAISS/ML.NET ApproximateKNN) for low-latency search.
- Implement incremental index updates alongside periodic full rebuilds.

#### 4. Memory & Performance
- Ensure streaming image processing; avoid loading entire files in memory.
- Use SIMD/GPU paths for distance computations; configure parallelism per subsystem.
- Add dynamic throttling to keep UI responsive under heavy load.
- Build a multi-stage pipeline (IO → hashing → decoding) with bounded parallelism to keep disks and CPUs saturated without overloading memory.

#### 5. Directory Inventory & Sync
- Maintain directory snapshots with USN Journal/FileSystemWatcher fallback; schedule full and incremental scans.
- Provide CLI maintenance tool for cache rebuilds and integrity checks.

#### 6. UI/UX Enhancements
- Add admin dashboard (index size, cache hit rate, backlog, throughput, errors).
- Provide bulk import wizard, indexing status, and notifications when folders are ready.
- Support filters (date, folder, size, orientation) and saved searches.

#### 7. Settings & Configuration
- Expand configuration for concurrency, database connection strings, GPU usage, ANN parameters, cache quotas, and logging.
- Support environment overrides and secure storage for credentials.

#### 8. Testing & Validation
- Build benchmark datasets (1–100 MB images) with known similar pairs.
- Automate performance and stress tests (concurrent searches + indexing).
- Add integration tests for DB/filesystem consistency and crash recovery.

#### 9. Deployment & Monitoring
- Split UI from backend services (Windows service / self-hosted API) for server-side indexing.
- Implement structured logging, health checks, and log aggregation.
- Provide installer scripts and automatic update mechanism for models/indexes.

#### 10. Roadmap Execution
1. Prototype ANN + embeddings, measure baseline improvements.
2. Deploy background indexing service and new cache schema.
3. Refactor UI to consume backend APIs and add dashboards.
4. Harden production deployment (configs, logging, error handling).
5. Run final scalability tests and release documentation.

