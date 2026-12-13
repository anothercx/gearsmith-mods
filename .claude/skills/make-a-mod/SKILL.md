---
name: make-a-mod
description: The order of work for making a GEARSMITH mod with an AI agent, from idea to a mod that plays well in the shipped game - write the design first, pick the closest example, art, manifest, scripts, test with keyboard, gamepad and co-op, then release. Use at the start of any new mod (a new weapon line, hero skin, monster, school, room set or challenge) and when unsure which other skill in this repo applies.
---

# Making a GEARSMITH mod

Which skill to read for what:

| task | skill |
| --- | --- |
| manifest fields, script hooks, limits, loading and debugging | `gearsmith-mod-api` |
| a hero, skin, monster, boss or summon sprite | `character-sprites` |
| a room or challenge map: order of work and mistakes | `map-craft` |
| what a map must look like (ground, palette, light) | `pixel-style` |
| open-air maps | `outdoor-craft` |

## 1. Write the design before any file

Put it in `reference/design.md` in your mod folder. `mods/monkey-king/reference/design.md`
is a complete example. Answer these in writing:

- What the player does with it, in two sentences. For a weapon: the three
  light hits, the hold, the skill, and how hold and skill link up (using one
  should set up or boost the other).
- Every move hits on its own. Bonus effects on stunned, bound or airborne
  foes are fine; a move that does nothing without them is not.
- What happens when it hits a teammate in co-op. It never hurts them; it
  uses them for something funny and useful (launch them, spin them, carry
  them).
- Three move-upgrade levels that look clearly different at each level.
- Cool, not cute. Flashy but readable in a crowded fight. Nothing left on
  the floor after the move. Sounds short, dry and not loud.
- For a monster: a mechanic that is new, not a reskin; every attack warned
  before it lands and fair to dodge.
- Gamepad: which button or stick does what. Every control must work as well
  on a pad as with keyboard and mouse.
- Names: in the game's own style, no real game titles, no third-party
  characters you do not have rights to. Public-domain myths are fine; a
  specific modern game's take on them is not.

## 2. Copy the closest example

`mods/monkey-king/` for a weapon line, hero, monster, school or rooms;
`mods/sandbox-bolt/` for one small script or a hand-made challenge map.
Change `id`, names, author and version first.

## 3. Art

Follow `character-sprites` for figures and `map-craft` + `pixel-style` for
places. Match the base game's pixel density and camera. Keep the concept
sheet, the full frame sheet and an in-game screenshot in `reference/`.
Only art you made or have the rights to goes in this repo.

## 4. Manifest and strings

Fill the manifest from `gearsmith-mod-api`. Put every player-facing text in
`strings.csv` in all eleven language columns; short, plain, no design jargon
(no "build", "proc", "synergy" in the game's text) and no hint essays: a
name and the key numbers.

## 5. Scripts

One `.sgd` per part. Route every hit through the API, call
`api.finisher_runes` from finisher-type moves, keep draw state in what
`save_state` returns (weapons) or in `me` (monsters) so teammates see it.
Keep per-frame work small.

## 6. Test in the shipped game

Run the game's own check until it passes (command and report fields in
`gearsmith-mod-api`):

```
GEARSMITH.exe --headless -- --mod-check=<mod folder> --mod-check-out=<report.json>
```

Then play it (`GEARSMITH.exe -- --mod=<mod folder>`, or copy it into the user
mods folder and press R on the Mods page):

- keyboard and mouse, then gamepad, start to finish;
- each move alone on a fresh foe; with an element rune and with Fire Wall
  socketed (the action rune must trigger);
- the busiest fight you can make, watching the frame rate;
- co-op with a second machine: the guest sees every move, warning and effect;
- mod switched off: the base game is unchanged.

An agent can run the check itself; feel, looks and co-op need a person
playing. Write what was tested and what was not into `reference/design.md`.

If the API is missing something the design needs, send a request with
`tools/request-api.py` and build the rest without it.

## 7. Release

Raise `version`, run the check again, upload from the game's Mods page
("Upload to Workshop", private first), and commit the mod folder (with
`reference/`) here: official mods in `mods/`, community mods in `community/`.
