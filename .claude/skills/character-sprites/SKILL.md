---
name: character-sprites
description: How to make a character sprite for a GEARSMITH mod - a playable hero or skin, a monster, an elite, a boss or a summon. Covers the look rules (pixel density, size ladder, outline, palette and contrast against floor and props, readable silhouettes, cool not cute, the "young hero" style), the workflow (one high-resolution pixel-art sheet from an image model, read back to game pixels, fix at 1x, cut frames, check in a real room beside the hero), the prompt sentences an image prompt must contain, and the looks and mistakes already rejected. Use before drawing, redrawing, resizing or reviewing any character sprite in a mod.
---

# Character sprites for GEARSMITH mods

Applies to heroes and skins, normal monsters, elites, minibosses, bosses and summons. For the manifest fields that register sprites and frame names, read the `gearsmith-mod-api` skill (`.claude/skills/gearsmith-mod-api/SKILL.md`). A working example is `mods/monkey-king`: its sprites are in `mods/monkey-king/assets/sprites`, with frames named like `wukong_idle_f0.png`, `wukong_run_f0.png`, `cymbal_fiend_attack_f0.png`. Match that naming and do not invent manifest fields.

## 1. Division of labour (hard rule)

- The image model does ONE thing: generate one high-resolution pixel-art sheet with its own image generation (magenta background, all poses laid out in a grid).
- Never let the model draw pixels with code (a Python script placing squares, PIL rectangles, its own downscaling). That always produces blocky rubbish. Say so in the prompt (see section 3).
- Reading the grid back, quantising colours, fixing pixels at 1x, cutting and naming frames, and testing in a room are your job, done with an image editor or a short script of your own.
- Design first, pixels second. If the generated design is wrong, fix the prompt and regenerate. Do not rescue a wrong design with pixel edits.
- Do not hand-draw a whole character from scratch pixel by pixel. Hand-drawn figures were rejected repeatedly. Hand edits are for fixing a read-back (hands, face, one missing frame, alignment).

## 2. The look

### Pixel density (all characters)

- The world uses one pixel size. Every character, including bosses, is drawn with 2 x 2 screen pixels per art pixel (the game is 960 x 540). Never scale a sprite up to make it bigger. To make a character bigger, draw it with more art pixels.
- Smallest shape is 2 x 2 art pixels. A single isolated pixel is only for an eye highlight or a fang tip.
- Colours: 6 to 10 for small and normal characters, 12 to 16 for bosses (large flat areas need structure inside: fur clumps, muscle and bone boundaries, plate edges, one reflected highlight).
- Outline: a closed, near-black outline one art pixel wide. Glowing parts get an outline too.
- Large flat colour blocks. No texture, dithering, hair-thin lines, scattered specks (sparks, droplets, dust floating around the body) or one-pixel noise. Limbs, tails and wing bones are at least 2 pixels thick.
- Light comes from the upper left. No drawn ground shadow. Feet stand on the bottom row of the canvas.
- Detail follows size: small things get three or four big flat blocks, bigger things get more structure, never a different pixel size.
- Too fine is the most common failure. A character that looks good as a large image but mushy and fussy at game size does not fit the world. If a first sheet is too fine, regenerate with chunkier blocks and fewer shapes. Do not just shrink it.

### Size ladder (art pixels, body box of the first idle frame; the hero is about 27 tall)

| Kind | Height | Notes |
|---|---|---|
| Hero | canvas about 19-23 wide x 27 tall | 28 to 30 rows is the most for a special hero. A hero 1.2x the cast height is the limit; 1.8x was far too big |
| Small fodder, summon | 10 to 22 | |
| Normal monster | 22 to 40 | Mix them: some shorter than the hero, some equal, some taller. Taller ones can carry more detail |
| Elite, miniboss | 30 to 54 | Clearly taller than the biggest normal monster of the same area |
| Boss, strength type | 3 to 4 times the hero (about 72 to 96) | Melee, charges, ground slams |
| Boss, caster type | about 2 times the hero (about 48) | Small body, the spells fill the room |

An area's cast should have short, medium and tall, fat and thin, melee and ranged (at least a quarter ranged or casters). Do not shrink a character that already reads well.

### Heroes: the "young hero" style

