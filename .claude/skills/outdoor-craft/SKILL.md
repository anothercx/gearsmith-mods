---
name: outdoor-craft
description: Rules for making open-air GEARSMITH maps (forests, coasts, deserts, any outdoor biome) as hand-placed clearings that score well - the 45-degree view, nothing floating, joints to the ground, no seams, few things in groups, ground made of grass and earth with wandering edges, how roads enter, shadows, walkability, and the pitfalls already hit. Use it when a mod adds or changes an outdoor challenge room, outdoor props, ground, tree walls, roads or outdoor shadows, and when an outdoor scene looks random, floating, cartoonish, repetitive, or has invisible walls.
---

# Outdoor craft (GEARSMITH mods)

Generated outdoor maps scored 0 to 35 over several rounds. Hand-placed clearings, each object placed deliberately and then judged in the game, reached 84 to 95 out of 100. That is the method: a clearing is a room and the tree wall is its wall.

Read `pixel-style` with this skill (what the result must look like), and `map-craft` for the order of work. Declare maps, props and ground in a mod through `.claude/skills/gearsmith-mod-api/SKILL.md`.

## Why generated outdoor scenes fail

- Natural ground is not a grid. Rules that imitate it give stepped tree-wall edges, roads that repeat every tile, floors that repeat.
- An indoor room is framed by walls; an open field is not. Things set on open ground look dropped from the sky.
- Mixed art sources (your own drawings, generated art, a shader) do not match each other.
- Patching one detail at a time never fixes the method.

The fix: the clearing is the room and the tree wall is its wall; life scenes are grouped against the walls; a quiet middle is left for fighting; all art comes from one source and is matched to the scene.

## A map needs a story and one accent first

A set of island maps scored about 10: single props sprinkled at random and a patchwork of tile panels for the floor. The lead developer's complaints: it did not feel like a room, nobody knew what belonged there, and no single bright main colour set it apart.

- Write the story in four lines before any art: what this place was, who worked here, what happened, what is left. The props are what is left.
- Pick one accent colour that nothing else on the map uses, and push everything else down (floor and void included) so the accent stays the brightest thing. A lava sea brighter than the accent was a mistake.
- Make whole-screen mockups first, several versions, and pick one. Generated art often draws pixels about twice as coarse as you asked: read picked props back at the pitch it actually used, and judge size by the hero's height (about 28 art px).
- One group per room. Each piece alone in its own corner reads as sprinkled. Lay one floor; per-floor ground variants (bands, mosaic) are the seams.

## What gets scored, in order of weight

1. **Nothing floats.** The shadow starts where the object touches the ground. Check each object one at a time, and in 3x crops of a game screenshot.
2. **45-degree view.** Everything is seen from above at about 45 degrees: top faces show, depth runs straight up the screen at about 0.6, heights at about 0.75, flat circles are ellipses 0.5 to 0.6 tall. Never a front or side elevation.
3. **Everything fits the whole.** Same palette as the trees and the main building, light from the top left, a dark outline, the same level of detail. Not cartoonish. Compare every object beside the trees at 3x.
4. **Joints to the ground.** Sawdust under a saw-horse, chips round a block, ash round a fire, grass and moss at stump and rock feet, needles at tree feet, trodden earth where people stand and walk, joined to the path by small ways.
5. **No ground seams.** Material edges wander off the cell grid. Never ordered-dither checkerboards, evenly scattered dots (they read as snow; detail comes in clumps and drifts), or repeating tiles. The floor under trees darkens with depth so gaps read as depth.
6. **Few things, grouped.** One activity per group (a tent, a fire, two stump seats, a smoker and a woodpile on one trodden patch). Things lean on each other or on a wall. One tall landmark stands alone. Anything merely scattered is cut. About three strong groups per clearing against the walls; the middle is a quiet fight space.

How the score climbed: from 35 (clearing too big and loose, things scattered, flat shadows) to about 80 (tight tree walls on whole cells, two life scenes, textured ground, joints, per-object shadows, bent edges), to the mid 80s (props redrawn in the 45-degree view, wood in the main building's colours, shadows from each column's own contact point), to 95 once the ground was reworked (below).

## Ground that scores well

