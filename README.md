# GEARSMITH Mods

Official mods for [GEARSMITH](https://store.steampowered.com/app/5467120/) (装备大师), their full
source and reference art, and the skills an AI coding agent needs to make new ones.

The game itself is closed source and lives elsewhere. This repository holds only what a mod author
needs: the mod API, examples, and the mods we publish.

## What is here

| path | what |
| --- | --- |
| `mods/` | official mods, full source. Each has `reference/` with its design record and reference art. |
| `mods/monkey-king/` | Monkey King (孙悟空): Ruyi Staff weapon line, hero skin, Cymbal Fiend, Tightband school, Cymbal Trial. [On the Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3843355059). |
| `mods/sandbox-bolt/` | Ember Bolt: the smallest script mod, with a hand-made two-map challenge. |
| `community/` | mods from other authors, one folder each, added by pull request. |
| `.claude/skills/` | skills for AI agents (Claude Code, Codex and others that read `SKILL.md`). |
| `docs/api-reference.en.md` | every sandbox function and hook (中文: `docs/api-reference.zh.md`). |
| `sdk/` | the API as `.sgd` stubs and JSON. |
| `schemas/` | JSON Schema for manifests (editor completion). |

## Make a mod with an AI agent

1. Clone this repository and open it in your agent (Claude Code reads `CLAUDE.md` and
   `.claude/skills/` automatically; other agents: point them at `AGENTS.md`).
2. Describe the mod you want. The agent starts from the `make-a-mod` skill: design first, then
   art, manifest, scripts and tests, using `gearsmith-mod-api`, `character-sprites`, `map-craft`,
   `pixel-style` and `outdoor-craft` as needed.
3. Copy the mod folder (without `reference/`) into the game's mods folder:
   `%APPDATA%\Godot\app_userdata\GEARSMITH\mods\` on Windows. In the game, open Mods from the
   title screen and press R to rescan. The demo cannot load mods.

## 用 AI 做模组

克隆本仓库，用 Claude Code 或其他读 `SKILL.md` 的 AI 打开，说出你想做的模组。AI 会按
`make-a-mod` 的顺序先写设计，再做图、清单、脚本和测试。把做好的模组文件夹（不含 `reference/`）
放进 `%APPDATA%\Godot\app_userdata\GEARSMITH\mods\`，在游戏标题页「模组」里按 R 重新扫描即可。
官方模组在 `mods/`，社区模组用 Pull Request 放进 `community/`。

## Licence

- Scripts, manifests, string tables, docs and skills: MIT (`LICENSE`).
- Art and audio under `mods/*/assets/` and `mods/*/reference/`: CC BY-NC 4.0
  (`LICENSE-ASSETS`). Use them in free mods for GEARSMITH with credit; do not sell them.
- Community mods carry their own licence in their folder.
