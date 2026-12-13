---
name: map-craft
description: How to make a GEARSMITH room, challenge map or set of map props look like it belongs in the game. Use it when making or reworking a room, a challenge map, its floor, its props or its layout for a mod, and when a map of yours looks random, sprinkled, like a pile of objects instead of a place, has lines on the floor, or has things in the player's way. This skill is the order of work and the list of mistakes to avoid. How to declare the map in a mod is in the gearsmith-mod-api skill and in the room and challenge sections of docs/ in this repo.
---

# Map craft (GEARSMITH mods)

A good GEARSMITH map reads as one place with a story, one bright accent, quiet ground and a few small scenes. A bad one is a pile of props on a floor. Follow the order below and check the list of mistakes before you call a map done.

To declare rooms, challenges, props and floors in a mod, see the gearsmith-mod-api skill and the room and challenge sections of `docs/` in this repo. This skill does not define any fields.

Do not fix maps one by one. Make one model map, note what worked, then roll the same approach out to the others. Fixing each map separately costs a lot and gives little.

## Order of work

1. **Story, four sentences.** What this place was, who worked here, what happened, what is left. The props are what is left. An island or an arena is not a room, and without a story nobody knows what to put in it.
2. **One accent colour.** Pick one bright colour that nothing else on the map uses: a red carpet, autumn leaves, a white-hot furnace heart. Push the floor, the void, the sea and the props down in brightness so the accent stays the brightest thing. Monsters must still read brighter than the props.
3. **A mockup at the game's pixel density.** Ask an image model for a crop of the game screen: about 384 x 256 game pixels with the hero in it, every game pixel a 4 x 4 block. Give it a real screenshot of the game and the hero at the same scale as a reference. Ask for several versions and pick one. The mockup is for composition and palette only. Never cut sprites out of it: its hero comes out about half the real size.
4. **Pieces at game density.** Make the picked pieces as separate image-model sheets, then read them back down to the game's pixel size. Image models draw about twice as coarse as asked, so measure the pitch you actually got and read back at that. Judge a piece's size against the hero (about 28 art pixels tall), never against the numbers in your prompt. Give every piece of one place the same palette. Do not use a generated image as it comes: bring it into the place's palette, remove the smooth AI look (soft gradients, mixed pixel sizes, noise), and never reuse a piece from another place.
5. **Place by rule, not by hand per map.** Group pieces into scenes (see below) and let the placement follow rules (edges, spacing, clear paths) so a new map costs a layout, not a new art pass.
6. **Floor.** Lay one material in large soft patches, darkened, low contrast.
7. **Look at it in the game.** Put the mod in the game's user mods folder, open the challenge, and look at the room at the normal game camera. Take a screenshot beside the hero and beside a map from the base game. Be honest about the score and keep going until it stands next to the base game's best maps and looks like the same game.

**Only at the game's own camera.** Never zoom the camera in or out to fit a big map or to take an overview shot. To see a whole map, walk the hero and take several screenshots. Size a map in screens at that camera (one screen is about 30 x 17 cells) and judge every piece against the hero. Everything is drawn at scale 2 (one art pixel is 2 world pixels). Never scale a picture or a sprite to fit.

## What makes a map read well

- **Small scenes that each tell one thing.** Each scene is 3 to 5 props round one activity, standing on a patch of its own ground:
  - interrogation: a bench with a stain, a brazier, a rack;
  - cooking: a cauldron on a fire, firewood, hung meat, a bucket;
  - a night watch: a lantern post, a stool, fish bones;
  - washing: a laundry line, a brazier, a crate of greens;
  - hunting: a tent, a drying rack, a skinning table, a trap;
  - a ritual: a ring of stones round a totem, with bones.

  One glance says who was here and what they did. A heap of wreckage only says something broke. A scene need not show daily life: a ruin shows the moment it fell, a ritual place shows the rite. The test is that each scene says one clear thing about this place.
