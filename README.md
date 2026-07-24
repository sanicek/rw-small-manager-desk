# Small Manager Desk

Small Manager Desk is a planned XML-only RimWorld 1.6 compatibility mod for
[Colony Manager Redux](https://github.com/ilyvion/colony-manager-redux). It will
reduce the basic manager desk and manager desk from `3x1` to `1x1`, allowing
compact manager workspaces without changing their cost, work speed, research,
power use, or other behavior.

The initial `0.1.0` project metadata is unreleased. This bootstrap establishes
the permanent identity, dependency, documentation, and local tooling only;
the gameplay XML patch is intentionally not implemented yet.

Do not add `About/PublishedFileId.txt` until the Steam Workshop page exists.

## Package Layout

- `About/`, `Defs/`, `Languages/`, and later `Patches/` or `Textures/` are maintained game
  content.
- `scripts/build.sh` recreates `artifacts/<package-name>` from an allowlist.
- `scripts/validate-package.py` checks generic package contracts.
- `scaffolds/csharp/` is excluded from packages until copied to root `Source/`.
- `artwork/` owns prompts and output contracts; raw generations remain outside
  Git.
- `docs/releases/` records exact release candidates and smoke-test acceptance.

## Build And Install

An XML-only build needs Bash and Python 3.11 or newer:

```bash
scripts/test.sh
scripts/build.sh
scripts/install-local.sh
```

`install-local.sh` defaults to
`~/.local/share/Steam/steamapps/common/RimWorld`. Set `RIMWORLD_DIR` for another
installation. It stages and validates the replacement before moving the current
installed mod, and restores the prior directory if installation fails.

The optional C# scaffold additionally requires the .NET SDK and RimWorld's
managed assemblies. Follow `scaffolds/csharp/README.md` to opt in.

## Dependencies

Colony Manager Redux (`ilyvion.colonymanagerredux`) is required and must load
first. No optional dependencies are declared. Its own dependencies remain its
responsibility and are not redistributed by this mod.

Release records capture the exact dependency version used for validation. That
known-good baseline does not pin future Workshop updates.

## Translations

English is the source catalog. Prefix keyed entries with the mod's stable key
prefix. Add translated languages under `Languages/<RimWorldLanguage>/` using
the same relative `Keyed` files and exact key and placeholder sets. Use
`DefInjected` for translated Def labels and descriptions.

The validator rejects missing catalogs, missing keys, duplicate keys, and
placeholder drift once another language is added.

## Releases

`About/About.xml` `modVersion` is the single release version. Compatible fixes
increment PATCH, backward-compatible features increment MINOR, and intentional
save, settings, Def identity, or supported-version breaks increment MAJOR.

See `docs/RELEASES.md` for the local release-candidate, checksum, smoke-test,
merge, tag, and GitHub release workflow. Hosted CI/CD is intentionally absent.

## Artwork

See `artwork/README.md`. Paid generation always requires a dry-run cost estimate
and explicit approval, followed by explicit user selection from the configured
candidate sheet. Only approved game-ready PNGs enter the tracked package tree.

## License

Project code and the included Sanicek maker badge are available under the MIT
license. Add `THIRD_PARTY_NOTICES.md` if redistributed content later requires
attribution or carries a different license.
