# Test plan v0.2 — pending Unity runtime
## Baseline
- Import 6000.6.2f1, check Console for compile/import errors. Open MainMenu, Play.
- Run Tools > Box Pusher > Run Gameplay Smoke Test. This checks original six levels only, including Retry and transitions. It intentionally does not update saved progress.
- Verify original levels: gate closes when crate removed, latching plate, heavy threshold, lift.
## New levels
- 07 Broken Rail: move crate near x=8 ledge; jump on crate, jump onto platform, cross 1.7-unit breach, reach exit. Falling below floor restarts; try again.
- 08 Power Failure: light crate must not trigger cyan socket; energy crate should. Verify door open and closes when energy crate removed.
- 09 Race Against Time: place crate on plate, observe 5 second timer, cross door; expire timer and verify closed; move crate off/on to rearm; gate must not crush occupied player/box.
- 10 The Lost Core: energy crate at first socket, heavy at second; exit requires both; use normal crate to reach 1.8-unit ledge and jump final breach.
## Cross-cutting
- A/D, Space, hold E; confirm frame animation, no missing sprites or references.
- Pause freezes gameplay/timer; Resume resumes; Restart and menu reset timeScale. Fall/crate loss triggers retry. Score computed once; 1-3 stars; record time/score; restart Unity to verify persistence.
- Verify all new audio clips play and volume slider persists. Verify HUD on 1280x720 and 1920x1080.
- Build Windows x64 and play the executable; inspect Player.log for exceptions.
No Unity Editor or C# compiler available in packaging environment; all runtime outcomes pending. Par scores and jumps require playtesting and tuning.