- **One cover field decides grass or earth**, so every edge between them is the same frayed, clumped edge. Never two separate masks. Break every edge with fine noise so bites are 1 to 3 px and irregular.
- **Earth only where people work**: yards and worn ways between them. Do not draw paths; let the grass thin and the earth show through in clumps.
- **A 1 px shadow under the grass edge**, on the lower side of the upper material, is what makes grass read as lying on earth. The same for a bank over a way.
- **Use two or three tiles**, each at its own offset (and mirrored in places), mixed by a very large noise, so no repeat shows. Tone every tile once so it sits with the trees (darker, greyer, warmer); do not use a tile as it comes.
- **Wall's foot**: a drift of the wall's own litter (needles, moss) plus a darker patch of the near material, thresholded on distance to the wall and noise, not a uniform ring.
- **Shade the floor under crowns or walls in two hard steps**, not a ramp. Each tree throws an ellipse of shade to the side opposite the light. Under the trees the floor darkens with depth.
- **Detail in clumps, not a sprinkle**: a few groups of tufts and flowers at wall feet and round objects, with bare floor in the middle. Cap the count (a few dozen tufts per clearing), keep minimum spacing, and none on bare earth.
- **Moss, mud and sand work the same way**: a base tile recoloured by rank of lightness into a short ramp keeps its own pattern in new colours; calm the tile so its small features do not repeat in a grid; large soft patches in two steps; cushions or banks only where the material grows thick.
- **Roads** are calm shapes only: a ring round a feature, one gentle curve, at most one crossing. No Y-forks, no long narrow corridors, no plus-shaped crosses. A road enters a clearing as a tongue narrowing into the ground with a frayed edge, with its verge lit so the road is not a dark corridor, and with moss or grass reclaiming the way's edge in clumps. A lit lip on a way's lower edge and a dark bank on its upper edge sell the height.
- **Water** is lower than the ground. On a pool's far side show a few pixels of dark wet face under a pale lip; on the near side a dark wet line. Wet mud near water in clumps, not a band. Boardwalks should be rotten and broken (missing planks, sagging, snapped posts and rails): neat decks read as new furniture.
- **Smooth light**: any light falloff quantised in steps or dithered shows rings or a checkerboard at 3x. Soft fall-off for lights, broad soft sun shafts.

## Darkness, islands and coasts

The whole game reads as a dark dungeon, so a sunny outdoor map looks wrong beside it. But do not go to cellar darkness outdoors: grass, sand and sea stop telling apart.

