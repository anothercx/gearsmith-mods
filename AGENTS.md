# Instructions for AI agents

This repository holds GEARSMITH mods and the material to make them. The game's own source is not
here and is not available; work only with the mod API.

- Start every mod task with `.claude/skills/make-a-mod/SKILL.md`. It says which other skill to read.
- Manifest fields and script hooks come from `.claude/skills/gearsmith-mod-api/SKILL.md`,
  `docs/api-reference.en.md` and the examples in `mods/`. Never invent a field or a hook; if the
  game rejects something, the Mods page shows why in orange.
- Official mods live in `mods/<name>/`, community mods in `community/<name>/`. Do not edit a mod
  outside the one you were asked to work on.
- Every mod keeps `reference/` with `design.md` and its reference art (concept sheet, frame sheet,
  in-game screenshot). Only art the author made or has rights to; no copyrighted third-party
  reference images.
- **Security comes first, performance second**, before features or looks. Players download mods
  from the Workshop and run them on their own machines. A mod must not try to get around the
  sandbox (no hidden or obfuscated code, no tricks to reach files, network, the scene tree or other
  players' data), must not ship anyone's personal data, keys or tokens, and must stay inside the
  API's limits. Never request an API that would open files, network or the scene tree to scripts.
  When reviewing a community mod, read every script before merging it.
- **Performance**: hooks run every frame or on every hit, with many foes and four players. Keep
  per-frame work and draw commands small, no loops over every foe or the whole item list each
  frame, keep textures and sound small, and check the frame rate in the busiest fight you can make.
- Every control must work with a gamepad as well as with keyboard and mouse.
- Every move hits on its own, finisher-type moves call `api.finisher_runes`, teammates in co-op
  see everything the player sees, nothing is left on the floor.
- Check every change with the game itself before calling it done:
  `GEARSMITH.exe --headless -- --mod-check=<mod folder> --mod-check-out=<report.json>` (game 1.0.3+),
  until the report says `"ok": true`. Feel, looks and co-op still need a person to play.
- When the mod API lacks something, send one request with `tools/request-api.py` (see the
  gearsmith-mod-api skill), tell the person, and build the rest without it. Never invent API calls.
