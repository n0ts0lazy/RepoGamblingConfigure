# RepoGamblingConfigure 0.2.0

Quality-of-life upgrade pool and Shop secret extension for REPOGambling 1.7.1.

Maintained source, including the historical slot and wheel-death compatibility adapters. The project owner confirmed their inclusion. The local ZIP matches the original Thunderstore download byte for byte. [Upstream attribution](NOTICE.md)

[Install this version from Thunderstore](https://thunderstore.io/c/repo/p/nezzy/RepoGamblingConfigure/v/0.2.0/) Â· [GitHub Release](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases/tag/v0.2.0) Â· [Original package guide](package/README.md)

## Source and build

The full maintained project compiled with five warnings. Build src/RepoGamblingConfigure.csproj with dotnet build -c Release. Pass -p:GameManaged=path, -p:BepInExCore=path and -p:ProfilePlugins=path to the game Managed directory, BepInEx core, and a profile with the manifest-pinned upstream plug-ins. This version targets REPOGambling 1.7.1.

[Provenance and checksums](PROVENANCE.md) Â· [MIT license for the original fix code](LICENSE)

## Version history

Each published version has a release branch named `release/<version>`, a matching `v<version>` tag and a [GitHub Release](https://github.com/n0ts0lazy/RepoGamblingConfigure/releases). The branch records the available source and package provenance for that version.
