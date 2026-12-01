# Decisions v0.3
1. Keep scene GUIDs and Unity version; runtime factory replaces active campaign to prevent hand-edited scene reference loss.
2. Use original pixel sprites and WAVs instead of unlicensed extracted media. Keep PPU and original physics scale compatible.
3. Latch correct seals and restore crates to prevent unrecoverable puzzles; reserve mandatory talent before optional spending; persist only upon win for stable retries.
4. Use PlayerPrefs separate namespace for prototype local progression; no network/server.
5. Archive legacy source/doc context, hide legacy tools to avoid wrong scenes. Actual compilation and balance deferred to local Unity verification.