- **Proof details in the corners.** Cobwebs, a torch at a wall corner, a skeleton in a hanging cage, puddles. Small, but they make the place believable.
- **Light sources.** Torches, braziers, lanterns and fires cast warm pools on a dark floor and flicker. They are both the accent and the motion.
- **A floor broken up by soft patches, not lines.** Moss over bricks, stains on planks, trodden earth under a camp. Patches break the grid and pin a scene down.
- **One mood colour across the screen.**
- **Plan in this order:** small scenes, then corner details and light sources, then the big landmark.
- **Pixel-art feel.** Lay the ground from small stamped motifs. Keep most of the frame quiet and put colour in small pure spots. Dark but clean. Props toned to the scene, with a shadow and a patch of ground at their feet. Where you can, add light or cloud shadow that moves. A map that looks like a pasted texture or a smooth AI picture is not finished.

## Several rooms or floors in one map

- **Each room needs its own story, layout and skeleton, not only its own colours.** If five rooms use the same pieces under the same rules they look alike, and players say so. Give each its own scene (one is the vault door, one the shelf hall, one where the sand broke in, one the fallen guardian), and where it helps its own ground feature or light, inside the map's one palette.
- **Write down the skeleton before drawing:** what is solid, what is walkable, what is open. Check it against your other maps. The common failure is every map being "back wall on top, platform, ragged lower edge, void below". Vary it: corridor, ring round a pit, oval, platforms and bridges, two levels, a closed room with seating on all sides.
- **Check variety at thumbnail size.** Take one game-camera screenshot per room, shrink each to about 160 px wide and put them side by side. If two read as the same place, redo one. Rooms need different floor material and value, and a dark room must really be darker than its neighbours.
- **Do not tile a small swatch** over a whole room: it reads as a texture. Draw a floor, platform or back wall as one whole piece and use it as read back. Do not paint ground procedurally. Code may only fill what lies between pieces (water, void, sand) and it must stay quiet.
- **Randomness may only choose among authored scenes** or mirror and shift them. It never scatters single pieces. A floor made of several authored pieces that are joined differently each run beats one fixed picture. Do not ask an image model for a whole connected floor plan, since that fixes the layout.
- **Pieces join at an agreed port.** Decide its width, its row offset and what crosses it (a rail, a carpet, a doorway) before generating anything, and write it in every piece's prompt. Cover the seam with a joint piece made for it (a threshold, a door frame, an expansion plate). Pieces butted at different heights step the rails sideways and slice one piece's edge across the next.
- **Size from the base game's rooms.** A walkable area of roughly 1400 to 2200 cells, and 95 to 120 cells from hero start to exit, feels right. A fight room spans about two screens each way. A room that is too big for its props looks empty (about one scene per 25 to 30 floor cells), and shrinking it to one screen to hide a thin kit is worse. Keep the middle third open for the fight.
- **New play comes from the layout:** pillars to run round, a narrow pass, a hazard strip. Choose it per room, apart from the dressing.
- **Landmark against the exits.** The game draws big exit gates. A landmark door smaller than them, standing between them, reads as a third door. Move exits to the side walls and give the back wall to the landmark: one dense row of big scenes along the back, the landmark in the middle, the front open for the fight.
- **Doors need a reason to stand where they are.** Nine gates standing in the sea read as random. Give them a quay with gatehouses, or a wall. Ways fanning out thin to every door read as lines on the floor: use one avenue.

## Mistakes already made (do not repeat)