- Age 14 to 16, bright and brave. Prompts asking for "serious, cool, lonely" produced old men, wuxia swordsmen and modern anime coats.
- Big round head, about half the height, full fluffy hair with a tuft or cowlick. The eye is a plain dark block (no slanted brow: one slanted line reads as old and angry).
- Small slim body, short limbs, covered arms and legs. Bare arms beside the hips with a skin-coloured row under the belt read as underwear.
- One bold dominant colour in one big shape, not four or five small zones. Pick a colour no other hero uses.
- One extra shape for the silhouette: short cape, hat, ponytail, pointed hood.
- Both boots point the facing direction, close under the body (not splayed).
- Dark near-black outline, 7 to 9 colours. Medieval European clothing that comes from the world, not from fashion.
- Grown-ups are allowed: keep the head size, the eye and the height, widen the body, make the beard or similar the one big shape.
- "Cool" heroes (legendary or boss-like heroes): the young-hero proportions read as cute. Use head about one third of the height, lean body, long legs, 17 to 19 years old, a narrow eye with one glint pixel, angular wind-swept hair, a cloak blowing back, armour accents, a ready stance. Keep them within 28 to 30 rows and keep the face readable at game size (an open hood showing a 4-5 pixel face, a 1 x 2 eye).
- Heroes whose weapon reads poorly at hero size can make the weapon part of the body (a flame in the raised hand) and draw it in the frames.

### Monsters, elites, bosses, summons

- A good cast looks like one set. Compare against the best existing characters, not against your own earlier sprites.
- **Big head, clear face.** Head is 40 to 50 percent of the body. Eyes are two or three pixels (white or yellow with a pupil), mouth open with teeth. A one-pixel glowing eye or a face hidden under a hat brim is no face at all. Skeletons: big skull, eye sockets as two dark holes.
- **Compact, solid body.** Low, wide, leaning forward, one complete silhouette with almost no holes. Ragged robes in strips, seaweed, grids (wheels, nets), thin poles and rows of thin tentacles turn to noise at game size.
- **One saturated main colour in three value steps.** Light top-left, a large dark area on the lower right and under the belly. A few light flat colours with no shadow side look like stickers; several shards of red, brown and skin colour look like a heap.
- **Posture with action.** Pounce, crouch, open mouth, raised weapon. Wide beats tall. A thin figure standing straight is the worst case.
- **Bright does not mean pale.** Get contrast from a saturated mid colour plus a clear light face.
- **Readable at a glance.** Fill the silhouette black: can you still say what it is? Abstract objects (pincers, shards, tongs, jaws) were rejected as "cannot tell what it is".
- **Distinct.** Each character has one exaggerated part and a silhouette no neighbour shares.
- **Cool, not cute.** Chubby, round, goofy animals (walrus, snail, fat bird) read as cute even with fangs. Pick bodies that are inherently fierce: skeleton, dragon, predator, demon, lich, undead, fire or ice elementals, tentacled aliens, giant plant monsters. Say in one sentence why it is cool before drawing.
- **No metal or stone constructs.** Plate, iron, brass or block-built golems come out as grey bricks. Prefer living bodies: muscle, fur, scales, wings, flame, smoke, bone.
- **Do not hang theme props on a cool body** (bells, keys, coins, books on a demon). Either the theme is the character itself (a chest monster that is a chest) or it lives in the moves and the arena. Check: does it still look good without the props? Is it one character or a character plus accessories?
- **Do not make everything an animal.** At most half of a cast. Fantasy factions (undead, goblins, orcs, elementals, slimes, demons, dragons, plants, tentacled things) beat people and beat plain animals. Characters made of objects must still be creatures with a face and limbs.
- **Dark theme is not a dark sprite.** A monster must stay the brightest, clearest layer: floor darker than props, props darker than monsters. Dark blue, dark purple or black monsters vanish on a darkened floor. Aim for a body-to-floor brightness ratio of at least 2.
- **Idle pose is a portrait, not a guard post.** Weapon resting diagonally on the ground or over the shoulder, the other hand behind the back, weight on one leg, body slightly turned. Not standing straight holding the weapon upright.
- **Bosses.** A boss gets a three-quarter pose, a cape or something streaming, a clear face, one glowing thing, 12 to 16 colours. The theme is the character (a pirate skeleton captain with his own hat, coat, cutlass, anchor), no stuck-on props. The player can read a boss in a single look: black silhouette still identifies it.
- **Multi-phase bosses.** Design the final form first, and make earlier forms grow from it (same face, same ribcage, same trim). Pass the final form's image as a reference and write "must be recognisably the same creature". A first form unrelated to the second was called strange and silly.
- **Boss presence** comes from upright posture, chest out, looking down at the player, and width and height (wings, cape, halo that widen the silhouette). It does not come from hunching or being on all fours.
- **Fit the scene.** For a boss of a specific room, give the image model a screenshot of that room and say: dark parts close to the room's stone, metal only in the room's dark trim, only fire saturated, rim light matching the fire. Saturated purple and orange against a dull room looked pasted in.
- **Summons (allies)** use the same bar as monsters and one shared ally mark (for example green eyes and one ember in the ribs) that enemy versions do not have. Groups of summons are normal-monster size, single big summons can be elite size.
- **Names.** Name a character like someone would actually call it (what it is, its rank, what it does). Do not glue function words and material words into a name nobody would say, and do not use object-describing syllables in the name.

