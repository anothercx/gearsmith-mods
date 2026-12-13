# 余火法弹 / Ember Bolt

复制本目录到游戏的模组目录，启用「余火法弹」并选「余火试射」。拿到余火法杖后长按攻击，松手发射。满蓄多穿透一个目标。其余招式沿用通用行为。

Copy this folder into the game's mods directory, enable Ember Bolt, and select Ember Practice. Hold attack to charge, then release to fire. A fully charged bolt pierces one extra target. Other attacks use the generic behavior.

- `scripts/ember_bolt.sgd` 实现 `mod_init` 和 `release`，颜色用命名常量，弹道交给 `api.launch_bolt`。
- `gearsmith_mod.json` 用 `weapon_lines` 接入脚本和继承装备，用 `rooms` 和 `challenges[].maps` 串起两张自制地图。改墙、入口、出口和刷怪点后可直接无头校验。第二层的 `components` 放了木箱、油桶、水桶和能开出近路的碎砖，其中一个木箱使用包内 PNG。

[API reference (English)](../../docs/api-reference.en.md) · [中文 API](../../docs/api-reference.zh.md)
