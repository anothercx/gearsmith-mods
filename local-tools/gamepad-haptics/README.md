# GEARSMITH 手柄反馈（本地工具）

这是给本机使用的 XInput 手柄反馈程序。它**不是 GEARSMITH mod**，不要放进 `mods/` 或 `community/`，也不能上传创意工坊。它不修改游戏文件、不注入游戏进程、不读取游戏内存；它只是和游戏同时运行，按照手柄输入给手柄马达发短震动。

## 图形界面配置

双击 `config.cmd`（或 `GamepadHapticsConfig.exe`）打开配置界面：

![配置界面](gui-preview.png)

- **LT 轻击 / 蓄力 / 松开**：调轻击强度与时长、蓄力延迟/渐强/起止强度、松开脉冲。
- **RT 单次**：调按下脉冲的强度、时长、次数和间隔。
- **A 闪避**：调闪避中震的强度和时长。
- **通用**：调游戏检测方式、识别关键字、XInput 槽位、扳机阈值、总强度倍率。

每一页顶部的“触发按键”也可以改，比如把某个档位换到其他物理按键。强度使用 0 到 100% 的滑块；时间单位是秒。

点“保存”（或按 Ctrl+S）后，关闭旧黑窗口，重新双击 `run.cmd` 才会生效。界面里的“试一下…”按钮使用当前界面中的数值，不要求先保存；如果 `run.cmd` 正在运行，测试可能与它的反馈同时争用马达状态。

## 它做什么

- 按下 LT（attack）：轻震一下。
- 按住 LT 超过 `attack.hold_delay`：震动逐渐加强；松开时再给一次释放震动。
- 按下 RT（skill）：震一下；长按不会继续叠加。
- 按下 A（dodge）：一次恒定的中震，不渐强；按住不叠加。
- 默认在 GEARSMITH 进程运行时响应；如果普通权限读不到进程信息，会按精确等于 `GEARSMITH` 的窗口标题识别。

## 它做不到

- 它不知道实际是否命中、是否暴击、是否受伤或击杀，只看手柄按键。
- 它和游戏自带的手柄震动共用 Windows 的同一套手柄马达状态，可能互相覆盖。如果觉得乱，可以在游戏里把震动调低或调到 0，只保留这边的反馈；也可以只关闭某个档位。
- 只能控制 XInput 可见的手柄。
- 不能上传到创意工坊，也不能当作 mod 发布。

如果一定要让震动由“真实命中 / 受伤 / 击杀”触发，就需要 mod API 提供震动接口，或者修改游戏文件；这两条都不在这个本地工具里。

## 快速开始

1. 双击 `test.cmd`，确认手柄按“轻击 → 蓄力 → 释放 → 技能单震 → 闪避”的顺序震动。测试不需要游戏运行。
2. 双击 `run.cmd`，保持黑窗口开着。
3. 启动 GEARSMITH。工具检测到进程后会显示 `GEARSMITH is running; feedback active.`。
4. 不用时在黑窗口按 Ctrl+C，或直接关闭窗口。
5. 如果震动卡住了，运行 `stop-vibration.cmd`，它会向手柄发一条“停止”命令。

要确认手柄所在的 XInput 槽位，可以在命令行运行：

```bat
GamepadHaptics.exe --list
```

本机 0 号槽目前检测到手柄。

## 配置

所有参数都在 `haptics.ini`。逐项说明、默认值和调参示例见 [CONFIG.md](CONFIG.md)。改完保存后需要重启 `run.cmd`。

默认绑定（可以在配置界面里改）：

- `LT`：`attack.*`，轻击、蓄力渐强、松开释放。
- `RT`：`skill.*`，按下震一下；长按不叠加。
- `A`：`dodge.*`，一次恒定的中震，不是渐强（菜单确认也会震）。

需要关闭 A 的菜单震动时，把 `dodge.enabled=0`；想先做桌面按键测试，把 `only_when_game_running=0` 和 `only_when_game_focused=0` 都设为 0。其余情况和每个数值的作用见 [CONFIG.md](CONFIG.md)。

## 命令行

```text
GamepadHaptics.exe [--config <path>]
GamepadHaptics.exe [--config <path>] --test
GamepadHaptics.exe [--config <path>] --stop
GamepadHaptics.exe --list
GamepadHaptics.exe --help
```

- 不带参数：和游戏一起运行。
- `--test`：按配置播放一遍测试震动，不需要游戏窗口。
- `--stop`：向配置的控制器发送“停止震动”。
- `--list`：显示 0 到 3 号 XInput 槽位是否连接。
- `--diagnose`：打印当前进程/窗口识别结果，检测不到游戏时用来排查。
- `--help`：显示用法。

## 文件

- `GamepadHaptics.exe`：已编译好的程序。
- `GamepadHapticsConfig.exe`：图形化配置程序。
- `config.cmd`：启动图形化配置的快捷方式。
- `run.cmd`：启动常驻反馈。
- `test.cmd`：播放测试序列。
- `stop-vibration.cmd`：强制停止震动。
- `haptics.ini`：参数配置。
- `CONFIG.md`：完整的中文配置说明。
- `GamepadHaptics.cs`：源代码。
- `GamepadHapticsConfig.cs`：图形化配置程序的源代码。
- `gui-preview.png`：配置界面截图。
- `build.cmd`：用 Windows 自带的 .NET Framework 编译器重新生成两个 exe。

## 重新编译

改完 `GamepadHaptics.cs` 或 `GamepadHapticsConfig.cs` 后，先关闭正在运行的 `run.cmd`，再运行：

```bat
build.cmd
```

不需要安装 .NET SDK、Python 或管理员权限。

## 检测不到游戏时

任务管理器里有时会把程序描述显示成 `Godot Engine`，这不等于进程名。工具会先用进程名精确匹配，再用窗口标题精确匹配 `game_process` 的值。

如果黑窗口仍停在 `Waiting for the GEARSMITH process...`：

1. 确认游戏窗口的标题正好是 `GEARSMITH`，且游戏正在运行。
2. 运行 `GamepadHaptics.exe --diagnose`，把输出里的窗口标题/进程信息发给我。
3. 或者先把 `only_when_game_running` 和 `only_when_game_focused` 都设为 0，让反馈始终生效。

## 限制说明

这个工具只在手柄输入层工作，因此它提供的“新反馈”是按键节奏反馈，不是战斗事件反馈。它没有把游戏的原生震动挖掉，也没有接管游戏的输入；所以它和游戏原有震动会同时存在，马达状态以双方最后一次写入为准。

它只适合本机自己使用。不要把它放到 mods 文件夹里冒充模组，也不要把 `reference/`（如果以后给仓库里的 mod 加了）和它混在一起。