### Animation

- Idle: breathe 1 to 2 pixels. Run: legs really step, each foot lifts once. Anticipation leans back, the strike snaps forward. Death is a falling or collapsing motion. Flyers use a drawn wing-flap loop, not a moved part of one frame.
- Walk cycles must be steady. Ask for each frame to be edited from the previous one with everything above the waist identical, and give bad frames back as "do not do this". Align fixed bright points (a glowing heart) horizontally when reading back, align feet when attacking.
- Change walk frames by distance covered, then derive movement speed from the frame rate. Changing frames more often than the drawn stride is the "walks slowly but animates fast" look.
- Typical hero frame counts: idle 4, run 4, attack 4, hurt 2. Check the frame names your manifest expects in `gearsmith-mod-api`.

## 3. Workflow

1. **Collect references into the mod's own `reference/` folder.** For each character keep three things in `mods/<your-mod>/reference/`: the concept sheet, the sprite sheet you read back from, and an in-room screenshot beside the hero. Use only images you made or generated, or that you have the rights to. Never put third-party copyrighted reference images (screenshots from other games, other people's art, film stills) in the repository, and do not feed them to the generator as references either.
2. **Write the brief.** Say who the character is, its role, size in art pixels, the dominant colour and the one big silhouette shape. State what a previous attempt got wrong as a ban. List the dominant colours that the rest of your cast already uses and ask for one none of them has. For a boss or elite, ask for a portrait pose. Ask for a few variants (a board of 4 to 6) and pick the one with the best silhouette that looks least like anything else.
3. **Generate one sheet** with the image model: all poses (idle, run, attack, hurt, death as needed) in a regular grid on a flat magenta background, high resolution.
4. **Look at the sheet first.** If the design misses, change the prompt and regenerate.
5. **Read the grid back to game pixels.**
   - Measure the pitch (image pixels per art pixel) from the dark outline runs at the edges. It is never what the prompt asked for (sheets came out at 13 to 18 image pixels per art pixel). Left free, a fit prefers too small a pitch, and the figure comes out too tall.
   - Take the median colour of the 3 x 3 centre of each cell. Never average whole cells and never take the most common colour inside a block: the image is interpolated, averaging gives grey mush, and majority colour deletes eyes, teeth and mouths that are one or two cells. Want it coarser? Make the model draw coarser, then sample cell centres.
   - Where the generated grid drifts by several pixels across the figure, no fixed-pitch read lines up. Copy it by hand at 1x: draw your grid on a 4x crop and compare side by side, row by row, until every cell matches. Measure the pitch by eye on a zoomed crop for very large figures.
   - Merge all poses of one character into one palette (about 9 colours for small ones, 12 to 16 for bosses). Do not use plain k-means on bosses: it swallows the rare bright colours (a red-hot blade tip, eyes). Merge by colour distance, or pin the few bright colours.
   - Drop isolated specks and far-away fragments. Only remove near-duplicate rows or columns when the figure is taller than the target, and protect the rows and columns of the eyes.
   - Merge near-identical outline blacks into one outline colour (two slightly different blacks mixed together are the main cause of speckles), and remove leftover magenta tints.
   - Purple, pink and magenta-ish bodies lose their skin when you remove the magenta background. Protect those colours explicitly and check for holes afterwards. A transparent hole inside the body (other than the gap between arm and body) means the read-back removed too much.
   - Check the result by counting colours and counting isolated pixels. Raw model output has thousands of colours and most pixels differ from a neighbour. The art you want has about a dozen colours and big flat areas. Do not ship a straight read-back.
