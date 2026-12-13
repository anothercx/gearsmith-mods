---
name: pixel-style
description: What a GEARSMITH map has to look like to read as pixel art and as one scene, whatever it is built from. Covers ground laid from small stamped motifs, a mostly quiet frame with colour in small pure spots, dark but clean palettes, props toned into the scene's light with shadows and ground contact, moving clouds and light, matching the game's pixel density, and how to stop AI-generated art looking like AI art. Use it when making or redoing the ground, palette, props or lighting of any mod map or challenge room, and when a map looks like a texture, a painting, dirty, "not pixel art", or does not feel like the base game's red maple wood or cellar.
---

# Pixel style (GEARSMITH mods)

The lead developer's verdict on several maps that did not match the best ones was "this does not feel like pixel art". This skill lists what separates the maps the team likes from the ones it does not. It is a guard list of causes and checks, not a template.

Order of work (story, accent colour, mockup, layout) is in `map-craft`. Open-air maps have extra rules in `outdoor-craft`. How to declare maps, props and grounds in a mod is in `.claude/skills/gearsmith-mod-api/SKILL.md`. This skill covers what the result must look like.

## The bar

The base game's red maple wood, the cellar districts and the burnt isles. Before scoring any map, put your mod in the game's user mods folder, open its challenge, and screenshot the room at the normal game camera next to one of those. Ask whether both could be from one game. Judge the game screen only, never a raw ground image on its own.

## What goes wrong, and why

1. **The ground is a painting made small.** The red wood's ground is a dark bed with small hand-shaped motifs of its own material stamped over it: leaves of 3 to 5 px in three tones, each with a base, a lit and a shaded pixel. Very few of its 2 x 2 pixel blocks are one flat colour. The maps that failed had flat planes, soft multiplied gradients, an ink line round the grass, or one flat dark plane.
2. **Colour count is not the cause.** A five-hue map can score well and a one-hue map badly. What the liked maps share: most of the frame is quiet (near-black, grey, or two neighbouring hues) and strong colour sits in small pure spots. The disliked gold vault was 95% one mid brown with no dark and no bright. A map with four hues in large areas at the same brightness also fails.
3. **Dark is fine, dirty is not.** The game is dark-themed, so dark is expected. Dirty means:
   - grey-brown or olive darks;
   - an ordered dither between tones;
   - pebbles and shells sprinkled everywhere;
   - tufts of one size everywhere.

   Clean dark means a dark with a clear hue (charcoal, night blue, deep green), tones that meet along a wandering, clumped edge, marks only where the story puts them, and one pure accent on top (embers, lantern light).
4. **Things look pasted on.** Causes found:
   - the object is drawn in day colours on a night map, brighter and warmer than everything round it;
   - it casts no shadow on the ground;
   - it has no joint to the ground.
5. **Nothing moves in the light.** The lead developer asked for drifting cloud shadows and light patches, an HD-2D feel. The red wood has sun shafts; an open map needs something in their place.

## Rules

- **Ground.** A bed tone plus stamped motifs of the place's own material, as small shapes with a base, a lit and a shaded pixel. Lay them in big drifts, thick and thin, with calm bed between.
  - Edges between two materials are made of the motifs themselves, with one hard step of shade under the upper material.
  - No ink line round a material, no multiplied gradient, no ordered dither.
  - Shade is a hard step (about 0.7 to 0.8 times), once or twice.
- **Frame.** Decide the quiet first: most of the screen one dark or one hue family. Then one accent, small and pure. A second accent only if it is smaller still, and nothing else may be brighter than the accent.
- **Dark.** Give every dark a hue. If a map reads dirty, look first for mid grey-brown or olive areas.
- **Things.** Tone them with the map's light: about a quarter of their colour toward grey and a step darker than daylight art, so they sit one step over the floor. Their bright warm pixels are only for light sources (flames stay untouched). Keep them one step brighter than the floor, not far brighter.
- **Shadows.** Cast from the scene's light, hugging the base in two or three steps. After any change to the ground's colours, look at the feet of every object: a ground repaint can silently switch the shadows off (the old shadow matched the old ground colour).
- **Feet.** Where a thing touches the ground, bank small clods of that ground's own material against its foot, in clumps with gaps, covering parts of the foot line. A ruled bottom edge lying on the floor is what reads as pasted on. By material:
  - stone: cracks running out from under a heavy thing, chips thrown round it;
  - sand or dirt: a bank against the windward end, thinning in clumps with floor showing through. Never an outline, a neat mound or an oval pad (an oval reads as a floating shadow);
  - metal: scrapes and dents.
