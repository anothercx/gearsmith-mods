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
- Every control must work with a gamepad as well as with keyboard and mouse.
- Every move hits on its own, finisher-type moves call `api.finisher_runes`, teammates in co-op
  see everything the player sees, nothing is left on the floor.