6. **Bring it to size.** Do not resample. If the figure is too tall or wide, drop the single row or column most like its neighbour (never two cuts closer than two apart), more in the body band than the head band. Never squeeze a much-too-tall figure into the rows by hand: ask the model for the same design again at the right size, passing the liked variant as the reference. Write "drawn at exactly N image pixels per art pixel, M art pixels from head to soles", "simplify, do not shrink", and give the size of each part (skull 9 wide, eye socket 2 x 2 ...).
7. **Fix at 1x.** Common fixes: missing outline after a cut, outline pixels that came back as a dark shade, legs and boots that no longer line up, hand and eye shape. Rule: no coloured pixel may touch empty space without an outline pixel between. Legs and boots must match left to right (one boot a row higher shows as a limp). Heads: face clear, eyes readable. Hands: three pixels, on the outside of the clothing, light on top, dark bottom-left; an arm is a diagonal staircase from the shoulder.
8. **Cut frames and name them** exactly as your manifest expects (`gearsmith-mod-api`, example `mods/monkey-king`). All frames of a character use the same canvas size, feet on the bottom row, the cell centre in the middle of the canvas. If you change a body outline between versions, re-measure every anchor that points at it (hand, mouth, eye, weapon tip, projectile origin).
9. **Check it in a real room, not on a grey background.** Take a screenshot at the normal game camera with your character beside the hero and beside existing props, at 1x and enlarged 2 to 3 times. Look at: pixel size matches the hero and props; face (eyes, mouth) readable at 1x; the body is a few clear big blocks and not a lump; relative size matches the ladder; contrast against that room's floor; stands firmly (feet on the bottom row); all animations (idle, run, attack, hurt, death) with the legs really stepping. Keep the screenshot in `reference/`.
10. **Score yourself honestly** before showing the result, and compare a new version side by side with the old one. A redraw is not automatically better.

### Generating a heroes/monsters sheet: sentences the prompt must contain

Translate these into the prompt in your own words if you like, but keep their content:

- "Use ONLY your built-in image generation tool. Do not write code, do not draw with scripts, do not use PIL or any library to place pixels or resize. Output the generated image unchanged."
- "Pixel art on a flat solid magenta (#FF00FF) background. One regular grid of poses: <list the poses and the grid, e.g. 4 columns x 3 rows>. Every pose is the same size and the same character."
- "Every art pixel is a clean square block of about <N> x <N> image pixels. The pixel grid is perfectly regular. No anti-aliasing, no gradients, no dithering, no blur."
- "Chunky, simple, big flat colour areas. <6 to 10 or 12 to 16> colours. A closed one-pixel near-black outline. Light from the upper left. No ground shadow. No scattered specks or sparks."
- "The character is <W> x <H> art pixels (about <image size> image pixels tall). Keep the same design in every pose. Feet on the same baseline in every pose."
- "Head about <40-50 percent> of the body, clear face: eyes 2 to 3 pixels, <mouth/teeth>. One exaggerated feature: <what>."
- A "KEEP IT CHUNKY" line: "Simplify rather than add detail. No individual feathers, scales, hairs, cracks or rivets. At most one dark pattern band."
- "It must be recognisable as <what it is> when filled in solid black."
- "Idle pose like a boss portrait: weapon resting diagonally on the ground or over the shoulder, the other hand behind its back, weight on one leg. NOT standing guard holding the weapon upright." (bosses and elites)
- For a coloured cast: "Choose a colour for each that differs from the others. Restrained overall palette, not rainbow." A faction symbol is a symbol, not a colour scheme.
- Add references and say what each one is for: "ref/hero.png is only for the pixel technique and size scale, do NOT copy its proportions" or "ref/liked.png is the approved design, redraw it at the exact size below".
- Bans from earlier attempts: "Last attempt was too fine and blobby: <what>. Do not do this."

