# First IL inspection (v1.1.0 / UndoAndRestart 0.115.0.3)

Source: diagnostic archive uploaded in commit da0afc15d5d79ef5388a2f577764392f7849b0ea; successful Actions run 49085051776.

Observed in all three character assemblies: shared Leaf.OnPlay implementation calls CardPlay.get_Target() and AttackCommand.FromCard(CardModel, CardPlay). Thus the obsolete one-argument signature is not present in this shared attack path. All three also override CreateCustomVisuals via Ink.Build and use custom scene construction. This is a shared surface for investigation, not evidence of a defect.

UndoAndRestart.Beta: CombatSnapshot.ResetTargetingState calls NTargetManager.CancelTargeting and clears <HoveredNode>k__BackingField via reflection; NormalizeCreatureInteraction resets _interactionAllowedBecauseAlive and calls NCreature.SetIsInteractable(bool,bool) using a saved interaction flag; SnapshotValidator checks IsInSelection and can emit 'The target manager remains in selection mode after restore.' FloorRestartService has a separate floor reload pathway. These are concrete candidate failure points for the described attack targeting symptom.

Custom mutable fields needing snapshot verification: Kilnback.Heart.started; Tidewing fields low/drawn/guarded and triggers; Loomoth fields drawn/guarded and triggers. No conclusion yet that the undo snapshot fails to save them.

Next evidence needed: reproduce using 0.115.0.3 with a new run; verify whether an ordinary base-game character can target after floor restart under otherwise identical conditions. Capture the log immediately after attempting a targeted attack and an undo; check for the target manager, creature interaction, snapshot restore, and custom visual errors. No gameplay code changed yet. A patch to bypass target selection would change behavior and is not justified by these findings.