**Walkways and catching**
- **Nothing standing in a walkway, ever.** Players hate catching their feet. A standing thing goes only flush against the back wall (the first floor row) or at a hall's far left or right end. Never out on the open floor, on a neck or bridge, on a tongue between two cuts, or at the rim of a hole (the ring round a hole is a walkway). "Something to run round" is not a reason: terrain (holes, chasms, bites) provides that. Flat things (grass, flowers, sand drifts) may lie anywhere.
- **No slots.** A standing thing must either stand flush against a wall or edge, or leave a way at least 3 cells wide. Never leave a one- or two-cell slot, across or down, closed at one end by a thing. Generated and rule-placed things count too.
- **No invisible blocked cell.** A blocked cell must lie under something drawn.
- **Things drawn standing but walked through.** A thing drawn with height (a side face, a rim) is expected to stop the hero. Either it has a body and a cast shadow, or it is drawn flat. Slabs stamped into a floor picture are neither. A thing near a wall is one block flush to the wall; a thing out on the floor has a rounded body. Never cut cells to a rubble heap's ragged outline: the stair steps and one-cell pockets catch the hero.
- **A drawn wall must match the cells.** If a curved wall is drawn but cells are square, the hero ends up standing on the wall's foot. Make a cell walkable only if it is clearly on the floor side, and test by pushing the hero against every wall.
- **Generated things must not block the way.** Keep pieces at least 3 cells from doors, exits, portals, events, gates and devices, and 2 cells off the spawn-to-exit path. Smoothing or cleanup that runs after placement can still narrow or cut a way, so check again after the last step. Check every exit and every monster post is reachable from the hero start. If a cleanup step removes things, put a real drawn piece where a blocked cell is left, never an invisible wall.
- **Do not skip placement checks to save time.** One run that skipped them cut off exits and the whole map had to fall back to bare. Keep the checks and cache them.

**Floor**
- **No lines on the floor.** Panels, bands, mosaics, joints, lit lips, white scratch strokes and hollow frames are all seams, and players dislike them. One floor, no per-room variants of the same ground on a story map.
- **A wall must not end in a straight line on the floor.** Lay a wall-foot strip along every wall (straight edge against the wall, ragged edge out on the floor: a foundation course, banked dirt, a few fallen things) with a hard two-step contact shadow. Match the floor colour to the strip's dirt, not the other way round.
- **The walked surface is quiet, detail lives on the frame.** A floor of plates, each ringed with rivets, with a rivet row along every seam and a repeated rust streak, was called disgusting. Ask for big plain plates (6 x 4 cells or more, a thin dark seam, no rivets), sparse big rivets only on frame beams, one or two grates per piece, one shaped mark per piece. Say so in the prompt (plain face, big areas left empty, no repeated small patterns). This holds for bricks, planks, tiles and scales too.
- **Rubble, sand, gravel and coins are heaps, never a floor.** A whole floor of speckled rubble was called too fine and dirty, and things sank into it. Keep the floor as big clean slabs and put loose stuff in two or three heaps of a few large readable pieces beside the thing it fell from. Darken with a palette that keeps things one step lighter than the floor, never by multiplying the whole room darker.
- **Rows of rectangular flags read as tiles.** Use irregular slabs with joints a step darker, broken in clumps.
- **Ground tiles small.** Most stones about 20 to 28 x 10 to 12 art pixels, seams 1 art pixel. Big slabs make the hero look small. Make the ground a step darker than feels right, and walls no brighter or more saturated than the ground.
- **Do not recolour a generated piece in code to fix its look.** Generate it again.

