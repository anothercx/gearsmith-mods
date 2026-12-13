# Monkey King mod: design record

This is the design record of the official "Monkey King" (孙悟空) example mod. It shows how a full mod was designed: a new weapon line, a playable character, a monster, a school (crest), rooms and a challenge, all added through the mod system with no changes to the base game's content. Where the early design notes and the shipped manifest differ, the manifest wins; those places say "shipped as ...".

## Purpose

- The mod exists to test how customizable the game is. Everything lives in the mod: the base game contains nothing about the Monkey King.
- The content must be indistinguishable from an official new weapon: it appears in the forge, the codex, the move lab, co-op and save files, and has its own moves, move upgrades, icons, held sprites, sounds and text.
- Where the game had hard-coded tables (weapon lines, move groups, characters, monsters, sounds, icons), the engine was changed so they can be registered at runtime. The mod ships scripts that extend the same base classes the official content uses.
- The weapon is melee and uses the normal melee damage reduction and dodge rules, with no special exceptions.

## IP note

Journey to the West is public domain. Its characters and weapons are free to use. Later adaptations are not, so this mod does not copy the design or art of any specific modern game, TV series, film, animation or comic. Only features from the original story are used and drawn in the game's own style: a furred face, a gold band on the brow, an iron staff with a gold cap at each end, hair plucked and blown into clones, cloud riding. Staff-fighting moves (pole vaulting, planting the staff and slamming down from its top, staff spins) are generic martial technique. Names, icons and interface are original; move names are our own.

## Weapon line

- Line id `ruyi`, class melee, complexity 2, its own category (not a spear subtype).
- Tiers, shipped as five items: base "Banded Iron Staff" (`iron_staff`), advanced "Ruyi Staff" (`ruyi_staff`), and three legendary staffs: Thunderclap (`thunder_staff`), Icebreaker (`frost_staff`) and Deathtoll (`doom_staff`). Each has stat scaling relative to an existing base item (shipped: iron staff damage 1.15, attack speed 0.78, reach 1.25; Ruyi Staff damage 0.9, attack speed 1.1, reach 1.3).
- Drop weight 10, so the line drops often while the mod is enabled. The Ruyi Staff is a codex starter item.
- The item names "Ruyi Staff" and "Monkey King" are deliberate exceptions to the game's usual item-naming rules, because they are the story's own names.
- An artifact tier (hidden weapon, planned name "Pillar of the Sea") was deferred; it was not shipped. For that reason the hold move's name should be changed if the artifact is added.

## Look of the Monkey King

An early round drew a golden, youthful, cute monkey and was rejected: the character must be cool, not cute. The final direction:

- An adult monkey warrior, tall and lean with wide shoulders, a low stance, cold eyes.
- Dark figure: near-black brown fur, a dark body as the base colour.
- A thin gold circlet on the brow is the brightest pixel on the sprite. Gold is otherwise used only sparingly: staff caps, one edge of the shoulder plate, a faint glint in the eyes.
- Iron grey bracers and shin guards.
- One red sash at the waist, one pixel wide. Red is an accent only; it is never a cape.
- A monkey-face silhouette: protruding muzzle, deep eye sockets, fur. Not a human face, not a child's.
- Forbidden: opera face paint, winged crowns, long capes, things on the back, spiky silver hair, a red rump or face paint.
- Frame size 29 x 28, with idle (4), run (4), attack (4) and hurt (2) frames. Passive: tightband school crest, the ruyi weapon line, one extra dodge.
- Default look: with the mod enabled the run starts as the Monkey King even if the player has not unlocked costume changing (shipped as `default_look`). Players with the costume mirror can switch back.
- The mod's moves are written for a staff that is longer than a sword but still reads at the game's camera.

## Cymbal Fiend (monster)

From the original story, where a pair of golden cymbals traps the hero. A mid-sized flying monster (about 18 to 22 pixels), made of two bronze cymbals joined into a flat round body with one eye in the seam and verdigris on the rims. It moves by really opening and closing the cymbals, not by sliding.

- Move "Trap": it hops above the hero, a ground circle warns for 0.8 s, then the cymbals clap shut. A hit traps the hero in a dome for 1.5 s: the hero can move but cannot leave the circle, and other monsters outside keep attacking. Hitting the dome three times from inside breaks it early. A miss stuns the monster for 1 s, an opening for the player.
- Move "Shake": the cymbals clash and a sound wave pushes the hero away with little or no damage; it recurs about every 3.5 s.
- Shipped numbers include life 1.1, speed 70, trap warning 0.8 s, dome 1.5 s, dome hits 3, break stun 1 s, shake push 240.
- Appears in the second and third regions, at most two per room. In co-op the dome is computed on the host and drawn by clients.
- Shipped as three rooms: two open fragments for desert camps (one with two fiends, one with one) and a closed challenge-only hall with two fiends.

## Moves

All timings and damage are in the manifest. Every move has a spring feel: fast out, a small overshoot, a settle. Hits use the body-footprint melee reach rules; the drawn length is the hit length (the poke hits up to 0 to 12 units beyond the tip).

### Three light hits (basic attack)

1. Poke: the staff extends toward the aim point like a spring and retracts. The hit area is a thin line; it hits the first enemy on the line and the one just behind it.
2. Sweep: a half-circle swing with a gold arc trailing the staff head.
3. Finisher "Prop Up the Sky": the staff plants in the ground, lengthens and lifts the hero, who somersaults in the air and slams down ahead, with an impact ring at the landing point.

Rhythm 1.0 / 1.1 / 1.6 (a short blade is 1.0 / 1.1 / 1.5).

### Hold: "Calm the Sea"

