# `haptics.ini` 配置说明

这是本地手柄反馈工具的参数说明。所有手感都在 `haptics.ini` 里；改完保存后，关闭旧黑窗口，再重新双击 `run.cmd` 才会生效。想快速试手感可以双击 `test.cmd`。

配置里的注释行以 `#` 或 `;` 开头。数字用英文句点，例如 `0.35`，不要写成 `0,35`。配置文件不区分键名大小写。

## 图形界面

不想手动编辑这个文件时，双击 `config.cmd` 或 `GamepadHapticsConfig.exe`：

- `LT 轻击 / 蓄力 / 松开` 页：改轻击、蓄力延迟和渐强、松开脉冲。
- `RT 单次` 页：改按下脉冲的强度、时长、次数和间隔。
- `A 闪避` 页：改闪避中震的强度和时长。
- `通用` 页：改检测方式、识别关键字、XInput 槽位、扳机阈值、总强度倍率。

每页顶部的“触发按键”就是文件里的 `bind_attack`、`bind_skill`、`bind_dodge`。界面上显示的强度百分比对应文件里的 `0` 到 `1`。

点“保存”或按 Ctrl+S 会写回 `haptics.ini`，并保留原有注释和其他未知键；“重新读取”（F5）会丢弃还没保存的界面修改。界面不会自动重启 `run.cmd`，保存后仍然要关闭旧黑窗口再重新运行。

每页的“试一下…”按钮会使用界面里当前的数值，不需要先保存。它直接调用 XInput 测试，因此如果 `run.cmd` 正在运行，可能和它的反馈同时争用马达状态。

## 先认识两台马达

XInput 手柄有两个马达：

- `low`：左马达，低频、比较沉，适合表现重击。
- `high`：右马达，高频、比较脆，适合表现点击和轻震。

两者的值都在 `0` 到 `1` 之间，`0` 是关闭，`1` 是最大。`master_scale` 会再乘到所有档位上，用来整体调强或调弱。

时间参数的单位都是秒。

## 当前默认按键对应

| 配置档位 | 按键绑定 | 现在的效果 |
| --- | --- | --- |
| `attack.*` | `LT` | 按下轻震一下；按住超过延迟后开始蓄力渐强；松开再震一下 |
| `skill.*` | `RT` | 按下只震一下；长按不会继续增加脉冲 |
| `dodge.*` | `A` | 一次恒定的中震，不渐强；菜单里按 A 确认也会震 |

修改绑定用 `bind_attack`、`bind_skill`、`bind_dodge`。可用名称：`A`、`B`、`X`、`Y`、`LB`、`RB`、`LT`、`RT`、`Back`、`Start`、`LS`、`RS`、`DPadUp`、`DPadDown`、`DPadLeft`、`DPadRight`、`None`。设为 `None` 会关闭该档位。

## 通用设置

| 键 | 默认值 | 作用 |
| --- | --- | --- |
| `only_when_game_running` | `1` | 为 1 时只在 `GEARSMITH` 进程运行时响应 |
| `only_when_game_focused` | `0` | 为 1 时要求 `GEARSMITH` 窗口在前台；优先级高于 `only_when_game_running` |
| `game_process` | `GEARSMITH` | 识别关键字：匹配进程名，或精确等于该值的窗口标题；改名了才需要改这里 |
| `controller` | `0` | XInput 槽位，`0` 到 `3`；用 `GamepadHaptics.exe --list` 查看 |
| `trigger_threshold` | `30` | 扳机按下判定值，`1` 到 `254`；数值越小越容易触发 |
| `master_scale` | `1.0` | 所有震动强度的总倍率，`0` 到 `1` |

检测方式组合：

- 只在游戏运行时响应：`only_when_game_running=1`、`only_when_game_focused=0`。
- 只要窗口在前台就响应：`only_when_game_running=0`、`only_when_game_focused=1`。
- 不管游戏有没有开都响应（桌面试按键方便）：两个都设为 `0`。
- 如果进程一直检测不到，先用两个 `0`。工具也会用“窗口标题精确等于 `game_process`”作为后备识别；任务管理器里显示的 `Godot Engine` 通常是文件描述，不一定是进程名。

## LT：`attack.*`

这是轻击、蓄力、松开释放的档位。

| 键 | 默认值 | 作用 |
| --- | --- | --- |
| `attack.enabled` | `1` | 为 0 时关闭整个 LT 档位 |
| `attack.low` | `0.08` | 轻击的左马达强度 |
| `attack.high` | `0.35` | 轻击的右马达强度 |
| `attack.seconds` | `0.065` | 轻击持续时间 |
| `attack.hold_enabled` | `1` | 为 0 时关闭蓄力渐强，同时松开脉冲也不会触发 |
| `attack.hold_delay` | `0.30` | 按住 LT 多久后开始渐强 |
| `attack.hold_ramp_seconds` | `0.85` | 从这个强度爬到最高强度需要多久 |
| `attack.hold_low_start` | `0.06` | 蓄力开始时左马达强度 |
| `attack.hold_low_end` | `0.30` | 蓄力到顶时左马达强度 |
| `attack.hold_high_start` | `0.16` | 蓄力开始时右马达强度 |
| `attack.hold_high_end` | `0.65` | 蓄力到顶时右马达强度 |
| `attack.release_enabled` | `1` | 为 0 时关闭松开时的脉冲 |
| `attack.release_low` | `0.45` | 松开脉冲的左马达强度 |
| `attack.release_high` | `0.55` | 松开脉冲的右马达强度 |
| `attack.release_seconds` | `0.15` | 松开脉冲持续时间 |

行为：