If the model returns Python files, an empty output folder or square-only blocks, discard the result and rewrite the prompt. Intermediate images from the generation session are sometimes better than the final one it hands over.

## 4. Rejected looks and mistakes already made

Hero looks that were rejected:

| Look | Why |
|---|---|
| Anything carried on the back | makes the hero look big |
| Spiky silver hair | edgy and ugly |
| Lines around the eye, goggles, glasses | read as glasses, cheap |
| Long hair on the lead, a hair band that is too long or too short | |
| Black trench coat with lapels | does not fit the world |
| Red headband with tails and flowing white cloth | too wuxia |
| Fur collar, swept-back hair, slanted brow, thick body | reads as fifty years old |
| Thick leather apron on a wanderer | wrong feeling |
| Sleeveless tunic, bare arms, pink | reads as underwear |
| Your own hand-drawn figure from nothing | scored 10 out of 100, worse than the default |

A cloth mask is fine on an assassin. Masks on a lead hero are not.

Mistakes and what happened:

- Letting the image model draw with code: blocks only. Only image generation, never code.
- Shrinking a detailed image to get a coarser one: faces disappear. Regenerate coarse instead.
- Over-fine clones next to the hero: "pixels too high, does not match, mushy". Compare to existing characters in a real room.
- Shrinking something that already read well: a boss that was shrunk to match the density rule looked worse. The density rule is for characters that read as mush. Bosses and elites should only get bigger, never smaller. Show old and new side by side before replacing anything that already looks good.
- Dark-themed monsters painted dark: they disappeared on a darkened floor and three similar fish looked identical. Stay the brightest layer.
- Skeleton crews that were tall, thin, tiny-headed, hung with rag strips and grids: ugly even though they were bright and scored high on the density check. Big skull, short body, thick arms.
- Metal or stone block monsters (iron rhino golem with a hammer): "ugly, grey bricks". Living bodies only.
- A cool demon hung with bells: it turned into a toy. Props belong to the moves.
- Cute bosses (fat walrus, round animals): swap for something fierce with sharp, angular shapes.
- A boss shown standing upright holding a weapon in front like a guard: use the portrait pose.
- Leaving a purple body without protecting its colour in the read-back: transparent holes in the face and head.
- A king skeleton redrawn 48 px tall and forced into 31 rows by hand: "completely different". Ask for the design again at the right size.
- A boss whose size was set by scaling the sprite up 1.5x: it breaks the shared pixel size. Draw bigger instead.
- A boss with a stiff front-on pose, a flat plank cape and a skull that blends into the bones lost to a boss with a three-quarter lean, a streaming cape, a dark hood framing a bone-white face and one glowing object. Brief the second design: three-quarter pose, flowing cape, hood-framed face, one glow, and give it a different colour than the boss you admire.
- A boss with a 1x pixel-hair detail and a coloured pixel touching empty space (no outline): looked broken. Run the "no coloured pixel next to empty space" check on every frame.
- A near-white part (all channels 237 or higher) glows in the game's world lighting, and pale warm skin tones can wash out near strong light. Keep a near-white only for hair, eyes, teeth or similar, check faces in a lit room, and check that nothing else needs to read next to a near-white area.
- Hero frames cut from one pose: if the head sinks, things that hang from the head (ponytail end, beard) go with it and things on the body stay. When the legs stretch, repeat the leg's last row so the boots do not detach.
- Slow-looking walks: frame changes more often than the drawn stride. Tie frame changes to distance.

## 5. Checklist before you call it done

- [ ] 2 x 2 screen pixels per art pixel, no scaling, correct size for its kind.
- [ ] 6 to 16 colours, one closed near-black outline, no specks, no holes, nothing touching empty space.
- [ ] Face readable at 1x; the black silhouette identifies it; it is cool, not cute.
- [ ] It is clearly brighter than the floor and props of the room it appears in, and clearly different from its neighbours in the cast.
- [ ] All frames share one canvas, feet on the bottom row, names match the manifest, anchors re-measured.
- [ ] Reference images (concept sheet, sprite sheet, in-room screenshot) are in the mod's `reference/` folder and contain only your own or properly licensed material.
- [ ] Screenshot taken in a real room beside the hero at the normal camera and looked at by you, with an honest score.
