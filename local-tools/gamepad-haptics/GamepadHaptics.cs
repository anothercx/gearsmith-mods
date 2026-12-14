using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace GearsmithHaptics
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

        internal delegate bool ConsoleCtrlHandlerDelegate(uint ctrlType);
        internal delegate bool EnumWindowsDelegate(IntPtr hwnd, IntPtr lParam);

        [DllImport("xinput1_4.dll")]
        internal static extern uint XInputGetState(uint userIndex, out XINPUT_STATE state);

        [DllImport("xinput1_4.dll")]
        internal static extern uint XInputSetState(uint userIndex, ref XINPUT_VIBRATION vibration);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

        [DllImport("user32.dll")]
        internal static extern bool EnumWindows(EnumWindowsDelegate callback, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowTextLength(IntPtr hwnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowText(IntPtr hwnd, StringBuilder text, int maxCount);

        [DllImport("user32.dll")]
        internal static extern bool IsWindowVisible(IntPtr hwnd);

        [DllImport("kernel32.dll")]
        internal static extern bool SetConsoleCtrlHandler(ConsoleCtrlHandlerDelegate handler, bool add);

        [DllImport("winmm.dll")]
        internal static extern uint timeBeginPeriod(uint period);

        [DllImport("winmm.dll")]
        internal static extern uint timeEndPeriod(uint period);
    }

    internal enum BindingKind
    {
        None,
        Button,
        Trigger
    }

    internal sealed class Binding
    {
        public BindingKind Kind;
        public ushort Mask;
        public bool IsRightTrigger;

        public static readonly Binding None = new Binding(BindingKind.None);

        private Binding(BindingKind kind)
        {
            Kind = kind;
        }

        public static Binding Button(ushort mask)
        {
            Binding result = new Binding(BindingKind.Button);
            result.Mask = mask;
            return result;
        }

        public static Binding Trigger(bool right)
        {
            Binding result = new Binding(BindingKind.Trigger);
            result.IsRightTrigger = right;
            return result;
        }

        public bool IsPressed(Native.XINPUT_GAMEPAD pad, int threshold)
        {
            if (Kind == BindingKind.Button)
                return (pad.wButtons & Mask) != 0;
            if (Kind == BindingKind.Trigger)
            {
                int value = IsRightTrigger ? pad.bRightTrigger : pad.bLeftTrigger;
                return value >= threshold;
            }
            return false;
        }

        public static Binding Parse(string value)
        {
            if (value == null)
                return None;
            string key = value.Trim().ToUpperInvariant().Replace("_", "").Replace("-", "").Replace(" ", "");
            switch (key)
            {
                case "":
                case "NONE":
                case "OFF":
                    return None;
                case "A":
                    return Button((ushort)0x1000);
                case "B":
                    return Button((ushort)0x2000);
                case "X":
                    return Button((ushort)0x4000);
                case "Y":
                    return Button((ushort)0x8000);
                case "LB":
                case "LEFTSHOULDER":
                    return Button((ushort)0x0100);
                case "RB":
                case "RIGHTSHOULDER":
                    return Button((ushort)0x0200);
                case "BACK":
                case "SELECT":
                case "VIEW":
                    return Button((ushort)0x0020);
                case "START":
                case "MENU":
                    return Button((ushort)0x0010);
                case "LS":
                case "LEFTSTICK":
                case "L3":
                    return Button((ushort)0x0040);
                case "RS":
                case "RIGHTSTICK":
                case "R3":
                    return Button((ushort)0x0080);
                case "DPADUP":
                    return Button((ushort)0x0001);
                case "DPADDOWN":
                    return Button((ushort)0x0002);
                case "DPADLEFT":
                    return Button((ushort)0x0004);
                case "DPADRIGHT":
                    return Button((ushort)0x0008);
                case "LT":
                case "LEFTTRIGGER":
                    return Trigger(false);
                case "RT":
                case "RIGHTTRIGGER":
                    return Trigger(true);
                default:
                    throw new ArgumentException("Unknown binding: " + value);
            }
        }
    }

    internal sealed class AttackProfile
    {
        public bool Enabled = true;
        public Binding Input = Binding.Trigger(false);
        public double Low = 0.08;
        public double High = 0.35;
        public double Seconds = 0.065;
        public bool HoldEnabled = true;
        public double HoldDelay = 0.30;
        public double HoldRampSeconds = 0.85;
        public double HoldLowStart = 0.06;
        public double HoldLowEnd = 0.30;
        public double HoldHighStart = 0.16;
        public double HoldHighEnd = 0.65;
        public bool ReleaseEnabled = true;
        public double ReleaseLow = 0.45;
        public double ReleaseHigh = 0.55;
        public double ReleaseSeconds = 0.15;
    }

    internal sealed class SkillProfile
    {
        public bool Enabled = true;
        public Binding Input = Binding.Trigger(true);
        public double Low = 0.55;
        public double High = 0.45;
        public double Seconds = 0.09;
        public int Pulses = 1;
        public double Gap = 0.055;
    }

    internal sealed class DodgeProfile
    {
        public bool Enabled = true;
        public Binding Input = Binding.Button((ushort)0x1000);
        public double Low = 0.18;
        public double High = 0.42;
        public double Seconds = 0.06;
    }

    internal sealed class Config
    {
        public int Controller = 0;
        public bool OnlyWhenGameFocused = false;
        public bool OnlyWhenGameRunning = true;
        public string GameProcess = "GEARSMITH";
        public int TriggerThreshold = 30;
        public double MasterScale = 1.0;
        public AttackProfile Attack = new AttackProfile();
        public SkillProfile Skill = new SkillProfile();
        public DodgeProfile Dodge = new DodgeProfile();

        public static Config Load(string path, List<string> warnings)
        {
            Config config = new Config();
            if (!File.Exists(path))
            {
                warnings.Add("Config file not found; using built-in defaults: " + path);
                return config;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path);
            }
            catch (Exception ex)
            {
                warnings.Add("Could not read config; using built-in defaults: " + ex.Message);
                return config;
            }

            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
                    continue;
                int equal = line.IndexOf('=');
                if (equal <= 0)
                {
                    warnings.Add("Config line " + (i + 1) + " ignored: expected key=value.");
                    continue;
                }
                string key = line.Substring(0, equal).Trim();
                string value = line.Substring(equal + 1).Trim();
                if (key.Length == 0)
                {
                    warnings.Add("Config line " + (i + 1) + " ignored: empty key.");
                    continue;
                }
                values[key] = value;
            }

            config.Controller = ReadInt(values, "controller", config.Controller, 0, 3, warnings);
            config.OnlyWhenGameFocused = ReadBool(values, "only_when_game_focused", config.OnlyWhenGameFocused, warnings);
            config.OnlyWhenGameRunning = ReadBool(values, "only_when_game_running", config.OnlyWhenGameRunning, warnings);
            config.GameProcess = ReadString(values, "game_process", config.GameProcess, warnings);
            config.GameProcess = config.GameProcess.Trim();
            if (config.GameProcess.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                config.GameProcess = config.GameProcess.Substring(0, config.GameProcess.Length - 4);
            if (config.GameProcess.Length == 0)
                config.GameProcess = "GEARSMITH";
            config.TriggerThreshold = ReadInt(values, "trigger_threshold", config.TriggerThreshold, 1, 254, warnings);
            config.MasterScale = ReadDouble(values, "master_scale", config.MasterScale, 0.0, 1.0, warnings);

            config.Attack.Input = ReadBinding(values, "bind_attack", config.Attack.Input, warnings);
            config.Attack.Enabled = ReadBool(values, "attack.enabled", config.Attack.Enabled, warnings);
            config.Attack.Low = ReadDouble(values, "attack.low", config.Attack.Low, 0.0, 1.0, warnings);
            config.Attack.High = ReadDouble(values, "attack.high", config.Attack.High, 0.0, 1.0, warnings);
            config.Attack.Seconds = ReadDouble(values, "attack.seconds", config.Attack.Seconds, 0.005, 2.0, warnings);
            config.Attack.HoldEnabled = ReadBool(values, "attack.hold_enabled", config.Attack.HoldEnabled, warnings);
            config.Attack.HoldDelay = ReadDouble(values, "attack.hold_delay", config.Attack.HoldDelay, 0.05, 2.0, warnings);
            config.Attack.HoldRampSeconds = ReadDouble(values, "attack.hold_ramp_seconds", config.Attack.HoldRampSeconds, 0.05, 5.0, warnings);
            config.Attack.HoldLowStart = ReadDouble(values, "attack.hold_low_start", config.Attack.HoldLowStart, 0.0, 1.0, warnings);
            config.Attack.HoldLowEnd = ReadDouble(values, "attack.hold_low_end", config.Attack.HoldLowEnd, 0.0, 1.0, warnings);
            config.Attack.HoldHighStart = ReadDouble(values, "attack.hold_high_start", config.Attack.HoldHighStart, 0.0, 1.0, warnings);
            config.Attack.HoldHighEnd = ReadDouble(values, "attack.hold_high_end", config.Attack.HoldHighEnd, 0.0, 1.0, warnings);
            config.Attack.ReleaseEnabled = ReadBool(values, "attack.release_enabled", config.Attack.ReleaseEnabled, warnings);
            config.Attack.ReleaseLow = ReadDouble(values, "attack.release_low", config.Attack.ReleaseLow, 0.0, 1.0, warnings);
            config.Attack.ReleaseHigh = ReadDouble(values, "attack.release_high", config.Attack.ReleaseHigh, 0.0, 1.0, warnings);
            config.Attack.ReleaseSeconds = ReadDouble(values, "attack.release_seconds", config.Attack.ReleaseSeconds, 0.005, 2.0, warnings);

            config.Skill.Input = ReadBinding(values, "bind_skill", config.Skill.Input, warnings);
            config.Skill.Enabled = ReadBool(values, "skill.enabled", config.Skill.Enabled, warnings);
            config.Skill.Low = ReadDouble(values, "skill.low", config.Skill.Low, 0.0, 1.0, warnings);
            config.Skill.High = ReadDouble(values, "skill.high", config.Skill.High, 0.0, 1.0, warnings);
            config.Skill.Seconds = ReadDouble(values, "skill.seconds", config.Skill.Seconds, 0.005, 2.0, warnings);
            config.Skill.Pulses = ReadInt(values, "skill.pulses", config.Skill.Pulses, 1, 6, warnings);
            config.Skill.Gap = ReadDouble(values, "skill.gap", config.Skill.Gap, 0.0, 2.0, warnings);

            config.Dodge.Input = ReadBinding(values, "bind_dodge", config.Dodge.Input, warnings);
            config.Dodge.Enabled = ReadBool(values, "dodge.enabled", config.Dodge.Enabled, warnings);
            config.Dodge.Low = ReadDouble(values, "dodge.low", config.Dodge.Low, 0.0, 1.0, warnings);
            config.Dodge.High = ReadDouble(values, "dodge.high", config.Dodge.High, 0.0, 1.0, warnings);
            config.Dodge.Seconds = ReadDouble(values, "dodge.seconds", config.Dodge.Seconds, 0.005, 2.0, warnings);

            return config;
        }

        private static string Get(Dictionary<string, string> values, string key)
        {
            string value;
            if (values.TryGetValue(key, out value))
                return value;
            return null;
        }

        private static bool ReadBool(Dictionary<string, string> values, string key, bool fallback, List<string> warnings)
        {
            string text = Get(values, key);
            if (text == null)
                return fallback;
            string value = text.Trim().ToLowerInvariant();
            if (value == "1" || value == "true" || value == "yes" || value == "on")
                return true;
            if (value == "0" || value == "false" || value == "no" || value == "off")
                return false;
            warnings.Add("Invalid boolean for " + key + "; using default.");
            return fallback;
        }

        private static int ReadInt(Dictionary<string, string> values, string key, int fallback, int min, int max, List<string> warnings)
        {
            string text = Get(values, key);
            if (text == null)
                return fallback;
            int value;
            if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                warnings.Add("Invalid integer for " + key + "; using default.");
                return fallback;
            }
            int clamped = value;
            if (clamped < min)
                clamped = min;
            if (clamped > max)
                clamped = max;
            if (clamped != value)
                warnings.Add(key + " was clamped to " + clamped + ".");
            return clamped;
        }

        private static double ReadDouble(Dictionary<string, string> values, string key, double fallback, double min, double max, List<string> warnings)
        {
            string text = Get(values, key);
            if (text == null)
                return fallback;
            double value;
            if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                warnings.Add("Invalid number for " + key + "; using default.");
                return fallback;
            }
            double clamped = value;
            if (clamped < min)
                clamped = min;
            if (clamped > max)
                clamped = max;
            if (Math.Abs(clamped - value) > 0.0000001)
                warnings.Add(key + " was clamped to " + clamped + ".");
            return clamped;
        }

        private static Binding ReadBinding(Dictionary<string, string> values, string key, Binding fallback, List<string> warnings)
        {
            string text = Get(values, key);
            if (text == null)
                return fallback;
            try
            {
                return Binding.Parse(text);
            }
            catch (Exception ex)
            {
                warnings.Add("Invalid binding for " + key + ": " + ex.Message + " Using default.");
                return fallback;
            }
        }

        private static string ReadString(Dictionary<string, string> values, string key, string fallback, List<string> warnings)
        {
            string text = Get(values, key);
            if (text == null)
                return fallback;
            string value = text.Trim();
            if (value.Length == 0)
            {
                warnings.Add("Empty value for " + key + "; using default.");
                return fallback;
            }
            return value;
        }
    }

    internal sealed class Pulse
    {
        public double Start;
        public double End;
        public double Low;
        public double High;
    }

    internal static class Program
    {
        private static volatile bool _quitting = false;
        private static uint _slot = 0;
        private static Native.ConsoleCtrlHandlerDelegate _consoleHandler;

        private static int Main(string[] args)
        {
            try
            {
                return RunMain(args);
            }
            catch (DllNotFoundException ex)
            {
                Console.Error.WriteLine("XInput is not available: " + ex.Message);
                return 1;
            }
            catch (EntryPointNotFoundException ex)
            {
                Console.Error.WriteLine("XInput function is not available: " + ex.Message);
                return 1;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error: " + ex.Message);
                return 1;
            }
        }

        private static int RunMain(string[] args)
        {
            string action = "";
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haptics.ini");

            for (int i = 0; i < args.Length; i++)
            {
                string argument = args[i];
                string lower = argument.ToLowerInvariant();
                if (lower == "--config")
                {
                    if (i + 1 >= args.Length)
                    {
                        Console.Error.WriteLine("--config needs a file path.");
                        return 2;
                    }
                    i++;
                    configPath = args[i];
                }
                else if (lower.StartsWith("--config="))
                {
                    configPath = argument.Substring("--config=".Length);
                }
                else if (lower == "--help" || lower == "-h" || lower == "/?")
                {
                    action = "help";
                }
                else if (lower == "--list")
                {
                    action = "list";
                }
                else if (lower == "--test")
                {
                    action = "test";
                }
                else if (lower == "--stop")
                {
                    action = "stop";
                }
                else if (lower == "--diagnose")
                {
                    action = "diagnose";
                }
                else
                {
                    Console.Error.WriteLine("Unknown argument: " + argument);
                    Console.Error.WriteLine("Run with --help for usage.");
                    return 2;
                }
            }

            if (action == "help")
            {
                PrintHelp();
                return 0;
            }
            if (action == "list")
                return ListControllers();

            List<string> warnings = new List<string>();
            Config config = Config.Load(configPath, warnings);
            if (action == "stop")
            {
                PrintWarnings(warnings);
                return StopMotors(config);
            }
            if (action == "test")
            {
                PrintWarnings(warnings);
                return RunTest(config, configPath);
            }
            if (action == "diagnose")
            {
                PrintWarnings(warnings);
                return Diagnose(config, configPath);
            }
            return Run(config, configPath, warnings);
        }

        private static int Run(Config config, string configPath, List<string> warnings)
        {
            Console.WriteLine("GEARSMITH Gamepad Haptics 1.0.5");
            Console.WriteLine("Local XInput feedback companion (not a mod).");
            Console.WriteLine("Config: " + configPath);
            PrintWarnings(warnings);
            if (!config.OnlyWhenGameFocused && !config.OnlyWhenGameRunning)
                Console.WriteLine("Game gating is disabled; feedback is always active.");
            Console.WriteLine("Press Ctrl+C or close this window to stop.");
            try
            {
                Console.Title = "Gamepad Haptics (local tool)";
            }
            catch
            {
            }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\GearsmithGamepadHaptics", out createdNew))
            {
                if (!createdNew)
                {
                    Console.WriteLine("Another GamepadHaptics instance is already running.");
                    return 0;
                }

                InstallStopHandlers((uint)config.Controller);
                Native.timeBeginPeriod(1);
                try
                {
                    return RunLoop(config);
                }
                finally
                {
                    SendMotors(_slot, 0.0, 0.0);
                    Native.timeEndPeriod(1);
                    mutex.ReleaseMutex();
                }
            }
        }

        private static int RunLoop(Config config)
        {
            Stopwatch clock = Stopwatch.StartNew();
            List<Pulse> pulses = new List<Pulse>();
            bool connected = false;
            bool waitingPrinted = false;
            bool active = false;
            bool activeKnown = false;
            bool suppressEdges = true;
            bool attackPrevious = false;
            bool skillPrevious = false;
            bool dodgePrevious = false;
            bool charging = false;
            double attackDownSince = -1.0;
            double nextGateCheck = 0.0;
            double lastLow = 0.0;
            double lastHigh = 0.0;

            while (!_quitting)
            {
                double now = clock.Elapsed.TotalSeconds;

                if (config.OnlyWhenGameFocused)
                {
                    if (!activeKnown || now >= nextGateCheck)
                    {
                        bool newActive = IsGameFocused(config.GameProcess);
                        if (!activeKnown || newActive != active)
                        {
                            active = newActive;
                            if (active)
                            {
                                Console.WriteLine(config.GameProcess + " focused; feedback active.");
                                suppressEdges = true;
                            }
                            else
                            {
                                Console.WriteLine("Waiting for the " + config.GameProcess + " window...");
                                ClearState(pulses, ref charging, ref attackDownSince, ref lastLow, ref lastHigh);
                            }
                        }
                        activeKnown = true;
                        nextGateCheck = now + 0.1;
                    }
                }
                else if (config.OnlyWhenGameRunning)
                {
                    if (!activeKnown || now >= nextGateCheck)
                    {
                        bool newActive = IsGameRunning(config.GameProcess);
                        if (!activeKnown || newActive != active)
                        {
                            active = newActive;
                            if (active)
                            {
                                Console.WriteLine(config.GameProcess + " is running; feedback active.");
                                suppressEdges = true;
                            }
                            else
                            {
                                Console.WriteLine("Waiting for the " + config.GameProcess + " process...");
                                ClearState(pulses, ref charging, ref attackDownSince, ref lastLow, ref lastHigh);
                            }
                        }
                        activeKnown = true;
                        nextGateCheck = now + 0.5;
                    }
                }
                else
                {
                    active = true;
                }

                if (!active)
                {
                    if (pulses.Count > 0 || charging || lastLow != 0.0 || lastHigh != 0.0)
                        ClearState(pulses, ref charging, ref attackDownSince, ref lastLow, ref lastHigh);
                    Thread.Sleep(25);
                    continue;
                }

                Native.XINPUT_STATE state;
                uint result = Native.XInputGetState(_slot, out state);
                if (result != 0)
                {
                    if (connected)
                    {
                        Console.WriteLine("Controller " + _slot + " disconnected; waiting...");
                        connected = false;
                        waitingPrinted = true;
                        ClearState(pulses, ref charging, ref attackDownSince, ref lastLow, ref lastHigh);
                    }
                    else if (!waitingPrinted)
                    {
                        Console.WriteLine("Waiting for controller " + _slot + "...");
                        waitingPrinted = true;
                    }
                    if (pulses.Count > 0 || charging || lastLow != 0.0 || lastHigh != 0.0)
                        ClearState(pulses, ref charging, ref attackDownSince, ref lastLow, ref lastHigh);
                    Thread.Sleep(200);
                    continue;
                }

                if (!connected)
                {
                    connected = true;
                    waitingPrinted = false;
                    Console.WriteLine("Controller " + _slot + " connected.");
                    suppressEdges = true;
                }

                bool attack = config.Attack.Input.IsPressed(state.Gamepad, config.TriggerThreshold);
                bool skill = config.Skill.Input.IsPressed(state.Gamepad, config.TriggerThreshold);
                bool dodge = config.Dodge.Input.IsPressed(state.Gamepad, config.TriggerThreshold);

                if (suppressEdges)
                {
                    attackPrevious = attack;
                    skillPrevious = skill;
                    dodgePrevious = dodge;
                    suppressEdges = false;
                }
                else
                {
                    if (attack && !attackPrevious)
                    {
                        if (config.Attack.Enabled)
                            AddPulse(pulses, now, now + config.Attack.Seconds, config.Attack.Low, config.Attack.High);
                        attackDownSince = now;
                        charging = false;
                    }
                    if (!attack && attackPrevious)
                    {
                        if (charging && config.Attack.Enabled && config.Attack.ReleaseEnabled)
                            AddPulse(pulses, now, now + config.Attack.ReleaseSeconds, config.Attack.ReleaseLow, config.Attack.ReleaseHigh);
                        charging = false;
                        attackDownSince = -1.0;
                    }
                    if (attack && config.Attack.Enabled && config.Attack.HoldEnabled && attackDownSince >= 0.0 && now - attackDownSince >= config.Attack.HoldDelay)
                        charging = true;
                    if (!attack)
                        charging = false;

                    if (skill && !skillPrevious && config.Skill.Enabled)
                    {
                        for (int i = 0; i < config.Skill.Pulses; i++)
                        {
                            double start = now + i * (config.Skill.Seconds + config.Skill.Gap);
                            AddPulse(pulses, start, start + config.Skill.Seconds, config.Skill.Low, config.Skill.High);
                        }
                    }
                    if (dodge && !dodgePrevious && config.Dodge.Enabled)
                        AddPulse(pulses, now, now + config.Dodge.Seconds, config.Dodge.Low, config.Dodge.High);

                    attackPrevious = attack;
                    skillPrevious = skill;
                    dodgePrevious = dodge;
                }

                for (int i = pulses.Count - 1; i >= 0; i--)
                {
                    if (now >= pulses[i].End)
                        pulses.RemoveAt(i);
                }

                double low = 0.0;
                double high = 0.0;
                for (int i = 0; i < pulses.Count; i++)
                {
                    Pulse pulse = pulses[i];
                    if (now >= pulse.Start)
                    {
                        if (pulse.Low > low)
                            low = pulse.Low;
                        if (pulse.High > high)
                            high = pulse.High;
                    }
                }

                if (charging)
                {
                    double elapsed = now - (attackDownSince + config.Attack.HoldDelay);
                    double t = elapsed / config.Attack.HoldRampSeconds;
                    if (t < 0.0)
                        t = 0.0;
                    if (t > 1.0)
                        t = 1.0;
                    double holdLow = config.Attack.HoldLowStart + (config.Attack.HoldLowEnd - config.Attack.HoldLowStart) * t;
                    double holdHigh = config.Attack.HoldHighStart + (config.Attack.HoldHighEnd - config.Attack.HoldHighStart) * t;
                    if (holdLow > low)
                        low = holdLow;
                    if (holdHigh > high)
                        high = holdHigh;
                }

                low = Clamp(low * config.MasterScale, 0.0, 1.0);
                high = Clamp(high * config.MasterScale, 0.0, 1.0);

                if (low > 0.0 || high > 0.0 || lastLow > 0.0 || lastHigh > 0.0)
                {
                    SendMotors(_slot, low, high);
                    lastLow = low;
                    lastHigh = high;
                }

                Thread.Sleep(4);
            }

            ClearState(pulses, ref charging, ref attackDownSince, ref lastLow, ref lastHigh);
            return 0;
        }

        private static int RunTest(Config config, string configPath)
        {
            Console.WriteLine("GEARSMITH Gamepad Haptics test");
            Console.WriteLine("Config: " + configPath);
            uint slot = (uint)config.Controller;
            Native.XINPUT_STATE state;
            if (Native.XInputGetState(slot, out state) != 0)
            {
                Console.Error.WriteLine("Controller " + slot + " is not connected.");
                return 1;
            }
            Console.WriteLine("Testing controller " + slot + ". It will vibrate for a few seconds.");
            InstallStopHandlers(slot);
            Native.timeBeginPeriod(1);
            bool any = false;
            try
            {
                SendMotors(slot, 0.0, 0.0);
                if (!_quitting && config.Attack.Enabled)
                {
                    any = true;
                    Console.WriteLine("attack tap");
                    PulseFor(config, config.Attack.Low, config.Attack.High, config.Attack.Seconds);
                    Wait(0.12);
                    if (!_quitting && config.Attack.HoldEnabled)
                    {
                        Console.WriteLine("attack hold ramp");
                        Stopwatch ramp = Stopwatch.StartNew();
                        while (!_quitting && ramp.Elapsed.TotalSeconds < config.Attack.HoldRampSeconds)
                        {
                            double t = ramp.Elapsed.TotalSeconds / config.Attack.HoldRampSeconds;
                            if (t > 1.0)
                                t = 1.0;
                            double low = config.Attack.HoldLowStart + (config.Attack.HoldLowEnd - config.Attack.HoldLowStart) * t;
                            double high = config.Attack.HoldHighStart + (config.Attack.HoldHighEnd - config.Attack.HoldHighStart) * t;
                            SendMotors(slot, low * config.MasterScale, high * config.MasterScale);
                            Thread.Sleep(8);
                        }
                        SendMotors(slot, 0.0, 0.0);
                        if (!_quitting && config.Attack.ReleaseEnabled)
                        {
                            Console.WriteLine("attack release");
                            PulseFor(config, config.Attack.ReleaseLow, config.Attack.ReleaseHigh, config.Attack.ReleaseSeconds);
                        }
                        Wait(0.12);
                    }
                }
                if (!_quitting && config.Skill.Enabled)
                {
                    any = true;
                    Console.WriteLine("skill");
                    for (int i = 0; i < config.Skill.Pulses; i++)
                    {
                        PulseFor(config, config.Skill.Low, config.Skill.High, config.Skill.Seconds);
                        Wait(config.Skill.Gap);
                    }
                    Wait(0.12);
                }
                if (!_quitting && config.Dodge.Enabled)
                {
                    any = true;
                    Console.WriteLine("dodge");
                    PulseFor(config, config.Dodge.Low, config.Dodge.High, config.Dodge.Seconds);
                    Wait(0.12);
                }
                if (!any)
                    Console.WriteLine("All feedback profiles are disabled in the configuration.");
                else if (!_quitting)
                    Console.WriteLine("Test finished.");
                return 0;
            }
            finally
            {
                SendMotors(slot, 0.0, 0.0);
                Native.timeEndPeriod(1);
            }
        }

        private static int StopMotors(Config config)
        {
            uint slot = (uint)config.Controller;
            Native.XINPUT_VIBRATION vibration = new Native.XINPUT_VIBRATION();
            uint result = Native.XInputSetState(slot, ref vibration);
            if (result == 0)
            {
                Console.WriteLine("Vibration cleared on controller " + slot + ".");
                return 0;
            }
            Console.Error.WriteLine("Could not clear controller " + slot + " (is it connected?).");
            return 1;
        }

        private static int ListControllers()
        {
            for (int i = 0; i < 4; i++)
            {
                Native.XINPUT_STATE state;
                uint result = Native.XInputGetState((uint)i, out state);
                Console.WriteLine("Controller " + i + ": " + (result == 0 ? "connected" : "not connected"));
            }
            return 0;
        }

        private static void PrintHelp()
        {
            Console.WriteLine("GEARSMITH Gamepad Haptics (local XInput companion, not a mod)");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  GamepadHaptics.exe [--config <path>]");
            Console.WriteLine("  GamepadHaptics.exe [--config <path>] --test");
            Console.WriteLine("  GamepadHaptics.exe [--config <path>] --stop");
            Console.WriteLine("  GamepadHaptics.exe [--config <path>] --diagnose");
            Console.WriteLine("  GamepadHaptics.exe --list");
            Console.WriteLine();
            Console.WriteLine("Normal mode: run alongside GEARSMITH. Haptics fire while the GEARSMITH process is");
            Console.WriteLine("running by default (only_when_game_running=1). Set only_when_game_focused=1");
            Console.WriteLine("to gate on the active window instead, or set both to 0 to disable gating.");
            Console.WriteLine("--test: play the configured patterns once; GEARSMITH does not need to be running.");
            Console.WriteLine("--stop: send a zero vibration command to the configured controller.");
            Console.WriteLine("--diagnose: print how the game process/window detection currently sees things.");
            Console.WriteLine("--list: show which XInput controller slots are connected.");
            Console.WriteLine();
            Console.WriteLine("Default bindings: LT attack/charge, RT single pulse, A dodge.");
        }

        private static void PrintWarnings(List<string> warnings)
        {
            if (warnings == null)
                return;
            for (int i = 0; i < warnings.Count; i++)
                Console.WriteLine("Config note: " + warnings[i]);
        }

        private static bool IsGameFocused(string processName)
        {
            IntPtr window = Native.GetForegroundWindow();
            if (window == IntPtr.Zero)
                return false;
            uint processId = 0;
            Native.GetWindowThreadProcessId(window, out processId);
            if (processId != 0)
            {
                try
                {
                    using (Process process = Process.GetProcessById((int)processId))
                    {
                        if (process.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                }
                catch
                {
                }
            }
            string title = GetWindowTitle(window);
            return title.Length > 0
                && !IsOwnToolTitle(title)
                && title.Equals(processName, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsGameRunning(string processName)
        {
            Process[] named = Process.GetProcessesByName(processName);
            bool found = named.Length > 0;
            DisposeProcesses(named);
            if (found)
                return true;
            return IsGameWindowOpen(processName);
        }

        private static int Diagnose(Config config, string configPath)
        {
            Console.WriteLine("GEARSMITH Gamepad Haptics diagnosis");
            Console.WriteLine("Config: " + configPath);
            Console.WriteLine("game_process=[" + config.GameProcess + "] length=" + config.GameProcess.Length);
            Console.WriteLine("only_when_game_running=" + config.OnlyWhenGameRunning);
            Console.WriteLine("only_when_game_focused=" + config.OnlyWhenGameFocused);
            Console.WriteLine("IsGameRunning=" + IsGameRunning(config.GameProcess));
            Console.WriteLine("IsGameFocused=" + IsGameFocused(config.GameProcess));
            WriteForegroundWindow();

            Console.WriteLine("Visible windows with titles containing GEARSMITH / Godot:");
            Native.EnumWindows(delegate(IntPtr window, IntPtr lParam)
            {
                if (!Native.IsWindowVisible(window))
                    return true;
                string title = GetWindowTitle(window);
                if (title.Length == 0)
                    return true;
                if (title.IndexOf("GEARSMITH", StringComparison.OrdinalIgnoreCase) < 0
                    && title.IndexOf("Godot", StringComparison.OrdinalIgnoreCase) < 0)
                    return true;
                uint processId;
                Native.GetWindowThreadProcessId(window, out processId);
                Console.WriteLine("  pid=" + processId + " process=" + GetProcessName(processId) + " title=[" + title + "]");
                return true;
            }, IntPtr.Zero);

            Console.WriteLine("Processes with name/title/path containing GEARSMITH / Godot:");
            Process[] all = Process.GetProcesses();
            try
            {
                for (int i = 0; i < all.Length; i++)
                {
                    Process process = all[i];
                    try
                    {
                        string name = process.ProcessName;
                        string title = process.MainWindowTitle;
                        string path = "";
                        try
                        {
                            path = process.MainModule.FileName;
                        }
                        catch
                        {
                        }
                        bool match = name.IndexOf("GEARSMITH", StringComparison.OrdinalIgnoreCase) >= 0
                            || name.IndexOf("Godot", StringComparison.OrdinalIgnoreCase) >= 0
                            || title.IndexOf("GEARSMITH", StringComparison.OrdinalIgnoreCase) >= 0
                            || title.IndexOf("Godot", StringComparison.OrdinalIgnoreCase) >= 0
                            || path.IndexOf("GEARSMITH", StringComparison.OrdinalIgnoreCase) >= 0
                            || path.IndexOf("Godot", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (match)
                            Console.WriteLine("  pid=" + process.Id + " name=" + name + " title=[" + title + "] path=[" + path + "]");
                    }
                    catch
                    {
                    }
                }
            }
            finally
            {
                DisposeProcesses(all);
            }
            Console.WriteLine("--- end ---");
            return 0;
        }

        private static void WriteForegroundWindow()
        {
            IntPtr window = Native.GetForegroundWindow();
            if (window == IntPtr.Zero)
            {
                Console.WriteLine("Foreground: none");
                return;
            }
            uint processId;
            Native.GetWindowThreadProcessId(window, out processId);
            Console.WriteLine("Foreground: pid=" + processId + " process=" + GetProcessName(processId)
                + " title=[" + GetWindowTitle(window) + "]");
        }

        private static string GetProcessName(uint processId)
        {
            if (processId == 0)
                return "?";
            try
            {
                using (Process process = Process.GetProcessById((int)processId))
                    return process.ProcessName;
            }
            catch
            {
                return "?";
            }
        }

        private static bool IsGameWindowOpen(string keyword)
        {
            bool found = false;
            Native.EnumWindows(delegate(IntPtr window, IntPtr lParam)
            {
                if (!Native.IsWindowVisible(window))
                    return true;
                string title = GetWindowTitle(window);
                if (title.Length == 0 || IsOwnToolTitle(title))
                    return true;
                if (title.Equals(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    return false;
                }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        private static string GetWindowTitle(IntPtr window)
        {
            int length = Native.GetWindowTextLength(window);
            if (length <= 0)
                return "";
            StringBuilder buffer = new StringBuilder(length + 1);
            Native.GetWindowText(window, buffer, buffer.Capacity);
            return buffer.ToString();
        }

        private static bool IsOwnToolTitle(string title)
        {
            return title.IndexOf("Gamepad Haptics", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void DisposeProcesses(Process[] processes)
        {
            for (int i = 0; i < processes.Length; i++)
                processes[i].Dispose();
        }

        private static void InstallStopHandlers(uint slot)
        {
            _slot = slot;
            Console.CancelKeyPress += OnCancel;
            _consoleHandler = new Native.ConsoleCtrlHandlerDelegate(OnConsoleCtrl);
            Native.SetConsoleCtrlHandler(_consoleHandler, true);
            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        }

        private static void OnCancel(object sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            _quitting = true;
        }

        private static bool OnConsoleCtrl(uint ctrlType)
        {
            _quitting = true;
            if (ctrlType == 0 || ctrlType == 1)
                return true;
            SendMotors(_slot, 0.0, 0.0);
            return false;
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            SendMotors(_slot, 0.0, 0.0);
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

        private static void AddPulse(List<Pulse> pulses, double start, double end, double low, double high)
        {
            if (end <= start)
                return;
            Pulse pulse = new Pulse();
            pulse.Start = start;
            pulse.End = end;
            pulse.Low = low;
            pulse.High = high;
            pulses.Add(pulse);
        }

        private static void ClearState(List<Pulse> pulses, ref bool charging, ref double attackDownSince, ref double lastLow, ref double lastHigh)
        {
            pulses.Clear();
            charging = false;
            attackDownSince = -1.0;
            if (lastLow != 0.0 || lastHigh != 0.0)
            {
                SendMotors(_slot, 0.0, 0.0);
                lastLow = 0.0;
                lastHigh = 0.0;
            }
        }

        private static void PulseFor(Config config, double low, double high, double seconds)
        {
            uint slot = (uint)config.Controller;
            SendMotors(slot, low * config.MasterScale, high * config.MasterScale);
            Wait(seconds);
            SendMotors(slot, 0.0, 0.0);
        }

        private static void Wait(double seconds)
        {
            if (seconds <= 0.0)
                return;
            int milliseconds = (int)Math.Round(seconds * 1000.0);
            if (milliseconds > 0)
                Thread.Sleep(milliseconds);
        }

        private static double Clamp(double value, double min, double max)
        {
            if (value < min)
                return min;
            if (value > max)
                return max;
            return value;
        }
    }
}
