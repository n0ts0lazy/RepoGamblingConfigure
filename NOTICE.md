# Upstream attribution

RepoGamblingConfigure 0.2.0 by nezzy adds configurable behavior to REPOGambling 1.7.1 by DirtyGames.

- SlotSpinPatch.cs adapts the upstream SpinAndStop coroutine to run the patched spin sequence and calls the upstream reel-stop and special-prize routines.
- WheelDeathPatch.cs adapts the wheel-death announcement sequence and invokes the upstream DelayedDeath coroutine.

The MIT grant in this repository covers nezzy's original contributions. DirtyGames retains its rights in REPOGambling and the upstream portions of these adapters. The released plug-in uses the installed REPOGambling dependency. [DirtyGames' 1.7.1 release](https://thunderstore.io/c/repo/p/DirtyGames/REPOGambling/v/1.7.1/)