- **Light that moves.** Open-air maps want drifting cloud shadows with patches of light between them; woods want sun shafts. Motion is by scrolling or stepped frames.
- **Density.** Ground and props use the same pixel size as the base game's sprites. A hero is about 28 art pixels tall: judge every prop against the hero. A repeating tile holds no large shapes, or the repeat shows.
- **Camera.** Judge and capture at the normal game camera, never zoomed. A zoomed-out overview hides the pixel size and lies about density. Pan at 1x instead.

## A place is its architecture first

An arena is a pit, a wall, stands, a crowd and torches. Furniture in a rectangular room is not an arena however it is arranged. Ask what the place is before asking what is in it. Three tries at one arena failed in turn because:

- a rule from outdoor ground was run on an indoor tile ("a rule from one kind of map run on another");
- the look was built in code with no whole-screen mockup, and the self-score was given against the author's own earlier version;
- only the third try started from a one-sentence description and a mockup of the whole screen.

Make a mockup (generated image) of the whole screen before building any look. Score against the mockup and a liked map side by side, never against your previous version. When in doubt, take the lower score.

## AI-generated art never goes in raw

The lead developer's rule: generated sheets, even read back at the right pixel size, still read as AI. The tells in pixels are blended edge colours, soft gradients inside one face, grain, and thousands of near-equal tones. Approved hand-made sprites have around 11 to 27 colours and very few isolated pixels. A raw generated wall had thousands of colours and most pixels without an equal neighbour. After clean-up it must have about 12 to 16 colours and no stray pixels.

Clean-up pass:
- **One palette per place**, fitted across all of the place's sheets together, as a ramp of a few hard steps per material (for example stone 8, iron 5, ash 3, fire 4). Fit a ramp per material; one ramp for everything gave stone fifteen near-equal tones and flattened the chains.
- Map every pixel to its nearest palette colour, with no dither. One-pixel blend lines between two tones go to the nearer tone. Specks under about 4 pixels join what surrounds them. Keep fire's single sparks.
- Look at 4x beside the raw version. The pass cannot redraw a shape: if the shape is wrong (every stone the same pebble, a tidy even row), generate it again.
- A flat floor may collapse to two tones. Give it its own five close steps and put single flags a step up or down. Where ramp steps are closer than about 8 in brightness value, set them by hand.
- Do not carry a piece over from another job or day: it keeps its own greys and reads as pasted on. Read every piece of a place with that place's palette, or generate it again from that place's mockup.
- Generated art draws the same thing at different sizes from sheet to sheet. An object that must be the same in two places is built from the first place's piece (sunk, broken, with new ground banked on it), not taken from the second sheet.
- Scenes drawn in code follow the same rules: whole art pixels, hard steps for light, baked pieces for anything with a shape, motion by scrolling or stepped frames, never by scaling or turning a texture.
- Code-drawn effects beside pixel sprites (circles, arcs, lines) give smooth edges and hairlines. Draw them on the sprites' pixel grid, fill swept tracks in runs rather than one line per frame, and for ground warnings use stepped edges, not slanted polygon edges. A line 2 screen px wide at 1x is one art pixel and is fine.
- Marks shaped like a pixel-thin ring with four spokes read as a crosshair. A seal in a floor is a worn ring with gaps.

## Mistakes already made

- **Pasted-on props on a mixed floor.** On one vault, the floor was earth in one place and iron in another and the props were brighter and more saturated than the scene, with a sliver of shadow to one side and the floor unchanged under them. Fixes: tone into the light, cast the shadow from the light source, make the ground answer the thing by material (see Feet), and recheck every piece's colours after the palette pass (generated coffers had violet wood).
- **Dirty first night map.** Right idea (night), wrong execution: grey-brown sand, ordered dither, pebbles and shells everywhere, and bright mint streaks. The streaks came from a colour painted in pre-grade values and then graded again. Paint after the grade, or reverse the grade first.
- **A rule copied to the wrong place.** Outdoor drifts and straw on a repeating indoor tile made the room busy. Match the rule to the kind of place.
- **Self-score inflated.** Scores of 80 and 84 became 50 when the lead developer looked, because the comparison was to the author's own earlier work. Compare to a liked map.

## Checks

- Squint at the capture: you should see three or four value masses, and the accent is the brightest small thing.
- Compare with the red maple wood or the cellar at the same size.
- Check that ground detail is in clumps and drifts, not evenly sprinkled.
- Check by eye that very few 2 x 2 blocks of the ground are flat colour, edges wander off any cell grid, and no checkerboard shows.
- Look at the feet of every object.
