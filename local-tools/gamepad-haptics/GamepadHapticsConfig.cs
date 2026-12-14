using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace GearsmithHapticsConfig
{
    internal static class Native
    {
        [StructLayout(LayoutKind.Sequential)]
        internal struct XINPUT_GAMEPAD
        {
            public ushort wButtons;
            public byte bLeftTrigger;
            public byte bRightTrigger;
            public short sThumbLX;
            public short sThumbLY;
            public short sThumbRX;
            public short sThumbRY;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct XINPUT_STATE
        {
            public uint dwPacketNumber;
            public XINPUT_GAMEPAD Gamepad;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct XINPUT_VIBRATION
        {
            public ushort wLeftMotorSpeed;
            public ushort wRightMotorSpeed;
        }

        [DllImport("xinput1_4.dll")]
        internal static extern uint XInputGetState(uint userIndex, out XINPUT_STATE state);

        [DllImport("xinput1_4.dll")]
        internal static extern uint XInputSetState(uint userIndex, ref XINPUT_VIBRATION vibration);

        [DllImport("user32.dll")]
        internal static extern bool SetProcessDPIAware();
    }

    internal sealed class IniFile
    {
        private readonly string _path;
        private readonly List<string> _lines = new List<string>();
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public IniFile(string path)
        {
            _path = path;
            Reload();
        }

        public void Reload()
        {
            _lines.Clear();
            _values.Clear();
            if (!File.Exists(_path))
                return;
            string[] lines = File.ReadAllLines(_path, Encoding.UTF8);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                _lines.Add(line);
                string trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith("#") || trimmed.StartsWith(";"))
                    continue;
                int equal = trimmed.IndexOf('=');
                if (equal <= 0)
                    continue;
                string key = trimmed.Substring(0, equal).Trim();
                string value = trimmed.Substring(equal + 1).Trim();
                _values[key] = value;
            }
        }

        public string GetString(string key, string fallback)
        {
            string value;
            if (_values.TryGetValue(key, out value))
                return value;
            return fallback;
        }

        public double GetDouble(string key, double fallback)
        {
            string text = GetString(key, null);
            if (text == null)
                return fallback;
            double value;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return value;
            return fallback;
        }

        public int GetInt(string key, int fallback)
        {
            string text = GetString(key, null);
            if (text == null)
                return fallback;
            int value;
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return value;
            return fallback;
        }

        public bool GetBool(string key, bool fallback)
        {
            string text = GetString(key, null);
            if (text == null)
                return fallback;
            string value = text.Trim().ToLowerInvariant();
            if (value == "1" || value == "true" || value == "yes" || value == "on")
                return true;
            if (value == "0" || value == "false" || value == "no" || value == "off")
                return false;
            return fallback;
        }

        public void Set(string key, string value)
        {
            _values[key] = value;
        }

        public void SetDouble(string key, double value)
        {
            _values[key] = value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        public void SetInt(string key, int value)
        {
            _values[key] = value.ToString(CultureInfo.InvariantCulture);
        }

        public void SetBool(string key, bool value)
        {
            _values[key] = value ? "1" : "0";
        }

        public void Save()
        {
            HashSet<string> written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> output = new List<string>();
            for (int i = 0; i < _lines.Count; i++)
            {
                string line = _lines[i];
                string trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith("#") || trimmed.StartsWith(";"))
                {
                    output.Add(line);
                    continue;
                }
                int equal = trimmed.IndexOf('=');
                if (equal <= 0)
                {
                    output.Add(line);
                    continue;
                }
                string key = trimmed.Substring(0, equal).Trim();
                string value;
                if (_values.TryGetValue(key, out value))
                {
                    output.Add(key + "=" + value);
                    written.Add(key);
                }
                else
                {
                    output.Add(line);
                }
            }

            bool headerAdded = false;
            foreach (KeyValuePair<string, string> pair in _values)
            {
                if (written.Contains(pair.Key))
                    continue;
                if (!headerAdded)
                {
                    output.Add("");
                    output.Add("# Added by the GUI configurator");
                    headerAdded = true;
                }
                output.Add(pair.Key + "=" + pair.Value);
            }

            File.WriteAllLines(_path, output.ToArray(), new UTF8Encoding(false));
            Reload();
        }
    }

    internal sealed class ConfigForm : Form
    {
        private static readonly string[] BindingNames = new string[]
        {
            "A", "B", "X", "Y", "LB", "RB", "LT", "RT", "Back", "Start",
            "LS", "RS", "DPadUp", "DPadDown", "DPadLeft", "DPadRight", "None"
        };

        private readonly IniFile _ini;
        private readonly string _configPath;
        private readonly List<Button> _testButtons = new List<Button>();
        private volatile bool _closing;
        private int _testBusy;

        private Label _statusLabel;

        private CheckBox _attackEnabled;
        private ComboBox _attackBind;
        private TrackBar _attackLow;
        private TrackBar _attackHigh;
        private NumericUpDown _attackSeconds;
        private CheckBox _attackHoldEnabled;
        private NumericUpDown _attackHoldDelay;
        private NumericUpDown _attackHoldRampSeconds;
        private TrackBar _attackHoldLowStart;
        private TrackBar _attackHoldLowEnd;
        private TrackBar _attackHoldHighStart;
        private TrackBar _attackHoldHighEnd;
        private CheckBox _attackReleaseEnabled;
        private TrackBar _attackReleaseLow;
        private TrackBar _attackReleaseHigh;
        private NumericUpDown _attackReleaseSeconds;

        private CheckBox _skillEnabled;
        private ComboBox _skillBind;
        private TrackBar _skillLow;
        private TrackBar _skillHigh;
        private NumericUpDown _skillSeconds;
        private NumericUpDown _skillPulses;
        private NumericUpDown _skillGap;

        private CheckBox _dodgeEnabled;
        private ComboBox _dodgeBind;
        private TrackBar _dodgeLow;
        private TrackBar _dodgeHigh;
        private NumericUpDown _dodgeSeconds;

        private CheckBox _onlyRunning;
        private CheckBox _onlyFocused;
        private TextBox _gameProcess;
        private NumericUpDown _controller;
        private NumericUpDown _triggerThreshold;
        private TrackBar _masterScale;

        public ConfigForm(string configPath)
        {
            _configPath = configPath;
            _ini = new IniFile(configPath);

            Text = "GEARSMITH 手柄震动配置";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Microsoft YaHei UI", 9F);
            ClientSize = new Size(900, 760);
            MinimumSize = new Size(760, 620);
            KeyPreview = true;

            KeyDown += OnKeyDown;
            FormClosing += OnFormClosing;

            BuildUi();
            LoadFromIni();
        }

        private void BuildUi()
        {
            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.TabPages.Add(BuildLtPage());
            tabs.TabPages.Add(BuildRtPage());
            tabs.TabPages.Add(BuildAPage());
            tabs.TabPages.Add(BuildGeneralPage());

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Controls.Add(tabs, 0, 0);
            root.Controls.Add(BuildBottomBar(), 0, 1);

            Controls.Add(root);
        }

        private TabPage BuildLtPage()
        {
            TabPage page = NewPage("LT 轻击 / 蓄力 / 松开");
            TableLayoutPanel layout = NewPageLayout(page);

            TableLayoutPanel keyRows = NewRows();
            _attackEnabled = AddCheckRow(keyRows, 0, "启用这个档位", true);
            _attackBind = AddBindingRow(keyRows, 1, "触发按键", "LT");
            AddGroup(layout, "按键与启用", keyRows);

            TableLayoutPanel tapRows = NewRows();
            _attackLow = AddIntensityRow(tapRows, 0, "左马达 low", 0.08);
            _attackHigh = AddIntensityRow(tapRows, 1, "右马达 high", 0.35);
            _attackSeconds = AddSecondsRow(tapRows, 2, "持续时间", 0.065, 0.005, 2.0, 0.01);
            AddGroup(layout, "轻击（按下 LT）", tapRows);

            TableLayoutPanel holdRows = NewRows();
            _attackHoldEnabled = AddCheckRow(holdRows, 0, "启用蓄力渐强", true);
            _attackHoldDelay = AddSecondsRow(holdRows, 1, "开始渐强前的延迟", 0.30, 0.05, 2.0, 0.01);
            _attackHoldRampSeconds = AddSecondsRow(holdRows, 2, "渐强到顶的时间", 0.85, 0.05, 5.0, 0.01);
            _attackHoldLowStart = AddIntensityRow(holdRows, 3, "蓄力开始 左马达 low", 0.06);
            _attackHoldLowEnd = AddIntensityRow(holdRows, 4, "蓄力到顶 左马达 low", 0.30);
            _attackHoldHighStart = AddIntensityRow(holdRows, 5, "蓄力开始 右马达 high", 0.16);
            _attackHoldHighEnd = AddIntensityRow(holdRows, 6, "蓄力到顶 右马达 high", 0.65);
            AddGroup(layout, "蓄力（按住 LT）", holdRows);

            TableLayoutPanel releaseRows = NewRows();
            _attackReleaseEnabled = AddCheckRow(releaseRows, 0, "启用松开脉冲", true);
            _attackReleaseLow = AddIntensityRow(releaseRows, 1, "左马达 low", 0.45);
            _attackReleaseHigh = AddIntensityRow(releaseRows, 2, "右马达 high", 0.55);
            _attackReleaseSeconds = AddSecondsRow(releaseRows, 3, "持续时间", 0.15, 0.005, 2.0, 0.01);
            AddGroup(layout, "松开（释放 LT）", releaseRows);

            AddTestButton(layout, "试一下 LT（轻击 → 蓄力 → 松开）", OnTestLtClick);
            AddNote(layout, "A 的震动由“A 闪避”页单独控制。这里三个阶段的时长和强度都可以分别调整。");
            return page;
        }

        private TabPage BuildRtPage()
        {
            TabPage page = NewPage("RT 单次");
            TableLayoutPanel layout = NewPageLayout(page);

            TableLayoutPanel keyRows = NewRows();
            _skillEnabled = AddCheckRow(keyRows, 0, "启用这个档位", true);
            _skillBind = AddBindingRow(keyRows, 1, "触发按键", "RT");
            AddGroup(layout, "按键与启用", keyRows);

            TableLayoutPanel rows = NewRows();
            _skillLow = AddIntensityRow(rows, 0, "左马达 low", 0.55);
            _skillHigh = AddIntensityRow(rows, 1, "右马达 high", 0.45);
            _skillSeconds = AddSecondsRow(rows, 2, "每下持续时间", 0.09, 0.005, 2.0, 0.01);
            _skillPulses = AddIntegerRow(rows, 3, "一次按下发出几下", 1, 1, 6, 1, "下");
            _skillGap = AddSecondsRow(rows, 4, "多下之间的间隔", 0.055, 0.0, 2.0, 0.01);
            AddGroup(layout, "按下震动", rows);

            AddNote(layout, "长按 RT 不会持续增加震动。这里只在按下瞬间按设定次数发出脉冲；把次数改成 2 以上会连发。");
            AddTestButton(layout, "试一下 RT（按设定次数）", OnTestRtClick);
            return page;
        }

        private TabPage BuildAPage()
        {
            TabPage page = NewPage("A 闪避");
            TableLayoutPanel layout = NewPageLayout(page);

            TableLayoutPanel keyRows = NewRows();
            _dodgeEnabled = AddCheckRow(keyRows, 0, "启用这个档位", true);
            _dodgeBind = AddBindingRow(keyRows, 1, "触发按键", "A");
            AddGroup(layout, "按键与启用", keyRows);

            TableLayoutPanel rows = NewRows();
            _dodgeLow = AddIntensityRow(rows, 0, "左马达 low", 0.18);
            _dodgeHigh = AddIntensityRow(rows, 1, "右马达 high", 0.42);
            _dodgeSeconds = AddSecondsRow(rows, 2, "持续时间", 0.06, 0.005, 2.0, 0.01);
            AddGroup(layout, "闪避震动", rows);

            AddNote(layout, "A 是一次恒定的中震，不渐强；按住 A 不会加大或重复。A 也是菜单确认键。");
            AddTestButton(layout, "试一下 A（一次中震）", OnTestAClick);
            return page;
        }

        private TabPage BuildGeneralPage()
        {
            TabPage page = NewPage("通用");
            TableLayoutPanel layout = NewPageLayout(page);

            TableLayoutPanel gateRows = NewRows();
            _onlyRunning = AddCheckRow(gateRows, 0, "只在游戏进程运行时响应", true);
            _onlyFocused = AddCheckRow(gateRows, 1, "改为要求游戏窗口在前台", false);
            _gameProcess = AddTextRow(gateRows, 2, "识别关键字", "GEARSMITH");
            AddGroup(layout, "游戏检测", gateRows);
            AddNote(layout, "识别关键字会匹配进程名，或精确等于它的窗口标题。任务管理器里的 Godot Engine 通常是文件描述，不一定等于进程名。");

            TableLayoutPanel padRows = NewRows();
            _controller = AddIntegerRow(padRows, 0, "XInput 槽位", 0, 0, 3, 1, "");
            _triggerThreshold = AddIntegerRow(padRows, 1, "扳机按下阈值", 30, 1, 254, 1, "");
            AddGroup(layout, "手柄", padRows);

            TableLayoutPanel scaleRows = NewRows();
            _masterScale = AddIntensityRow(scaleRows, 0, "总强度倍率", 1.0);
            AddGroup(layout, "总强度", scaleRows);

            return page;
        }

        private TableLayoutPanel BuildBottomBar()
        {
            TableLayoutPanel bar = new TableLayoutPanel();
            bar.Dock = DockStyle.Fill;
            bar.AutoSize = true;
            bar.ColumnCount = 2;
            bar.RowCount = 1;
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            _statusLabel = new Label();
            _statusLabel.Text = "改完点“保存”；要重启 run.cmd 才会读取新配置。";
            _statusLabel.AutoSize = true;
            _statusLabel.Anchor = AnchorStyles.Left;
            _statusLabel.ForeColor = Color.DimGray;
            bar.Controls.Add(_statusLabel, 0, 0);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.AutoSize = true;
            buttons.FlowDirection = FlowDirection.LeftToRight;
            buttons.WrapContents = false;

            Button save = NewButton("保存(&S)");
            save.Click += delegate { SaveToFile(); };
            Button reload = NewButton("重新读取(&R)");
            reload.Click += delegate { ReloadFromFile(); };
            Button close = NewButton("关闭(&C)");
            close.Click += delegate { Close(); };
            buttons.Controls.Add(save);
            buttons.Controls.Add(reload);
            buttons.Controls.Add(close);
            bar.Controls.Add(buttons, 1, 0);

            return bar;
        }

        private void LoadFromIni()
        {
            _attackEnabled.Checked = _ini.GetBool("attack.enabled", true);
            SelectBinding(_attackBind, _ini.GetString("bind_attack", "LT"));
            _attackLow.Value = ToPercent(_ini.GetDouble("attack.low", 0.08));
            _attackHigh.Value = ToPercent(_ini.GetDouble("attack.high", 0.35));
            SetNumeric(_attackSeconds, _ini.GetDouble("attack.seconds", 0.065));
            _attackHoldEnabled.Checked = _ini.GetBool("attack.hold_enabled", true);
            SetNumeric(_attackHoldDelay, _ini.GetDouble("attack.hold_delay", 0.30));
            SetNumeric(_attackHoldRampSeconds, _ini.GetDouble("attack.hold_ramp_seconds", 0.85));
            _attackHoldLowStart.Value = ToPercent(_ini.GetDouble("attack.hold_low_start", 0.06));
            _attackHoldLowEnd.Value = ToPercent(_ini.GetDouble("attack.hold_low_end", 0.30));
            _attackHoldHighStart.Value = ToPercent(_ini.GetDouble("attack.hold_high_start", 0.16));
            _attackHoldHighEnd.Value = ToPercent(_ini.GetDouble("attack.hold_high_end", 0.65));
            _attackReleaseEnabled.Checked = _ini.GetBool("attack.release_enabled", true);
            _attackReleaseLow.Value = ToPercent(_ini.GetDouble("attack.release_low", 0.45));
            _attackReleaseHigh.Value = ToPercent(_ini.GetDouble("attack.release_high", 0.55));
            SetNumeric(_attackReleaseSeconds, _ini.GetDouble("attack.release_seconds", 0.15));

            _skillEnabled.Checked = _ini.GetBool("skill.enabled", true);
            SelectBinding(_skillBind, _ini.GetString("bind_skill", "RT"));
            _skillLow.Value = ToPercent(_ini.GetDouble("skill.low", 0.55));
            _skillHigh.Value = ToPercent(_ini.GetDouble("skill.high", 0.45));
            SetNumeric(_skillSeconds, _ini.GetDouble("skill.seconds", 0.09));
            SetNumeric(_skillPulses, _ini.GetDouble("skill.pulses", 1));
            SetNumeric(_skillGap, _ini.GetDouble("skill.gap", 0.055));

            _dodgeEnabled.Checked = _ini.GetBool("dodge.enabled", true);
            SelectBinding(_dodgeBind, _ini.GetString("bind_dodge", "A"));
            _dodgeLow.Value = ToPercent(_ini.GetDouble("dodge.low", 0.18));
            _dodgeHigh.Value = ToPercent(_ini.GetDouble("dodge.high", 0.42));
            SetNumeric(_dodgeSeconds, _ini.GetDouble("dodge.seconds", 0.06));

            _onlyRunning.Checked = _ini.GetBool("only_when_game_running", true);
            _onlyFocused.Checked = _ini.GetBool("only_when_game_focused", false);
            string process = _ini.GetString("game_process", "GEARSMITH");
            _gameProcess.Text = process;
            SetNumeric(_controller, _ini.GetDouble("controller", 0));
            SetNumeric(_triggerThreshold, _ini.GetDouble("trigger_threshold", 30));
            _masterScale.Value = ToPercent(_ini.GetDouble("master_scale", 1.0));
        }

        private void SaveToFile()
        {
            try
            {
                ApplyControlsToIni();
                _ini.Save();
                _statusLabel.Text = "已保存。重启 run.cmd 后生效。";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "保存失败：" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReloadFromFile()
        {
            try
            {
                _ini.Reload();
                LoadFromIni();
                _statusLabel.Text = "已重新读取 haptics.ini。";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "读取失败：" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyControlsToIni()
        {
            _ini.SetBool("only_when_game_running", _onlyRunning.Checked);
            _ini.SetBool("only_when_game_focused", _onlyFocused.Checked);
            string process = _gameProcess.Text.Trim();
            if (process.Length == 0)
                process = "GEARSMITH";
            _ini.Set("game_process", process);
            _ini.SetInt("controller", (int)_controller.Value);
            _ini.SetInt("trigger_threshold", (int)_triggerThreshold.Value);
            _ini.SetDouble("master_scale", _masterScale.Value / 100.0);

            _ini.Set("bind_attack", SelectedBinding(_attackBind));
            _ini.SetBool("attack.enabled", _attackEnabled.Checked);
            _ini.SetDouble("attack.low", _attackLow.Value / 100.0);
            _ini.SetDouble("attack.high", _attackHigh.Value / 100.0);
            _ini.SetDouble("attack.seconds", (double)_attackSeconds.Value);
            _ini.SetBool("attack.hold_enabled", _attackHoldEnabled.Checked);
            _ini.SetDouble("attack.hold_delay", (double)_attackHoldDelay.Value);
            _ini.SetDouble("attack.hold_ramp_seconds", (double)_attackHoldRampSeconds.Value);
            _ini.SetDouble("attack.hold_low_start", _attackHoldLowStart.Value / 100.0);
            _ini.SetDouble("attack.hold_low_end", _attackHoldLowEnd.Value / 100.0);
            _ini.SetDouble("attack.hold_high_start", _attackHoldHighStart.Value / 100.0);
            _ini.SetDouble("attack.hold_high_end", _attackHoldHighEnd.Value / 100.0);
            _ini.SetBool("attack.release_enabled", _attackReleaseEnabled.Checked);
            _ini.SetDouble("attack.release_low", _attackReleaseLow.Value / 100.0);
            _ini.SetDouble("attack.release_high", _attackReleaseHigh.Value / 100.0);
            _ini.SetDouble("attack.release_seconds", (double)_attackReleaseSeconds.Value);

            _ini.Set("bind_skill", SelectedBinding(_skillBind));
            _ini.SetBool("skill.enabled", _skillEnabled.Checked);
            _ini.SetDouble("skill.low", _skillLow.Value / 100.0);
            _ini.SetDouble("skill.high", _skillHigh.Value / 100.0);
            _ini.SetDouble("skill.seconds", (double)_skillSeconds.Value);
            _ini.SetInt("skill.pulses", (int)_skillPulses.Value);
            _ini.SetDouble("skill.gap", (double)_skillGap.Value);

            _ini.Set("bind_dodge", SelectedBinding(_dodgeBind));
            _ini.SetBool("dodge.enabled", _dodgeEnabled.Checked);
            _ini.SetDouble("dodge.low", _dodgeLow.Value / 100.0);
            _ini.SetDouble("dodge.high", _dodgeHigh.Value / 100.0);
            _ini.SetDouble("dodge.seconds", (double)_dodgeSeconds.Value);
        }

        private void OnTestLtClick(object sender, EventArgs e)
        {
            int slot = (int)_controller.Value;
            if (!CheckController(slot))
                return;
            double scale = _masterScale.Value / 100.0;
            double tapLow = _attackLow.Value / 100.0;
            double tapHigh = _attackHigh.Value / 100.0;
            double tapSeconds = (double)_attackSeconds.Value;
            bool holdEnabled = _attackHoldEnabled.Checked;
            double holdDelay = (double)_attackHoldDelay.Value;
            double holdRampSeconds = (double)_attackHoldRampSeconds.Value;
            double holdLowStart = _attackHoldLowStart.Value / 100.0;
            double holdLowEnd = _attackHoldLowEnd.Value / 100.0;
            double holdHighStart = _attackHoldHighStart.Value / 100.0;
            double holdHighEnd = _attackHoldHighEnd.Value / 100.0;
            bool releaseEnabled = _attackReleaseEnabled.Checked;
            double releaseLow = _attackReleaseLow.Value / 100.0;
            double releaseHigh = _attackReleaseHigh.Value / 100.0;
            double releaseSeconds = (double)_attackReleaseSeconds.Value;

            BeginTest(slot, delegate
            {
                Stopwatch press = Stopwatch.StartNew();
                PlayPulse(slot, tapLow, tapHigh, tapSeconds, scale);
                if (holdEnabled)
                {
                    double remaining = holdDelay - press.Elapsed.TotalSeconds;
                    if (remaining > 0.0)
                        WaitFor(remaining);
                    Stopwatch ramp = Stopwatch.StartNew();
                    while (!_closing && ramp.Elapsed.TotalSeconds < holdRampSeconds)
                    {
                        double t = ramp.Elapsed.TotalSeconds / holdRampSeconds;
                        if (t > 1.0)
                            t = 1.0;
                        double low = holdLowStart + (holdLowEnd - holdLowStart) * t;
                        double high = holdHighStart + (holdHighEnd - holdHighStart) * t;
                        SendMotors((uint)slot, low * scale, high * scale);
                        Thread.Sleep(8);
                    }
                    SendMotors((uint)slot, 0.0, 0.0);
                    if (releaseEnabled)
                        PlayPulse(slot, releaseLow, releaseHigh, releaseSeconds, scale);
                }
            });
        }

        private void OnTestRtClick(object sender, EventArgs e)
        {
            int slot = (int)_controller.Value;
            if (!CheckController(slot))
                return;
            double scale = _masterScale.Value / 100.0;
            double low = _skillLow.Value / 100.0;
            double high = _skillHigh.Value / 100.0;
            double seconds = (double)_skillSeconds.Value;
            int pulses = (int)_skillPulses.Value;
            double gap = (double)_skillGap.Value;

            BeginTest(slot, delegate
            {
                for (int i = 0; i < pulses && !_closing; i++)
                {
                    PlayPulse(slot, low, high, seconds, scale);
                    if (i + 1 < pulses)
                        WaitFor(gap);
                }
            });
        }

        private void OnTestAClick(object sender, EventArgs e)
        {
            int slot = (int)_controller.Value;
            if (!CheckController(slot))
                return;
            double scale = _masterScale.Value / 100.0;
            double low = _dodgeLow.Value / 100.0;
            double high = _dodgeHigh.Value / 100.0;
            double seconds = (double)_dodgeSeconds.Value;

            BeginTest(slot, delegate
            {
                PlayPulse(slot, low, high, seconds, scale);
            });
        }

        private bool BeginTest(int slot, Action action)
        {
            if (Interlocked.CompareExchange(ref _testBusy, 1, 0) != 0)
            {
                MessageBox.Show(this, "正在测试震动，请等当前测试结束。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            SetTestButtonsEnabled(false);
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    if (!_closing)
                        action();
                }
                catch
                {
                }
                finally
                {
                    SendMotors((uint)slot, 0.0, 0.0);
                    bool scheduled = false;
                    if (!_closing)
                    {
                        try
                        {
                            BeginInvoke(new Action(delegate
                            {
                                Interlocked.Exchange(ref _testBusy, 0);
                                SetTestButtonsEnabled(true);
                            }));
                            scheduled = true;
                        }
                        catch
                        {
                        }
                    }
                    if (!scheduled)
                        Interlocked.Exchange(ref _testBusy, 0);
                }
            });
            return true;
        }

        private bool CheckController(int slot)
        {
            Native.XINPUT_STATE state;
            if (Native.XInputGetState((uint)slot, out state) != 0)
            {
                MessageBox.Show(this, "XInput 槽位 " + slot + " 上没有连接手柄。", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void PlayPulse(int slot, double low, double high, double seconds, double scale)
        {
            if (_closing)
                return;
            SendMotors((uint)slot, low * scale, high * scale);
            WaitFor(seconds);
            SendMotors((uint)slot, 0.0, 0.0);
        }

        private bool WaitFor(double seconds)
        {
            if (_closing)
                return false;
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (!_closing && stopwatch.Elapsed.TotalSeconds < seconds)
                Thread.Sleep(10);
            return !_closing;
        }

        private void SetTestButtonsEnabled(bool enabled)
        {
            for (int i = 0; i < _testButtons.Count; i++)
                _testButtons[i].Enabled = enabled;
        }

        private static void SendMotors(uint slot, double low, double high)
        {
            double safeLow = Clamp(low, 0.0, 1.0);
            double safeHigh = Clamp(high, 0.0, 1.0);
            Native.XINPUT_VIBRATION vibration = new Native.XINPUT_VIBRATION();
            vibration.wLeftMotorSpeed = (ushort)Math.Round(safeLow * 65535.0);
            vibration.wRightMotorSpeed = (ushort)Math.Round(safeHigh * 65535.0);
            Native.XInputSetState(slot, ref vibration);
        }

        private static double Clamp(double value, double min, double max)
        {
            if (value < min)
                return min;
            if (value > max)
                return max;
            return value;
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                SaveToFile();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                ReloadFromFile();
                e.Handled = true;
            }
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (Interlocked.CompareExchange(ref _testBusy, 0, 0) != 0)
            {
                e.Cancel = true;
                MessageBox.Show(this, "正在测试震动，等测试结束后再关闭。", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _closing = true;
            SendMotors((uint)_controller.Value, 0.0, 0.0);
        }

        private static TabPage NewPage(string title)
        {
            TabPage page = new TabPage(title);
            page.AutoScroll = true;
            page.Padding = new Padding(6);
            return page;
        }

        private static TableLayoutPanel NewPageLayout(TabPage page)
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.AutoSize = true;
            layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.Dock = DockStyle.Top;
            layout.ColumnCount = 1;
            layout.Padding = new Padding(4);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            page.Controls.Add(layout);
            return layout;
        }

        private static TableLayoutPanel NewRows()
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.AutoSize = true;
            table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            table.Dock = DockStyle.Fill;
            table.ColumnCount = 3;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            return table;
        }

        private static void PrepareRow(TableLayoutPanel table, int row)
        {
            while (table.RowStyles.Count <= row)
                table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            if (table.RowCount <= row)
                table.RowCount = row + 1;
        }

        private static void AddPageControl(TableLayoutPanel layout, Control control)
        {
            int row = layout.RowCount;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowCount = row + 1;
            layout.Controls.Add(control, 0, row);
        }

        private static void AddGroup(TableLayoutPanel page, string title, TableLayoutPanel rows)
        {
            GroupBox group = new GroupBox();
            group.Text = title;
            group.AutoSize = true;
            group.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            group.Dock = DockStyle.Fill;
            group.Padding = new Padding(8, 6, 8, 8);
            group.Margin = new Padding(4, 4, 4, 8);
            group.Controls.Add(rows);
            AddPageControl(page, group);
        }

        private static Label NewLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Anchor = AnchorStyles.Left;
            return label;
        }

        private static TrackBar AddIntensityRow(TableLayoutPanel table, int row, string caption, double initial)
        {
            PrepareRow(table, row);
            Label label = NewLabel(caption);
            TrackBar bar = new TrackBar();
            bar.Minimum = 0;
            bar.Maximum = 100;
            bar.SmallChange = 1;
            bar.LargeChange = 10;
            bar.TickFrequency = 10;
            bar.AutoSize = false;
            bar.Height = 28;
            bar.Dock = DockStyle.Fill;
            bar.Value = ToPercent(initial);
            Label value = NewLabel(bar.Value + "%");
            value.MinimumSize = new Size(42, 0);
            bar.ValueChanged += delegate { value.Text = bar.Value + "%"; };

            table.Controls.Add(label, 0, row);
            table.Controls.Add(bar, 1, row);
            table.Controls.Add(value, 2, row);
            return bar;
        }

        private static NumericUpDown AddSecondsRow(TableLayoutPanel table, int row, string caption, double initial, double min, double max, double increment)
        {
            PrepareRow(table, row);
            Label label = NewLabel(caption);
            NumericUpDown number = NewNumeric(initial, min, max, increment, 3);
            Label unit = NewLabel("秒");
            table.Controls.Add(label, 0, row);
            table.Controls.Add(number, 1, row);
            table.Controls.Add(unit, 2, row);
            return number;
        }

        private static NumericUpDown AddIntegerRow(TableLayoutPanel table, int row, string caption, int initial, int min, int max, int increment, string unitText)
        {
            PrepareRow(table, row);
            Label label = NewLabel(caption);
            NumericUpDown number = NewNumeric(initial, min, max, increment, 0);
            Label unit = NewLabel(unitText);
            table.Controls.Add(label, 0, row);
            table.Controls.Add(number, 1, row);
            table.Controls.Add(unit, 2, row);
            return number;
        }

        private static NumericUpDown NewNumeric(double value, double min, double max, double increment, int decimals)
        {
            NumericUpDown number = new NumericUpDown();
            number.Minimum = (decimal)min;
            number.Maximum = (decimal)max;
            number.Increment = (decimal)increment;
            number.DecimalPlaces = decimals;
            number.Width = 90;
            number.Anchor = AnchorStyles.Left;
            SetNumeric(number, value);
            return number;
        }

        private static void SetNumeric(NumericUpDown number, double value)
        {
            decimal safe = (decimal)value;
            if (safe < number.Minimum)
                safe = number.Minimum;
            if (safe > number.Maximum)
                safe = number.Maximum;
            number.Value = safe;
        }

        private static CheckBox AddCheckRow(TableLayoutPanel table, int row, string text, bool value)
        {
            PrepareRow(table, row);
            CheckBox check = new CheckBox();
            check.Text = text;
            check.Checked = value;
            check.AutoSize = true;
            table.Controls.Add(check, 0, row);
            table.SetColumnSpan(check, 3);
            return check;
        }

        private static ComboBox AddBindingRow(TableLayoutPanel table, int row, string caption, string initial)
        {
            PrepareRow(table, row);
            Label label = NewLabel(caption);
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Width = 160;
            combo.Anchor = AnchorStyles.Left;
            for (int i = 0; i < BindingNames.Length; i++)
                combo.Items.Add(BindingNames[i]);
            SelectBinding(combo, initial);
            table.Controls.Add(label, 0, row);
            table.Controls.Add(combo, 1, row);
            table.SetColumnSpan(combo, 2);
            return combo;
        }

        private static TextBox AddTextRow(TableLayoutPanel table, int row, string caption, string value)
        {
            PrepareRow(table, row);
            Label label = NewLabel(caption);
            TextBox text = new TextBox();
            text.Text = value;
            text.Width = 240;
            text.Anchor = AnchorStyles.Left;
            table.Controls.Add(label, 0, row);
            table.Controls.Add(text, 1, row);
            table.SetColumnSpan(text, 2);
            return text;
        }

        private void AddTestButton(TableLayoutPanel page, string text, EventHandler handler)
        {
            Button button = new Button();
            button.Text = text;
            button.AutoSize = true;
            button.Margin = new Padding(4, 10, 4, 4);
            button.Click += handler;
            _testButtons.Add(button);
            AddPageControl(page, button);
        }

        private static void AddNote(TableLayoutPanel page, string text)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.ForeColor = Color.DimGray;
            label.MaximumSize = new Size(800, 0);
            label.Margin = new Padding(6, 4, 6, 8);
            AddPageControl(page, label);
        }

        private static Button NewButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.AutoSize = true;
            button.Margin = new Padding(4, 4, 4, 4);
            return button;
        }

        private static void SelectBinding(ComboBox combo, string binding)
        {
            if (binding == null)
                binding = "None";
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.Items[i].ToString(), binding, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            combo.SelectedItem = "None";
        }

        private static string SelectedBinding(ComboBox combo)
        {
            if (combo.SelectedItem == null)
                return "None";
            return combo.SelectedItem.ToString();
        }

        private static int ToPercent(double value)
        {
            int percent = (int)Math.Round(value * 100.0);
            if (percent < 0)
                percent = 0;
            if (percent > 100)
                percent = 100;
            return percent;
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            try
            {
                Native.SetProcessDPIAware();
            }
            catch
            {
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haptics.ini");
            if (args.Length > 0 && args[0].Trim().Length > 0)
                configPath = args[0];
            try
            {
                Application.Run(new ConfigForm(configPath));
            }
            catch (Exception ex)
            {
                try
                {
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config-error.log"), ex.ToString());
                }
                catch
                {
                }
                MessageBox.Show("配置界面启动失败：" + ex.Message, "GEARSMITH 手柄震动配置",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