- 一按下 LT，先执行 `attack.low/high/seconds` 的轻击。
- 按住达到 `attack.hold_delay` 后，强度从 `*_start` 按 `attack.hold_ramp_seconds` 渐强到 `*_end`；继续按住会保持在最大值。
- 只有在“已经进入蓄力”之后松开，才会触发 `attack.release_*`；短按不会触发松开脉冲。

## RT：`skill.*`

这是按下即震一下的档位；长按不会让震动持续或重复。

| 键 | 默认值 | 作用 |
| --- | --- | --- |
| `skill.enabled` | `1` | 为 0 时关闭 RT 档位 |
| `skill.low` | `0.55` | 按下时左马达强度 |
| `skill.high` | `0.45` | 按下时右马达强度 |
| `skill.seconds` | `0.09` | 每一下的持续时间 |
| `skill.pulses` | `1` | 一次按下发出几下脉冲 |
| `skill.gap` | `0.055` | 多下脉冲之间的间隔；`pulses=1` 时不起作用 |

这个档位没有按住逻辑：按住 RT 只会保留按下那一下已经排好的脉冲，不会因为你继续按住而产生更多震动。如果把 `skill.pulses` 改成 2 或更大，按下一次会按 `skill.seconds` 和 `skill.gap` 连发，但仍然与长按无关。

## A：`dodge.*`

这是 A 键的档位。按下时发出一次**恒定的中震**，不是逐渐增大；按住 A 不会继续增强或重复。

| 键 | 默认值 | 作用 |
| --- | --- | --- |
| `dodge.enabled` | `1` | 为 0 时关闭 A 档位（菜单确认也不会震） |
| `dodge.low` | `0.18` | 左马达强度 |
| `dodge.high` | `0.42` | 右马达强度 |
| `dodge.seconds` | `0.06` | 持续时间 |

A 同时也是菜单确认键，所以在菜单里按 A 也会触发。只想在战斗里保留 A 的反馈时，可以先按需要调整强度；如果觉得菜单里太吵，把 `dodge.enabled` 设为 `0`。A 没有蓄力或渐强逻辑，`dodge.seconds` 只决定这个中震持续多久。

## 常见调整示例

以下只是示例，按自己的手感改，不用全部照抄：

```ini
# 所有档位整体更强一点
master_scale=1.0

# LT 轻击再硬一点、再长一点
attack.low=0.12
attack.high=0.42
attack.seconds=0.075

# LT 蓄力更早开始、更快到顶
attack.hold_delay=0.20
attack.hold_ramp_seconds=0.60

# LT 松开更有力
attack.release_low=0.55
attack.release_high=0.65

# RT 单次震动更强或更弱
skill.low=0.45
skill.high=0.35
skill.seconds=0.07

# A 更强
dodge.low=0.35
dodge.high=0.65
dodge.seconds=0.08

# 只在游戏运行时生效
only_when_game_running=1
only_when_game_focused=0
```

如果改完太强或不舒服，先降低 `master_scale`，再单独调某个档位。`low` 和 `high` 可以分别调，不必同时增加。

## 改完怎么测

1. 保存 `haptics.ini`。
2. 关闭原来的黑窗口，重新双击 `run.cmd`。
3. 双击 `test.cmd` 可以不打开游戏就依次试：
   `LT 轻击 → LT 蓄力渐强 → LT 松开 → RT 单震 → A 闪避`。
   也可以在 `config.cmd` 的对应页点“试一下…”，它会使用界面当前的数值。
4. 然后进游戏按真实按键确认。如果物理按键反应不对，修改 `bind_attack`、`bind_skill`、`bind_dodge`。

`test.cmd` 是按档位顺序播放，不会读取按键，所以它适合验证震动强度，不适合验证按键绑定。

## 排查

- 黑窗口一直停在 `Waiting for the GEARSMITH process...`：进程名没匹配上。把 `only_when_game_running` 和 `only_when_game_focused` 都设为 0，或者核对 `game_process`。
- 可以先运行 `GamepadHaptics.exe --diagnose`，它会输出当前检测结果、前台窗口和匹配到的进程/窗口信息，方便确认实际进程名和窗口标题。
- 黑窗口显示 `feedback active` 但按键没反应：先在桌面上把两个检测开关设为 0 再按；如果仍不震，检查 `bind_*` 是否写错，并用 `GamepadHaptics.exe --list` 确认槽位。
- 震动卡住：运行 `stop-vibration.cmd`，或关闭工具窗口。
- 和游戏原生震动打架：游戏内震动和本工具共用马达状态。可以降低或关掉游戏内震动，只保留这里的反馈。

## 完整默认值速查

```ini
only_when_game_running=1
only_when_game_focused=0
game_process=GEARSMITH
controller=0
trigger_threshold=30
master_scale=1.0

bind_attack=LT
attack.enabled=1
attack.low=0.08
attack.high=0.35
attack.seconds=0.065
attack.hold_enabled=1
attack.hold_delay=0.30
attack.hold_ramp_seconds=0.85
attack.hold_low_start=0.06
attack.hold_low_end=0.30
attack.hold_high_start=0.16
attack.hold_high_end=0.65
attack.release_enabled=1
attack.release_low=0.45
attack.release_high=0.55
attack.release_seconds=0.15

bind_skill=RT
skill.enabled=1
skill.low=0.55
skill.high=0.45
skill.seconds=0.09
skill.pulses=1
skill.gap=0.055

bind_dodge=A
dodge.enabled=1
dodge.low=0.18
dodge.high=0.42
dodge.seconds=0.06
```

`haptics.ini` 当前的 `only_when_game_running` / `only_when_game_focused` 也可以按自己的使用习惯设置，不必和这里的默认值完全一致。
