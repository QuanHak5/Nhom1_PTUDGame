# Test plan — NOT executed in Unity
## A. Compile/import
1. Open new root, wait import. Console must have no C# errors. Check all resources visually. Run Validate Campaign Assets, then Run All-Chamber Spawn Audit. Record full log. Spawn audit is structural, not puzzle solve.
2. Open MainMenu; start chapter 1, check input, scene load, camera, hero frames, music and SFX.
## B. Manual campaign
- L1: defeat slime with J facing enemy; F before kill must not open chest; F after kill gives gold once; wrong/empty seal does not latch. Move Wood with E; gate opens only when all requirements satisfied. Jump short gap, complete second chamber, exit. Verify save.
- L2: shop cannot spend gold on optional items before required Dash; buy Dash; jump+Shift from edge across gap; cooldown works. Second room two seals. Check chest opens once.
- L3: before Might stone x fixed; buy Might; use E to move it. If on low ledge, jump up, push crate off, regrab below. Test T and auto-recovery. Do not let wrong type latch.
- L4: buy Flame; unscharged box must not latch; Q near crate then push; Q away from uncharged crates uses spell. Observe spikes warning and hurt cooldown.
- L5: Frost charged box; bridge appears after first chamber cleared. Test damage from pit if bridge not ready.
- L6: Storm charge; gate powers ferry. Wait ferry, step onto it, ride without movement input, step/jump off at far bank. Check it carries hero; fix if slipping.
- L7: Double Jump; reach final 3.4-unit landing. Try optional chest. Confirm actual jumping distances with physics.
- L8: first upper seal reachable via double jump; push crate along ledge, then solve following seals in order. T rescues dropped crate. Try wrong order, must not latch.
- L9: Guardian telegraph, projectile blocked by terrain/box, frost slows; kill reward once. Test all ordered seals.
- L10: final guardian has 18 HP; verify defeat, all 4 seals in second chamber, final portal, menu, unlocked level 10.
## C. Regression
- Each elemental box requires charge, exact type, appropriate skill. Confirm all gates physically block when closed and never re-close once latched.
- Pause/shop must freeze movement, hazards, elapsed, cooldowns; resume works. Check volume persistence. R restart resets transient gold/skills; checkpoint keeps transient run; save after win only. Reset Progress twice confirmation. Verify old v0.2 keys unaffected.
- Test enemy hit once per attack, invulnerability, death/respawn, camera at tall altar, collision while holding crate, fall recovery, no NullReference on destroyed foes.
- Test full Windows build independently, ensure both EXE and data folder kept. Check 1280x720 and 1920x1080.
- Record PASS/FAIL, Console stack trace, video/reproduction and fix. Retest all affected levels. Do not claim runtime verification from static checks.
