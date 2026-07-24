# Artwork Workflow

The tracked manifest defines exact game-output contracts. Reusable source
artwork comes from rw-art's versioned template catalog.

```bash
./scripts/artwork.sh templates show sanicek-s-logo
./scripts/artwork.sh templates export sanicek-s-logo rimworld-mod-icon About/ModIcon.png --replace
./scripts/artwork.sh validate
```

The mod icon is the canonical `sanicek-s-logo` template's
`rimworld-mod-icon` variant. Export it through `scripts/artwork.sh` so the
pipeline verifies the cataloged bytes; it does not require generation,
candidate review, or paid provider access. Its exact SHA-256 is
`6d8d16106c8c3154db2b927c56368038698e3d55d56c55dc6c5ac29ad7744327`.

The default sibling checkout is `../rw-art-pipeline`; set
`RW_ART_PIPELINE_DIR` to use another location.