**Props and scenes**
- **One piece per corner reads as sprinkled.** Put two or three groups per room, each of two or three pieces touching an anchor, at corners or along the back edge, with a few flat debris bits at their feet. Remove lone pieces.
- **Repeats.** The same piece twice in one room scored badly. Use each piece once per room and each debris kind once within about 8 cells. The same furniture repeated across a map loses points too.
- **Loose clutter under story pieces.** Remove generic clutter where a story piece stands. If clutter leaves a blocked cell, put a real piece there.
- **Small flats stay at a scene's feet.** Loose straw or coins on open floor read as litter arrows. A 20 px carpet reads as a bench: a runner needs art made as a runner.
- **Furniture in a box is not a place.** Furnishing, enlarging and refurnishing a hall without a new mockup left it at about 50 points. A new shape or size needs a new mockup. Big architecture the tile walls cannot draw (stands, curved walls, a crowd) is built from equal-sized bays with joints hidden by buttresses. To curve it, lay the bays flat, move each column down by the curve's drop, and keep verticals vertical. Stair-stepped bays read as stairs. Stands must read as seating: one long continuous row per tier (lit seat top over a dark riser) with narrow stairways between sections, joins shadowed, corners mitred. Stacked wall bands read as roof tiles.
- **Floating shadows.** Plain ovals under baked pieces make them float. Bake the shadow from the piece's contact pixels. Flat debris has no shadow.
- **Standing things baked into a floor piece sit at its back edge.** A piece with standing things sits against the back wall. Only pieces with a clear top may float in the middle.
- **Accent overpowered.** A void, sea or lava brighter than the accent takes the whole frame. Thin dull seams, white-hot only at peaks, small plates. What shows above a back wall must have a reason. Bright saturated colours in a backdrop bloom like neon: tone them down with a modulate, not by repainting.
- **Accent folded away.** Palette reduction can fold a few accent pixels into the stone round them. Keep them, and check floating bits and platform sides for a second bright colour.
- **Motion hidden.** An animated child added before the prop's sprite draws under it. Add it after the sprite. Props are drawn at 2x, so child sizes are in art pixels.
- **Mixed views.** The game is top-down three-quarter: tops and fronts show, no sides, and edges run straight across or up. Image models mix in side views and diagonal rails. Nothing in side view: a side-view stair was called a joke.
- **Houses.** A house is seen straight on: the roof from above as the biggest part, the front wall below, no side wall. Use an existing base-game hut as the reference and reject any sheet that shows a side wall.
- **Walls have thickness.** Stone with a top face and a face toward the camera. A flat saturated strip with a bright cap reads as a placeholder.
- **Stock exit grate.** Do not close every exit with the default iron grate. A story map should shut its exits with something of its own (a carved slab, a sealed door), made at the doorway's size.
- **Furniture at the hero's size** (20 to 40 art pixels tall), in groups at the walls. A block should not be a screen of bare floor: groups at the side walls and a floor piece or marks in the middle.
- **One exit door per room** that still reads as a way in after the room is cleared. No long corridors, no eight small rooms: a floor is a few big blocks joined directly, where a wall simply stops and the ground runs on.
- **Sheets of one job come back at different pitches.** Measure each sheet's real pitch before planning sizes, and size the room to what came back.
- **Do not make scenes in the sea or in a fight area.** If a planned scene spot lands on water, in a fight area or in a doorway, move it to the nearest spot where it fits, or drop it. Never leave it half on the sea.
- **Join pieces, do not chain small maps with bridges.** Many small maps joined by narrow bridges played badly (monsters standing on bridge edges). Make one big map and split the fights by zone, run the main path through the fights, and connect areas with wide ways.
- **A boss's places are one place at different times.** If a boss has several arenas, give them one world (the sealed hall, the well under it, the same hall centuries later under sand), with shared walls, floor and things, and a separate story line, accent and palette each. Do not make three unrelated looks.
- **A picture laid as a room needs its walk cells from the picture.** Derive the walkable cells from the wall picture's solid pixels and keep only cells reachable from the spawn, so the hero cannot stand on a wall or in a pocket behind a heap.

**Review**
- **Review every room at game camera, not a sample.** One screenshot per room, looked at at half size: is the floor one quiet area, and do the things' outlines separate from it? Score from screenshots at the player's real screen size (960 x 540); a wide review frame hid problems and scores came out about 8 points high.
- **Look at every corner and join** at the game camera before calling a map done, including the hero pressed against every wall.
- **Before calling a room fixed, open its whole-map screenshots and a close one per block and check every point above.** Moving props around is not a fix by itself.
- **Loading time.** Every placement check costs map load time. Keep a map loading in well under a second and measure after changes.
- **Do not break saved runs.** A map change means a saved run can resume into a changed map. The room must always be playable: hero on walkable ground, an exit that works. See the gearsmith-mod-api skill for what a mod must guarantee.

## Related

- Indoor walls and joints, forest clearings and shadows, monster brightness and size against the map, and sprites from an image model each have their own skills in this repo where they exist. Check `.claude/skills/` before starting.
