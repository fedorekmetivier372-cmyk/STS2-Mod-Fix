# STS2 Mod compatibility workspace

Target: Slay the Spire 2 v0.115.0; Kilnback, Tidewing and Loomoth v1.1.0; BaseLib v3.4.8; UndoAndRestart v0.115.0.3.

Observed on Android: after floor restart, targeted attacks hang in the middle of the screen while defensive cards remain playable; undo does not restore cards. Root cause unconfirmed.

Phase 1: verify cloud .NET SDK and IL inspection tooling. Phase 2: inspect original assemblies and upstream undo/target restoration. Phase 3: patch only verified issues, preserve assets and game mechanics, validate on device. A successful compiler smoke test is not a game compatibility test.

Keep game binaries and private mod assets out of public repositories. No game executable or proprietary game assembly is included here.