Holding stands the staff upright and grows it longer and thicker, a huge staff visible rising out of the top of the screen, while golden cracks spread under the hero's feet. On release the giant staff slams down along the aim line: a narrow, long hit line. Enemies hit are thrown up, spin once and land. The longer the charge, the longer the staff (shipped: length 120 to 300, damage 1.6 to 3.2, cooldown 3.5 s); the width does not change (narrow hit, big picture). Bosses are not thrown; they take damage and a short stagger. The golden cracks fade within 0.5 s and leave nothing on the floor.

### Right click: "Clones"

The hero plucks a tuft of hair and blows. Three translucent gold clones pop out, each rushes to the nearest enemy and swings once, then scatters into drifting hairs (shipped: 3 clones, 7 s recharge, range 180, damage 0.8). The clones clear enemies by themselves without needing any other move.

### How hold and skill interact

- With clones in the field, holding the charge makes every clone raise its own smaller staff (shipped clone scale 0.7, damage 0.8) at its position. On release all of them slam together, like the ribs of a fan: three or four staffs fall at once.
- Clones also join the finisher: when the third hit lands with clones present, each clone does its own "Prop Up the Sky" slam.
- Each move still works alone. Interaction adds to it and is never required.

### Move upgrades

The forge offers an upgrade to a move line at weapon +4, +6 and +8. Each level adds one mechanic and a shape that is recognisable in a still frame. The effects use the staff's own materials (gold circlet gold and iron black), thin 2 to 4 pixel lines with a dark underlay, appearing half a beat after the hit. Upgrades use only things every move has (cooldown, hit, damage, range, landing point), so they still work if the skill slot holds another move.

| Line | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| Combo (finisher) | A thin ring in a circlet shape bursts out at the landing point. | Two rings; the second is larger and pulls enemies inside toward the centre. | A circle of small gold hoops lights up around the ring and a small staff drops on the toughest enemy. |
| Hold | Fine gold cracks open on each side of the slam line and burst half a beat later. | The cracks fork into a fishbone pattern. | A small staff stands up at the head of the line and slams a second time. |
| Skill (clones) | After the move, a tuft of hair drifts out and hits enemies it touches. | The hair becomes a small clone that adds one swing. | Two small clones; when they scatter they burst in a ring of hair. |

Shipped as three effect kinds (`ruyi_ring`, `ruyi_rift`, `ruyi_hair`) and three upgrade lines (`ruyi_combo`, `ruyi_hold`, `ruyi_skill`), all in gold (`ffd45a`).

## Teammate interplay

"Pole carry": if a teammate stands on the Calm the Sea line, they take no damage. The giant staff lifts them and carries them along the line to the tip, useful for rescue or for crossing ground, and they land with a small shockwave that hurts nearby monsters. The same person can be carried at most once every 3 seconds (shipped as `vault_cooldown` 3.0, `vault_time` 0.5, `vault_damage` 0.5, `vault_radius` 34). Co-op state runs on the host; clients draw it.

## School (crest) and runes

The mod ships its own school, "Tightband" (紧箍), with a crest icon and a gold colour (`f2b33d`) and a script for its crest behaviour. It has runes for the school (shipped: Hair Double, Somersault Strike, Staff Whirl, Flurry Chain, One Against Many). They appear in the doors, character page and codex like official school content. Engraving stones follow the game's gem catalog; the mod API had to be extended to register them.

## Sound

Sounds follow the game's sound rules: dry, close, layered, not loud. Normal hits about -21 dB, big moves -13 to -17 dB. The poke is a short metallic ring with a slight spring wobble. The big slam is a low thud with gravel. Shipped as nine named sounds (poke, sweep, plant, slam, rise, fall, giant, hair, ring).

## How the player gets it

- The line drops often (weight 10) and the Ruyi Staff is a starter item in the codex.
- Enabling the mod makes the Monkey King the default look.
- Challenge "Cymbal Trial": fixed seed, difficulty 1, start with the Ruyi Staff, with the cymbal hall included in the map.
- Languages: ten languages are written for every name and description.

## Lessons for mod authors

- Design the moves first: each must work alone, interact with others as a bonus, and have recognisable upgrade shapes.
- Make the hero look from one bright accent on a dark body, not from many colours.
- Give the monster a move that is telegraphed, fair and has a counter (here, break the dome or punish the miss).
- Keep the effects free of floor residue, and keep them readable at the game camera.
- Keep your own IP clean: use the source story's features, not another work's design.

## 中文摘要

- 这是官方示例模组「孙悟空」的设计记录，所有内容都通过模组加进游戏，本体里没有孙悟空的东西。
- 武器线 `ruyi`：近战，自成一类。镔铁长棍、金箍棒，加三件传说棍；掉落权重高。
- 普通攻击三下：戳、横扫、终结「撑天」；长按「定海」，越久越长，打一条窄线；右键「分身」三个，各扑一只怪。
- 联动：分身在场时长按，分身也各举小棒一起砸；终结时分身也各砸一次。
- 三条改造线在武器 +4、+6、+8 升级，各有三级，形状从静止画面就认得出，用金和铁黑两种材质。
- 队友联动「撑竿送人」：定海线上的队友不挨打，被棒挑起送到棒头，同一人 3 秒最多一次。
- 孙悟空形象：成年、暗色、帅，金箍是整张图最亮的一点，护腕铁灰，腰间一条红布，帧大小 29×28。
- 金铙妖：一对铜钹的飞行怪，招式「扣」和「震」，罩子可以打破，扣空会晕。
- 带自己的流派「紧箍」、符文、挑战「金铙试炼」和十种语言。
- 知识产权：《西游记》是公版，只用原著特征，不照搬任何现代作品的设计和美术。
