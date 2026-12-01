# RepoGamblingConfigure 0.1.0 editable reconstruction

This project was reconstructed from nezzy’s released 0.1.0 plug-in DLL. The archived decompilation is in [src](../src).

- [Original Thunderstore ZIP](https://thunderstore.io/package/download/nezzy/RepoGamblingConfigure/0.1.0/). SHA-256 `282F28973B69042E37CBA7C729288A6CB4FB01C2FA2A7E6124B06BE529E8402D`.
- The ZIP’s `plugins/RepoGamblingConfigure.dll` has SHA-256 `D406D7A5CB1C0A05EB472A6F0A7C48189216146D4127CE806E2E615C8DDB2C21`. It matched the preserved local DLL.

## Build

Use a .NET SDK that supports C# 12. The project targets `netstandard2.1`. Supply absolute paths to the assemblies extracted from your own installation and the pinned Thunderstore packages.

| MSBuild property | Reference |
|---|---|
| `GameManaged` | Historical R.E.P.O. `REPO_Data/Managed` directory containing `Assembly-CSharp.dll`, `UnityEngine.dll`, `UnityEngine.CoreModule.dll`, and `UnityEngine.UI.dll` |
| `BepInExCore` | `BepInEx/core` from BepInExPack 5.4.2305, including `BepInEx.dll`, `0Harmony.dll`, and `MonoMod.Utils.dll` |
| `RepoGamblingAssembly` | `REPOGambling.dll` from `DirtyGames-REPOGambling-1.7.1` |
| `RepoLibAssembly` | `REPOLib.dll` from `Zehs-REPOLib-4.2.0` |
| `MenuLibAssembly` | `MenuLib.dll` from `nickklmao-MenuLib-2.5.4` |

`nickklmao-REPOConfig-1.2.6` is a runtime dependency accessed through Harmony. Its DLL is unnecessary for compilation.

```powershell
dotnet build ./RepoGamblingConfigure.csproj -c Release `
  '-p:GameManaged=C:/path/REPO_Data/Managed' `
  '-p:BepInExCore=C:/path/BepInEx/core' `
  '-p:RepoGamblingAssembly=C:/path/REPOGambling.dll' `
  '-p:RepoLibAssembly=C:/path/REPOLib.dll' `
  '-p:MenuLibAssembly=C:/path/MenuLib.dll'
```

The default output is `bin/Release/netstandard2.1/RepoGamblingConfigure.dll`. Game and dependency DLLs stay in their original locations.

## Reconstruction and verification

- ILSpy 9.1 re-decompiled the verified release with the game and mod references present. This resolved dependency attributes, nested types, enum names, and other signatures left incomplete in the raw snapshot. The BepInEx GUID, version, and four hard dependencies match the released DLL.
- The editable source reads the same `PlayerAvatar.isDisabled` and `PlayerAvatar.steamID` fields through Harmony field references. This replaces three direct reads in the released DLL and lets the project compile against ordinary game assemblies with nonpublic fields.
- The SDK generates normal assembly attributes. The historical DLL has Debug metadata and an empty `IgnoresAccessChecksTo` attribute. The verified build uses Release metadata and does not carry that access attribute.
- The build passed with zero warnings and errors using .NET SDK 9.0.321, the pinned mod references, and archived game assemblies that expose the historical eight-argument `ChatManager.PossessChat` API. The archived `Assembly-CSharp.dll` has SHA-256 `E70077B06A387ABC5D2722C6F52E5FF0EE3223C4E5488CFFB144D5FD8CE4830A`. The original package lists R.E.P.O. 0.4.4.3. The exact patch version of the archived game DLL could not be independently established.
- Comparing the released and rebuilt DLLs with ILSpy yielded identical decompiled text for six of the ten top-level source types. The other four showed the field-access replacements and equivalent compiler branch and local-variable changes. The rebuilt DLL has a different hash. Live gameplay was outside this verification.

The staged project contains source and build instructions. Keep downloaded game and mod dependencies outside this directory.