- Darken by baking, with the same tone for every place in a stage so maps join without a step. Grade sand separately from ground (the ground's grade plus blue dusk turns sand to olive mud). Things one step brighter than floor. Sea bands darker; foam toned down, because white foam glares under the hero's light.
- One flat, big, connected island. No raised blocks, stairs or caves that split the map in two. Check by flood fill from the hero that all floor is one connected area. A worn earth way straight across the island cuts it in two again.
- Few things, grouped: a handful of small groves by the shore, far apart and out of the arena; a couple of small groups of what the sea leaves; two camps; the landmarks. About half the things you first want.
- A big meadow must not be one carpet: broad lighter and darker stretches, sand bays reaching in from the shore, low flowers in clumps.
- Avoid stepping stones in a line (a dotted line), one long road across, trees scattered one by one, and desaturating sand with the grass grade.
- Bright sand graded down reads as olive mud: use a cool pale sand ramp and a darker wet band along the sea. No footprints, wrack lines or debris dots on sand (they read as dirt). Keep the seabed a clean gradient (pebbles and kelp show through as grey grime). Big groves along the shore wall the sea off. Thatched huts, saturated cartoon palms and baubled pines clash with the dark style. A paved disc with a hard rim and raw grey stone looks like a coaster: run its stones out along the paths and drift sand over the outer courses. A flat green patch in the middle of a sand island looks like a slab.

## One open map made of scenes

An open map made by joining twelve clearings side by side showed seams everywhere. The lead developer wanted one big map with no walls.

- Make the ground of the whole map in one pass: one height field, one sand, the bank only round the outer edge, the road one packed band. Colour drifts between districts over a long, wandering stretch.
- When reusing scenes from other clearings, carry over only the pixels that differ from that clearing's own ground nearby (things, shadows, paving, water), never its ground: carrying the sand left pale boxes. A thing left out leaves its ground broken in clumps, never a box cut through paving. Fade at a cut edge over only a few pixels with noise: a wide fade made things half transparent.

## Chaining clearings into a stage

- Clearings of one size, with exits at fixed places so they can join in any order. Every clearing has a short stub of road to each side (a few cells long at most, 4 cells wide), and an unused exit stays wood, so no road leads nowhere.
- No trunk may stand on or just beside an opened road, and no tree may be left beyond the edge on a joined side.
- Each clearing keeps its own compact shape and its own story, with one fight area of at least 9 x 9 open cells in the middle and life scenes on the edges.
- Three clearings in an L, never three in a straight line. Doors in the last clearing, a relic or smith station in the middle.
- A wood border all round, at least three cells thick. No water, beach or open floor touches the map edge, so the seam between two joined clearings falls inside the trees.
- Sort every static tree once by where it stands, so a back tree never draws over a front one.
- A door arch needs wood behind it as high as the arch, or the hero walks under the art, and its doorway in front must be clear of things.

## Shadows (the rule that matters most)

- **Contacts.** Each column's lowest pixel is a contact, unless a neighbouring column reaches more than 4 px lower; then that column is an eave, a table top or a cart bed. A tree touches the ground only at its trunk.
- **Footprint.** The hull of the contacts is in deep shade. This shows between legs and under carts and tables.
- **Rim.** A dark band of about 3 px fading out below each contact.
- **Cast.** Each pixel is cast from its own column's ground line, mostly toward the side away from the light.

Two earlier versions made things float: an oval under each object (a drop shadow), and one shadow line for the whole sprite, which put it in front of the feet.

## Pitfalls already hit

- **Tall props seen from below.** Giant mushrooms showed their gills. The camera looks down about 45 degrees: caps and crowns show their top face and only a thin lower rim, stems show only their lower part. Say "from above you can never see the underside" in the generation prompt and attach the wrong image as the thing to fix.
- **Generated sheets.** Fixed grid cells clipped items and stretched them to their boxes. Find items as connected shapes, fit without stretching, ask for many at once and pick the usable ones.
- **Dithering.** Ordered dither on a boundary shows as a checkerboard; use irregular noise clumps. Light that is quantised in steps can dither into a grid at some values: pick values away from the quantising boundary.
- **Props drawn by hand beat generated ones for small things.** Every small prop is at the hero's scale (about 16 x 24 px). Oversized generated logs and stumps were "too big, cartoonish, mismatched". Anything unreadable at 1x is cut or redrawn (a kiln, a saw pit that looked like a table, a hide frame that read as a spider web). Generated trees are fine: a batch of mixed birches so the wood is not one tree repeated.
- **Your own scripted environment art** (trees, ground, stone drawn by code) was rejected repeatedly. Use generated trees and ground cleaned to the scene's palette.
- **Wall trees and things.** A wall tree must not stand in front of a building or pile. Trees just past the map edge stay in the static wood.
- **Fighting room.** A fight needs at least a 9 x 9 open area. A stone ring or hedged hamlet with only 7 x 7 inside is cramped.
- **Marks that depend on near-full alpha.** An alpha value of 254 can be dropped on import (the image is packed as opaque RGB), so such a mark vanishes in game while the raw image shows it. Carry such marks as data, not as faint alpha. Always judge in the game, not the raw image.
- **Two halves of one thing across a join** (a boardwalk crossing between clearings) must be counted from the shared map edge, not from each clearing, or the pitch leaves a gap.
- **Smashed things that stay shut.** A destructible thing's own cell is blocked, and a naive setup files solid things as non-solid edge decor, so smashing a fence opens nothing and the row stays a wall. Every cell a thing's drawing covers must open when it is destroyed, minus water and the bottom band of standing neighbours. Test by smashing a run of fence panels and walking through.
- **Invisible walls with only a shadow.** If a tree is skipped (in a doorway, beside a road, past a joined edge) but its blocked cell stays, you get bare ground with a baked shadow that cannot be walked. Every blocked cell must have something visible on it: a thing, a tree, water, rock, or a wall drawn into the ground. Blocks drawn into the ground must stay inside what is drawn (a pit's blocks were a cell wider than its rim).
- **A verge beside an opened road that is still wood.** Trunks near an opened road are dropped and the strip is drawn as bare ground, but the walkable floor only included the road cells, leaving two rows each side blocked with nothing drawn: an air wall. If the strip is drawn as ground it must be walkable. If it is drawn as canopy, water, reeds or rock, it stays shut.
- **Water drawn over an opened boardwalk.** If water is found by the colour of the base ground, a shut boardwalk is water, and the shader redrew water over the opened deck: a broken pier with the hero walking on water between. Anything laid over the base's water needs a mark telling the water not to draw there.

## Final check by eye

In the game, at the normal camera, in a screenshot next to a base-game map (the red maple wood is the bar for outdoors):

- Nothing floats; every object has a shadow and a joint.
- Everything is 45-degree view and fits the trees.
- Ground edges wander; no checkerboards, no even dots, no repeats.
- Few things, in groups; a quiet middle for fighting; one accent.
- Walk every road and edge in the real game: no air walls, no unreachable floor, nothing in a walkway, doors reachable.
