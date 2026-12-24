# Source provenance for RepoGamblingConfigure 0.3.1

The release ZIP includes the compiled plugin and the package files for REPOGambling 1.8.2. The repository project uses configurable dependency paths.

The release build used REPOGambling 1.8.2, REPOLib 4.5.3 and MenuLib 2.7.0. Supply the game Managed directory as GameManaged, the BepInEx core directory as BepInExCore, and the profile plug-ins directory as ProfilePlugins. RepoGamblingAssembly may point directly to the DirtyGames DLL. Build with dotnet build src/RepoGamblingConfigure.csproj -c Release and pass the properties with -p:Name=path. The host controls Mystery Death in multiplayer.

[Mod page](https://notsolazy.dev/mods/repo/repogamblingconfigure) | [GitHub Release](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases/tag/v0.3.1) | [Archive checksum](release/SHA256SUMS) | [Package checksums](release/contents.sha256)

The tag identifies this source snapshot and its verified package. It makes no claim of a byte-identical source rebuild. The archived manifest and its original dependency list are in [package/manifest.json](package/manifest.json).

The published source layout was compiled in a clean temporary copy with zero warnings and zero errors.
