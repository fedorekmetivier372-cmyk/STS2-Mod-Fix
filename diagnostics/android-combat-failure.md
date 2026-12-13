# Android combat failure: confirmed from supplied godot.log

Game v0.115.0, Android compatibility v0.8.1, UndoAndRestart v0.115.0.3 beta, Tidewing v1.1.0. Both UndoAndRestart and StS2-UnDoFloor were initialized (lines 127–132 and 335–338).

- Lines 1789–1806: Tidewing LEAF00, LEAF02 and LEAF01 completed action boundaries and snapshots captured.
- Lines 1807–2041: seven consecutive failed snapshot restores and seven failed recovery restores. System.Array.System.Collections.IList.Add throws NotSupportedException (Collection was of a fixed size), called by ObjectGraphSnapshot.TryRestoreContainer, then Restore, RestoreModels, RestoreAsync. Confirmed restore engine defect when processing an array. Exact destination field and originating mod unknown.
- Lines 2076–2082: LEAF00 successfully selects enemy index 2, but DynamicVarSet.get_Item receives a null key from Tidewing.Leaf.OnPlay. This is execution failure after selection, not proof of a target-selection defect. Sequence suggests partial restore corruption, causality not proven. No separate floor restart reproduction found in this sequence.
- Independent initialization errors: Prophet/Watcher type mismatch, MoreEnchantStandalone undefined Harmony target, PocketTrade unresolved type. Disable these during controlled regression, together with redundant StS2-UnDoFloor.

Repair plan: inspect exact array cloning/restoration logic and Leaf dynamic variable key source. Preserve array shape, element identity/graph mapping and readonly-field semantics; do not silently skip restoration or swallow exceptions. Confirm undo/redo, restart, dynamic var values, targeting and play effects with a new game using only required dependencies and one undo mod; compare vanilla and each custom character. No gameplay modification or verified repair yet.
