# RepoGamblingConfigure 0.3.1

Configurable wheel payouts, Mystery rewards, and extra Shop rooms for REPOGambling 1.8.2.

The release ZIP includes the compiled plugin and the package files for REPOGambling 1.8.2. The repository project uses configurable dependency paths.

[Mod page](https://notsolazy.dev/mods/repo/repogamblingconfigure) | [GitHub Release](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases/tag/v0.3.1) | [Package guide](package/README.md)

## Source and build

The release build used REPOGambling 1.8.2, REPOLib 4.5.3 and MenuLib 2.7.0. Supply the game Managed directory as GameManaged, the BepInEx core directory as BepInExCore, and the profile plug-ins directory as ProfilePlugins. RepoGamblingAssembly may point directly to the DirtyGames DLL. Build with dotnet build src/RepoGamblingConfigure.csproj -c Release and pass the properties with -p:Name=path. The host controls Mystery Death in multiplayer.

[Provenance and checksums](PROVENANCE.md) | [MIT license for the original fix code](LICENSE)

## Version history

Each published version has a release branch named `release/<version>`, a matching `v<version>` tag and a [GitHub Release](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases). The branch records the available source and package provenance for that version.

| Version | Source | Release |
|---|---|---|
| [0.1.0](https://github.com/n0ts0lazy/RepoGamblingConfigure/tree/release/0.1.0) | Recovered from the published DLL | [v0.1.0](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases/tag/v0.1.0) |
| [0.2.0](https://github.com/n0ts0lazy/RepoGamblingConfigure/tree/release/0.2.0) | Maintained source with credited compatibility adapters | [v0.2.0](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases/tag/v0.2.0) |
| [0.3.0](https://github.com/n0ts0lazy/RepoGamblingConfigure/tree/release/0.3.0) | Maintained source | [v0.3.0](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases/tag/v0.3.0) |
| [0.3.1](https://github.com/n0ts0lazy/RepoGamblingConfigure/tree/release/0.3.1) | Maintained source | [v0.3.1](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases/tag/v0.3.1) |

The published source layout was compiled in a clean temporary copy with zero warnings and zero errors.
