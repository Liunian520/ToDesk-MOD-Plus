using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ToDeskModPlus
{
    internal static class Native
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WH_MOUSE_LL = 14;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int WM_APP_PHYSICAL_UNLOCK = 0x8001;
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_MOUSEHWHEEL = 0x020E;
        public const int WM_QUIT = 0x0012;
        public const uint PM_NOREMOVE = 0x0000;
        public const int WM_HOTKEY = 0x0312;
        public const int WM_SYSCOMMAND = 0x0112;
        public const int WM_DPICHANGED = 0x02E0;
        public const int WM_WINDOWPOSCHANGED = 0x0047;
        public const int SC_MONITORPOWER = 0xF170;

        public const uint GW_HWNDPREV = 3;
        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint EVENT_OBJECT_SHOW = 0x8002;
        public const uint EVENT_OBJECT_REORDER = 0x8004;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        public const uint WINEVENT_SKIPOWNPROCESS = 0x0002;
        public const int OBJID_WINDOW = 0;

        public const int MONITOR_ON = -1;
        public const int MONITOR_OFF = 2;

        public const uint MOD_ALT = 0x1;
        public const uint MOD_CONTROL = 0x2;
        public const uint MOD_SHIFT = 0x4;
        public const uint MOD_WIN = 0x8;
        public const uint MOD_NOREPEAT = 0x4000;

        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;
        public const uint MAPVK_VSC_TO_VK_EX = 3;
        public const uint LLKHF_LOWER_IL_INJECTED = 0x02u;
        public const uint LLKHF_INJECTED = 0x10u;
        public const uint LLKHF_INJECTED_MASK = 0x12u;

        public const uint WDA_NONE = 0x00;
        public const uint WDA_EXCLUDEFROMCAPTURE = 0x11;

        public const int WS_EX_TOPMOST = 0x8;
        public const int WS_EX_TRANSPARENT = 0x20;
        public const int WS_EX_TOOLWINDOW = 0x80;
        public const int WS_EX_LAYERED = 0x80000;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const uint LWA_ALPHA = 0x2;

        public const uint SWP_NOSIZE = 0x1;
        public const uint SWP_NOMOVE = 0x2;
        public const uint SWP_NOZORDER = 0x4;
        public const uint SWP_NOACTIVATE = 0x10;
        public const uint SWP_SHOWWINDOW = 0x40;

        public const uint SPI_GETDESKWALLPAPER = 0x0073;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);
        public static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        public delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);
        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);
        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        public delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public IntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public POINT pt;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct MONITORINFOEX
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint affinity);

        [DllImport("user32.dll")]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte alpha, uint flags);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetWindowBand(IntPtr hWnd, out uint pdwBand);

        [DllImport("user32.dll")]
        public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc,
            WinEventDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        public static uint TryGetWindowBand(IntPtr hWnd)
        {
            try
            {
                uint band;
                if (GetWindowBand(hWnd, out band) && band != 0)
                {
                    return band;
                }
            }
            catch
            {
            }
            return 1;
        }

        public static bool HasVisibleSameBandWindowAbove(IntPtr hWnd, HashSet<IntPtr> allowedHandles)
        {
            if (hWnd == IntPtr.Zero) return false;
            uint myBand = TryGetWindowBand(hWnd);
            IntPtr cur = GetWindow(hWnd, GW_HWNDPREV);
            int steps = 0;
            while (cur != IntPtr.Zero && steps < 256)
            {
                steps++;
                if ((allowedHandles == null || !allowedHandles.Contains(cur)) && IsWindowVisible(cur))
                {
                    RECT rc;
                    if (GetWindowRect(cur, out rc))
                    {
                        int w = rc.Right - rc.Left;
                        int h = rc.Bottom - rc.Top;
                        if (w > 2 && h > 2)
                        {
                            uint otherBand = TryGetWindowBand(cur);
                            if (otherBand <= myBand)
                            {
                                return true;
                            }
                        }
                    }
                }
                cur = GetWindow(cur, GW_HWNDPREV);
            }
            return false;
        }

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc proc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int max);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder text, int max);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

        [DllImport("user32.dll")]
        public static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFOEX lpmi);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, StringBuilder pvParam, uint fWinIni);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("Magnification.dll", SetLastError = true)]
        public static extern bool MagInitialize();

        [DllImport("Magnification.dll", SetLastError = true)]
        public static extern bool MagUninitialize();

        [DllImport("Magnification.dll", SetLastError = true)]
        public static extern bool MagShowSystemCursor(bool fShowCursor);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll")]
        public static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        public static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

        [DllImport("user32.dll")]
        public static extern bool PeekMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax, uint wRemoveMsg);

        [DllImport("user32.dll")]
        public static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        public static extern IntPtr DispatchMessage(ref MSG lpMsg);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostThreadMessage(uint idThread, uint msg, IntPtr wParam, IntPtr lParam);

        public static void InitDpiAwareness()
        {
            try
            {
                if (SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))
                {
                    return;
                }
            }
            catch
            {
            }

            try
            {
                SetProcessDPIAware();
            }
            catch
            {
            }
        }

        public static List<Rectangle> GetPhysicalMonitorRects()
        {
            List<Rectangle> list = new List<Rectangle>();
            try
            {
                EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate(IntPtr hMon, IntPtr hdc, ref RECT rc, IntPtr data)
                {
                    MONITORINFOEX mi = new MONITORINFOEX();
                    mi.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                    if (GetMonitorInfo(hMon, ref mi))
                    {
                        int w = mi.rcMonitor.Right - mi.rcMonitor.Left;
                        int h = mi.rcMonitor.Bottom - mi.rcMonitor.Top;
                        if (w > 0 && h > 0)
                        {
                            list.Add(new Rectangle(mi.rcMonitor.Left, mi.rcMonitor.Top, w, h));
                        }
                    }
                    return true;
                }, IntPtr.Zero);
            }
            catch
            {
            }

            if (list.Count == 0)
            {
                foreach (Screen s in Screen.AllScreens)
                {
                    list.Add(s.Bounds);
                }
            }
            return list;
        }

        public static string GetDesktopWallpaperPath()
        {
            try
            {
                StringBuilder sb = new StringBuilder(520);
                if (SystemParametersInfo(SPI_GETDESKWALLPAPER, (uint)sb.Capacity, sb, 0))
                {
                    return sb.ToString().Trim('\0', ' ');
                }
            }
            catch
            {
            }
            return string.Empty;
        }
    }

    internal enum DetectMode
    {
        ToDeskAuto,
        Window,
        Process,
        Manual
    }

    internal enum DisplayMode
    {
        Black,
        Image,
        LockScreen,
        MonitorOff
    }

    internal enum ImageFitMode
    {
        Fill,
        Fit,
        Stretch
    }

    internal enum WheelFilterPreset
    {
        Mild = 0,
        Standard = 1,
        Strong = 2,
        Auto = 3
    }

    internal sealed class WheelFilterProfile
    {
        public readonly WheelFilterPreset Preset;
        public readonly string Key;
        public readonly string DisplayName;
        public readonly long InBurstGlitchMs;
        public readonly long OppClusterMs;
        public readonly int ReverseConfirmCount;
        public readonly long IdleResetMs;
        public readonly long TentativeIdleMs;
        public readonly long VoteWindowMs;
        public readonly bool Adaptive;

        public WheelFilterProfile(
            WheelFilterPreset preset,
            string key,
            string displayName,
            long inBurstGlitchMs,
            long oppClusterMs,
            int reverseConfirmCount,
            long idleResetMs,
            long tentativeIdleMs,
            long voteWindowMs,
            bool adaptive)
        {
            Preset = preset;
            Key = key;
            DisplayName = displayName;
            InBurstGlitchMs = inBurstGlitchMs;
            OppClusterMs = oppClusterMs;
            ReverseConfirmCount = reverseConfirmCount;
            IdleResetMs = idleResetMs;
            TentativeIdleMs = tentativeIdleMs;
            VoteWindowMs = voteWindowMs;
            Adaptive = adaptive;
        }

        public static WheelFilterProfile FromPreset(WheelFilterPreset preset)
        {
            switch (preset)
            {
                case WheelFilterPreset.Auto:
                    return new WheelFilterProfile(WheelFilterPreset.Auto, "Auto", "自适应", 70, 15, 3, 520, 340, 360, true);
                case WheelFilterPreset.Mild:
                    return new WheelFilterProfile(WheelFilterPreset.Mild, "Fast", "极速", 55, 15, 2, 450, 320, 300, false);
                case WheelFilterPreset.Strong:
                    return new WheelFilterProfile(WheelFilterPreset.Strong, "Strong", "强力", 80, 20, 3, 650, 380, 420, false);
                case WheelFilterPreset.Standard:
                default:
                    return new WheelFilterProfile(WheelFilterPreset.Standard, "Standard", "均衡", 60, 15, 3, 520, 360, 360, false);
            }
        }

        public static WheelFilterPreset ParsePreset(string value)
        {
            if (string.IsNullOrEmpty(value)) return WheelFilterPreset.Standard;
            string v = value.Trim();
            if (string.Equals(v, "Auto", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(v, "Adaptive", StringComparison.OrdinalIgnoreCase))
            {
                return WheelFilterPreset.Auto;
            }
            if (string.Equals(v, "Mild", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(v, "Fast", StringComparison.OrdinalIgnoreCase))
            {
                return WheelFilterPreset.Mild;
            }
            if (string.Equals(v, "Strong", StringComparison.OrdinalIgnoreCase))
            {
                return WheelFilterPreset.Strong;
            }
            return WheelFilterPreset.Standard;
        }
    }

    internal struct WheelTraceEntry
    {
        public long Seq;
        public long ElapsedMs;
        public long DtMs;
        public int Delta;
        public uint Flags;
        public byte Axis; // 0 = V (vertical), 1 = H (horizontal)
        public byte Result; // 0 = PASS, 1 = BLOCK, 2 = BYPASS
        public sbyte LockedDirAfter;
        public int ActiveWindowMs;
    }

    /// <summary>
    /// Stateful anti-bounce filter for remote-injected mouse wheel events.
    /// Features: fixed 16-slot ring buffer, adaptive P90 learning (Auto mode),
    /// Smart Momentum velocity awareness, zero allocations, zero locks.
    /// </summary>
    internal sealed class WheelAntiBounceFilter
    {
        private const int WindowCap = 16;
        private const int BounceSampleCap = 24;

        private readonly long[] _evtTime = new long[WindowCap];
        private readonly sbyte[] _evtDir = new sbyte[WindowCap];
        private int _evtHead;
        private int _evtCount;

        private readonly long[] _bounceSamples = new long[BounceSampleCap];
        private readonly long[] _bounceScratch = new long[BounceSampleCap];
        private int _bounceSampleHead;
        private int _bounceSampleCount;
        private long _adaptiveBurstMs;
        private long _pendingBounceDtMs;

        private WheelFilterProfile _profile;
        private int _lockedDir;
        private long _lastAcceptedMs;
        private int _pendingOppCount;
        private long _lastCountedOppMs;
        private int _sameDuringOppCount;
        private int _dirStreak;
        private long _emaIntervalMs;

        public WheelAntiBounceFilter(WheelFilterProfile profile)
        {
            _profile = profile ?? WheelFilterProfile.FromPreset(WheelFilterPreset.Standard);
            _adaptiveBurstMs = _profile.InBurstGlitchMs;
        }

        public long AdaptiveWindowMs
        {
            get { return _profile.Adaptive ? _adaptiveBurstMs : _profile.InBurstGlitchMs; }
        }

        public int AdaptiveSampleCount
        {
            get { return _bounceSampleCount; }
        }

        public int LockedDir
        {
            get { return _lockedDir; }
        }

        public void SetProfile(WheelFilterProfile profile)
        {
            _profile = profile ?? WheelFilterProfile.FromPreset(WheelFilterPreset.Standard);
            Reset();
        }

        public void Reset()
        {
            ResetRuntime();
            _bounceSampleHead = 0;
            _bounceSampleCount = 0;
            _adaptiveBurstMs = _profile.InBurstGlitchMs;
        }

        private void ResetRuntime()
        {
            _evtHead = 0;
            _evtCount = 0;
            _lockedDir = 0;
            _lastAcceptedMs = 0;
            _pendingOppCount = 0;
            _lastCountedOppMs = 0;
            _sameDuringOppCount = 0;
            _dirStreak = 0;
            _emaIntervalMs = 0;
            _pendingBounceDtMs = 0;
        }

        private void RecordImpulse(long nowMs, int dir)
        {
            _evtTime[_evtHead] = nowMs;
            _evtDir[_evtHead] = (sbyte)dir;
            _evtHead++;
            if (_evtHead >= WindowCap) _evtHead = 0;
            if (_evtCount < WindowCap) _evtCount++;
        }

        private void CountRecentVotes(long nowMs, long windowMs, int targetDir, out int targetVotes, out int otherVotes)
        {
            targetVotes = 0;
            otherVotes = 0;
            for (int i = 0; i < _evtCount; i++)
            {
                int idx = _evtHead - 1 - i;
                if (idx < 0) idx += WindowCap;
                if ((nowMs - _evtTime[idx]) > windowMs) break;
                if (_evtDir[idx] == targetDir) targetVotes++;
                else otherVotes++;
            }
        }

        private void RecordBounceSample(long dtMs)
        {
            if (dtMs < 1 || dtMs > 300) return;
            _bounceSamples[_bounceSampleHead] = dtMs;
            _bounceSampleHead++;
            if (_bounceSampleHead >= BounceSampleCap) _bounceSampleHead = 0;
            if (_bounceSampleCount < BounceSampleCap) _bounceSampleCount++;

            for (int i = 0; i < _bounceSampleCount; i++)
            {
                long v = _bounceSamples[i];
                int j = i - 1;
                while (j >= 0 && _bounceScratch[j] > v)
                {
                    _bounceScratch[j + 1] = _bounceScratch[j];
                    j--;
                }
                _bounceScratch[j + 1] = v;
            }

            int p90Idx = (int)(((_bounceSampleCount - 1) * 9 + 5) / 10);
            if (p90Idx < 0) p90Idx = 0;
            if (p90Idx >= _bounceSampleCount) p90Idx = _bounceSampleCount - 1;
            long learned = _bounceScratch[p90Idx] + 25;
            if (learned < 50) learned = 50;
            if (learned > 280) learned = 280;
            _adaptiveBurstMs = learned;
        }

        public bool ShouldPass(int delta, uint flags, long nowMs, bool onlyInjected, out bool blocked)
        {
            blocked = false;
            if (delta == 0)
            {
                return true;
            }
            if (onlyInjected && (flags & 0x03u) == 0u)
            {
                return true;
            }

            WheelFilterProfile p = _profile;
            int dir = delta > 0 ? 1 : -1;
            long activeBurstMs = p.Adaptive ? _adaptiveBurstMs : p.InBurstGlitchMs;
            long activeIdleMs = p.Adaptive ? Math.Max(p.IdleResetMs, _adaptiveBurstMs + 240) : p.IdleResetMs;
            long curIdle = (_dirStreak >= 2) ? activeIdleMs : p.TentativeIdleMs;

            if (_lockedDir == 0 || (nowMs - _lastAcceptedMs) > curIdle)
            {
                ResetRuntime();
                _lockedDir = dir;
                _lastAcceptedMs = nowMs;
                _dirStreak = 1;
                RecordImpulse(nowMs, dir);
                return true;
            }

            if (dir == _lockedDir)
            {
                // Anti-trap: ignore a single stray old-direction glitch mid-reversal
                if (_pendingOppCount >= 2 && _lastCountedOppMs != 0 && (nowMs - _lastCountedOppMs) <= 150 && _sameDuringOppCount == 0)
                {
                    _sameDuringOppCount = 1;
                    RecordImpulse(nowMs, dir);
                    blocked = true;
                    return false;
                }

                // Confirmed bounce: blocked opposite tick followed by accepted same-direction continuation
                if (_pendingBounceDtMs > 0)
                {
                    if (p.Adaptive)
                    {
                        RecordBounceSample(_pendingBounceDtMs);
                    }
                    _pendingBounceDtMs = 0;
                }

                long dt = nowMs - _lastAcceptedMs;
                if (dt < 0) dt = 0;
                if (dt > 400) dt = 400;
                _emaIntervalMs = (_emaIntervalMs == 0) ? dt : ((_emaIntervalMs * 3 + dt) >> 2);

                _lastAcceptedMs = nowMs;
                _pendingOppCount = 0;
                _sameDuringOppCount = 0;
                _dirStreak++;
                RecordImpulse(nowMs, dir);
                return true;
            }

            int oppVotes;
            int sameVotes;
            CountRecentVotes(nowMs, p.VoteWindowMs, dir, out oppVotes, out sameVotes);

            long sinceAccepted = nowMs - _lastAcceptedMs;
            if (sinceAccepted >= 1 && sinceAccepted <= 300)
            {
                _pendingBounceDtMs = sinceAccepted;
            }

            // Burst glitch filter (tight <=20ms on notch #1 to stop hardware bounce without delaying genuine reversals)
            long burstGuardMs = (_dirStreak >= 2) ? activeBurstMs : Math.Min(activeBurstMs, 20);
            if (oppVotes == 0 && sinceAccepted <= burstGuardMs)
            {
                blocked = true;
                return false;
            }

            // Expire stale opposite chain so two isolated glitches far apart don't fake a reversal
            if (_pendingOppCount > 0 && _lastCountedOppMs != 0 && (nowMs - _lastCountedOppMs) > 160)
            {
                _pendingOppCount = 0;
                _sameDuringOppCount = 0;
            }

            // Non-starving cluster deduplication: do NOT update _lastCountedOppMs when merged
            if (_lastCountedOppMs != 0 && (nowMs - _lastCountedOppMs) < p.OppClusterMs)
            {
                blocked = true;
                return false;
            }

            _lastCountedOppMs = nowMs;
            _pendingOppCount++;
            _sameDuringOppCount = 0;
            RecordImpulse(nowMs, dir);
            oppVotes++;

            // Smart Momentum: relax confirmation from 3 -> 2 when scrolling slowly for precision positioning
            int need;
            if (_dirStreak < 2 || _emaIntervalMs >= 160)
            {
                need = Math.Min(2, p.ReverseConfirmCount);
            }
            else
            {
                need = p.ReverseConfirmCount;
            }

            if (_pendingOppCount >= need || (oppVotes >= p.ReverseConfirmCount && oppVotes >= sameVotes + 2))
            {
                // Clear pre-flip vote history so old-direction ticks can't bounce the new lock back
                ResetRuntime();
                _lockedDir = dir;
                _lastAcceptedMs = nowMs;
                _dirStreak = 1;
                RecordImpulse(nowMs, dir);
                return true;
            }

            blocked = true;
            return false;
        }
    }

    internal sealed class WheelAntiBounceEngine : IDisposable
    {
        private const int TraceCap = 256;

        private readonly WheelAntiBounceFilter _vFilter;
        private readonly WheelAntiBounceFilter _hFilter;
        private readonly WheelTraceEntry[] _trace = new WheelTraceEntry[TraceCap];
        private long _traceSeq;
        private int _traceWriteCount;
        private long _lastTraceVMs;
        private long _lastTraceHMs;

        private readonly Stopwatch _clock;
        private readonly object _lifecycleLock = new object();

        private volatile bool _enabled = true;
        private volatile bool _onlyInjected = true;
        private volatile WheelFilterProfile _activeProfile = WheelFilterProfile.FromPreset(WheelFilterPreset.Standard);
        private int _resetFlag = 0;

        private long _totalInjected;
        private long _blockedCount;

        private Thread _hookThread;
        private volatile uint _hookThreadId;
        private volatile bool _hookActive;
        private IntPtr _hookHandle = IntPtr.Zero;
        private Native.LowLevelMouseProc _hookProc;

        public WheelAntiBounceEngine()
        {
            _vFilter = new WheelAntiBounceFilter(_activeProfile);
            _hFilter = new WheelAntiBounceFilter(_activeProfile);
            _clock = Stopwatch.StartNew();
        }

        public bool IsHookActive
        {
            get { return _hookActive; }
        }

        public long TotalInjected
        {
            get { return Interlocked.Read(ref _totalInjected); }
        }

        public long BlockedCount
        {
            get { return Interlocked.Read(ref _blockedCount); }
        }

        public long VerticalAdaptiveWindowMs
        {
            get { return _vFilter.AdaptiveWindowMs; }
        }

        public int VerticalAdaptiveSamples
        {
            get { return _vFilter.AdaptiveSampleCount; }
        }

        public bool StartHook()
        {
            lock (_lifecycleLock)
            {
                if (_hookThread != null && _hookThread.IsAlive && _hookActive)
                {
                    return true;
                }
                StopHookInternal();

                using (ManualResetEvent readyEvent = new ManualResetEvent(false))
                {
                    bool installed = false;
                    _hookThread = new Thread(delegate()
                    {
                        Native.MSG msg;
                        _hookThreadId = Native.GetCurrentThreadId();
                        Native.PeekMessage(out msg, IntPtr.Zero, 0, 0, Native.PM_NOREMOVE);

                        _hookProc = HookCallback;
                        _hookHandle = Native.SetWindowsHookEx(
                            Native.WH_MOUSE_LL,
                            _hookProc,
                            Native.GetModuleHandle(null),
                            0);
                        installed = (_hookHandle != IntPtr.Zero);
                        _hookActive = installed;
                        readyEvent.Set();

                        if (!installed)
                        {
                            _hookThreadId = 0;
                            return;
                        }

                        try
                        {
                            int ret;
                            while ((ret = Native.GetMessage(out msg, IntPtr.Zero, 0, 0)) > 0)
                            {
                                Native.TranslateMessage(ref msg);
                                Native.DispatchMessage(ref msg);
                            }
                        }
                        finally
                        {
                            if (_hookHandle != IntPtr.Zero)
                            {
                                Native.UnhookWindowsHookEx(_hookHandle);
                                _hookHandle = IntPtr.Zero;
                            }
                            _hookActive = false;
                            _hookThreadId = 0;
                        }
                    });
                    _hookThread.IsBackground = true;
                    _hookThread.Priority = ThreadPriority.AboveNormal;
                    _hookThread.Name = "WheelHookThread";
                    _hookThread.Start();

                    readyEvent.WaitOne(2000);
                    return installed;
                }
            }
        }

        public void StopHook()
        {
            lock (_lifecycleLock)
            {
                StopHookInternal();
            }
        }

        private void StopHookInternal()
        {
            Thread t = _hookThread;
            uint tid = _hookThreadId;
            if (tid != 0)
            {
                Native.PostThreadMessage(tid, Native.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
            }
            if (t != null && t.IsAlive)
            {
                t.Join(1500);
            }
            _hookThread = null;
            _hookActive = false;
            _hookThreadId = 0;
        }

        public bool ApplySettings(bool enabled, WheelFilterPreset preset, bool onlyInjected)
        {
            _enabled = enabled;
            _onlyInjected = onlyInjected;
            _activeProfile = WheelFilterProfile.FromPreset(preset);
            Interlocked.Exchange(ref _resetFlag, 1);
            if (enabled)
            {
                return StartHook();
            }
            StopHook();
            return true;
        }

        public void ResetStats()
        {
            Interlocked.Exchange(ref _totalInjected, 0);
            Interlocked.Exchange(ref _blockedCount, 0);
        }

        private void RecordTrace(byte axis, int delta, uint flags, long nowMs, byte result, WheelFilterProfile p, WheelAntiBounceFilter flt)
        {
            long prevMs = (axis == 0) ? _lastTraceVMs : _lastTraceHMs;
            long dt = (prevMs == 0) ? 0 : (nowMs - prevMs);
            if (axis == 0) _lastTraceVMs = nowMs;
            else _lastTraceHMs = nowMs;

            long seq = Interlocked.Increment(ref _traceSeq);
            int idx = (int)((seq - 1) % TraceCap);
            WheelTraceEntry entry;
            entry.Seq = seq;
            entry.ElapsedMs = nowMs;
            entry.DtMs = dt;
            entry.Delta = delta;
            entry.Flags = flags;
            entry.Axis = axis;
            entry.Result = result;
            entry.LockedDirAfter = (sbyte)flt.LockedDir;
            entry.ActiveWindowMs = (int)flt.AdaptiveWindowMs;
            _trace[idx] = entry;
            Thread.MemoryBarrier();
            Interlocked.Increment(ref _traceWriteCount);
        }

        internal bool ProcessWheelEvent(int msg, int delta, uint flags, long nowMs, out bool blocked)
        {
            blocked = false;
            if (Interlocked.Exchange(ref _resetFlag, 0) != 0)
            {
                WheelFilterProfile prof = _activeProfile;
                _vFilter.SetProfile(prof);
                _hFilter.SetProfile(prof);
                _lastTraceVMs = 0;
                _lastTraceHMs = 0;
            }

            if ((flags & 0x03u) != 0u)
            {
                Interlocked.Increment(ref _totalInjected);
            }

            byte axis = (msg == Native.WM_MOUSEHWHEEL) ? (byte)1 : (byte)0;
            WheelAntiBounceFilter flt = (axis == 0) ? _vFilter : _hFilter;
            WheelFilterProfile activeProf = _activeProfile;

            if (delta == 0)
            {
                return true;
            }

            if (!_enabled || (_onlyInjected && (flags & 0x03u) == 0u))
            {
                RecordTrace(axis, delta, flags, nowMs, 2, activeProf, flt);
                return true;
            }

            bool pass = flt.ShouldPass(delta, flags, nowMs, _onlyInjected, out blocked);
            if (!pass && blocked)
            {
                Interlocked.Increment(ref _blockedCount);
                RecordTrace(axis, delta, flags, nowMs, 1, activeProf, flt);
                return false;
            }

            RecordTrace(axis, delta, flags, nowMs, 0, activeProf, flt);
            return true;
        }

        public string ExportTraceReport(string presetLabel)
        {
            int writeCount = Interlocked.CompareExchange(ref _traceWriteCount, 0, 0);
            int count = writeCount > TraceCap ? TraceCap : writeCount;
            if (count < 0) count = 0;

            List<WheelTraceEntry> items = new List<WheelTraceEntry>(count);
            for (int i = 0; i < TraceCap; i++)
            {
                WheelTraceEntry e = _trace[i];
                if (e.Seq > 0)
                {
                    items.Add(e);
                }
            }
            items.Sort(delegate(WheelTraceEntry a, WheelTraceEntry b)
            {
                return a.Seq.CompareTo(b.Seq);
            });

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ToDesk MOD+ 滚轮轨迹诊断报告 ===");
            sb.AppendLine("导出时间: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine(string.Format("当前档位: {0} | 仅过滤远控注入: {1} | 启用防回跳: {2}",
                presetLabel, _onlyInjected, _enabled));
            sb.AppendLine(string.Format("累计统计: 远控滚轮总计={0}, 已拦截={1}",
                TotalInjected, BlockedCount));
            sb.AppendLine(string.Format("垂直通道(V): Window={0}ms, Samples={1} | 水平通道(H): Window={2}ms, Samples={3}",
                _vFilter.AdaptiveWindowMs, _vFilter.AdaptiveSampleCount,
                _hFilter.AdaptiveWindowMs, _hFilter.AdaptiveSampleCount));
            sb.AppendLine("字段: #序号  +时刻ms  间隔ms  轴(V/H)  delta  flags  结果  锁方向  窗ms");
            sb.AppendLine("-----------------------------------------------------------------------");
            if (items.Count == 0)
            {
                sb.AppendLine("(暂无滚轮事件记录)");
            }
            else
            {
                foreach (WheelTraceEntry e in items)
                {
                    string axisStr = (e.Axis == 0) ? "V" : "H";
                    string resStr = (e.Result == 1) ? "BLOCK" : (e.Result == 2 ? "BYPASS" : "PASS");
                    sb.AppendLine(string.Format("#{0,-5} +{1,-9} dt={2,-5} {3}  delta={4,-5} flags=0x{5:X2}  {6,-6} lock={7,2}  win={8}ms",
                        e.Seq, e.ElapsedMs, e.DtMs, axisStr, e.Delta, e.Flags, resStr, e.LockedDirAfter, e.ActiveWindowMs));
                }
            }
            return sb.ToString();
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                if (msg == Native.WM_MOUSEWHEEL || msg == Native.WM_MOUSEHWHEEL)
                {
                    int mouseData = Marshal.ReadInt32(lParam, 8);
                    uint flags = unchecked((uint)Marshal.ReadInt32(lParam, 12));
                    int delta = unchecked((short)((uint)mouseData >> 16));

                    bool blocked;
                    bool pass = ProcessWheelEvent(msg, delta, flags, _clock.ElapsedMilliseconds, out blocked);
                    if (!pass && blocked)
                    {
                        return (IntPtr)1;
                    }
                }
            }
            return Native.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        public void Dispose()
        {
            StopHook();
        }
    }

    internal static class PhysicalUnlockEvaluator
    {
        public static bool ShouldTrigger(int msg, uint vkCode, uint flags, uint targetVk, bool physicalOnly, bool hasModifier)
        {
            if (targetVk == 0) return false;
            if (msg != Native.WM_KEYDOWN && msg != Native.WM_SYSKEYDOWN) return false;
            if (vkCode != targetVk) return false;
            if (hasModifier) return false;
            if (physicalOnly && (flags & Native.LLKHF_INJECTED_MASK) != 0u) return false;
            return true;
        }
    }

    internal sealed class PhysicalUnlockHookEngine : IDisposable
    {
        private readonly object _lifecycleLock = new object();
        private long _notifyHwndVal;
        private volatile uint _targetVk;
        private volatile bool _physicalOnly = true;
        private int _resetKeyUpFlag;
        private bool _swallowPendingKeyUp;
        private long _ignoredInjectedCount;

        private Thread _hookThread;
        private volatile uint _hookThreadId;
        private volatile bool _hookActive;
        private IntPtr _hookHandle = IntPtr.Zero;
        private Native.LowLevelKeyboardProc _hookProc;

        public bool IsHookActive
        {
            get { return _hookActive; }
        }

        public long IgnoredInjectedCount
        {
            get { return Interlocked.Read(ref _ignoredInjectedCount); }
        }

        public bool Start(IntPtr notifyHwnd, uint targetVk, bool physicalOnly)
        {
            lock (_lifecycleLock)
            {
                if (notifyHwnd == IntPtr.Zero || targetVk == 0)
                {
                    StopInternal();
                    return true;
                }

                Interlocked.Exchange(ref _notifyHwndVal, notifyHwnd.ToInt64());
                _targetVk = targetVk;
                _physicalOnly = physicalOnly;
                Interlocked.Exchange(ref _resetKeyUpFlag, 1);

                if (_hookThread != null && _hookThread.IsAlive && _hookActive)
                {
                    return true;
                }

                StopInternal();

                using (ManualResetEvent readyEvent = new ManualResetEvent(false))
                {
                    bool installed = false;
                    _hookThread = new Thread(delegate()
                    {
                        Native.MSG msg;
                        _hookThreadId = Native.GetCurrentThreadId();
                        Native.PeekMessage(out msg, IntPtr.Zero, 0, 0, Native.PM_NOREMOVE);

                        _hookProc = HookCallback;
                        _hookHandle = Native.SetWindowsHookEx(
                            Native.WH_KEYBOARD_LL,
                            _hookProc,
                            Native.GetModuleHandle(null),
                            0);
                        installed = (_hookHandle != IntPtr.Zero);
                        _hookActive = installed;
                        readyEvent.Set();

                        if (!installed)
                        {
                            _hookThreadId = 0;
                            return;
                        }

                        try
                        {
                            int ret;
                            while ((ret = Native.GetMessage(out msg, IntPtr.Zero, 0, 0)) > 0)
                            {
                                Native.TranslateMessage(ref msg);
                                Native.DispatchMessage(ref msg);
                            }
                        }
                        finally
                        {
                            if (_hookHandle != IntPtr.Zero)
                            {
                                Native.UnhookWindowsHookEx(_hookHandle);
                                _hookHandle = IntPtr.Zero;
                            }
                            _hookActive = false;
                            _hookThreadId = 0;
                        }
                    });
                    _hookThread.IsBackground = true;
                    _hookThread.Priority = ThreadPriority.AboveNormal;
                    _hookThread.Name = "PhysicalUnlockHookThread";
                    _hookThread.Start();

                    readyEvent.WaitOne(2000);
                    return installed;
                }
            }
        }

        public void Stop()
        {
            lock (_lifecycleLock)
            {
                StopInternal();
            }
        }

        private void StopInternal()
        {
            Thread t = _hookThread;
            uint tid = _hookThreadId;
            if (tid != 0)
            {
                Native.PostThreadMessage(tid, Native.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
            }
            if (t != null && t.IsAlive)
            {
                t.Join(1500);
            }
            _hookThread = null;
            _hookActive = false;
            _hookThreadId = 0;
            _swallowPendingKeyUp = false;
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                if (Interlocked.Exchange(ref _resetKeyUpFlag, 0) != 0)
                {
                    _swallowPendingKeyUp = false;
                }

                int msg = wParam.ToInt32();
                uint targetVk = _targetVk;
                if (targetVk != 0 && (msg == Native.WM_KEYDOWN || msg == Native.WM_SYSKEYDOWN || msg == Native.WM_KEYUP || msg == Native.WM_SYSKEYUP))
                {
                    uint vkCode = unchecked((uint)Marshal.ReadInt32(lParam, 0));
                    if (vkCode == targetVk)
                    {
                        uint flags = unchecked((uint)Marshal.ReadInt32(lParam, 8));
                        bool isInjected = (flags & Native.LLKHF_INJECTED_MASK) != 0u;
                        bool physicalOnly = _physicalOnly;

                        if (msg == Native.WM_KEYUP || msg == Native.WM_SYSKEYUP)
                        {
                            if (!isInjected && _swallowPendingKeyUp)
                            {
                                _swallowPendingKeyUp = false;
                                return (IntPtr)1;
                            }
                        }
                        else
                        {
                            if (physicalOnly && isInjected)
                            {
                                Interlocked.Increment(ref _ignoredInjectedCount);
                            }
                            else
                            {
                                bool hasModifier =
                                    ((Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) != 0) ||
                                    ((Native.GetAsyncKeyState(Native.VK_SHIFT) & 0x8000) != 0) ||
                                    ((Native.GetAsyncKeyState(Native.VK_MENU) & 0x8000) != 0) ||
                                    ((Native.GetAsyncKeyState(Native.VK_LWIN) & 0x8000) != 0) ||
                                    ((Native.GetAsyncKeyState(Native.VK_RWIN) & 0x8000) != 0);

                                if (PhysicalUnlockEvaluator.ShouldTrigger(msg, vkCode, flags, targetVk, physicalOnly, hasModifier))
                                {
                                    if (!_swallowPendingKeyUp)
                                    {
                                        _swallowPendingKeyUp = true;
                                        long hwndVal = Interlocked.Read(ref _notifyHwndVal);
                                        if (hwndVal != 0)
                                        {
                                            Native.PostMessage(new IntPtr(hwndVal), Native.WM_APP_PHYSICAL_UNLOCK, IntPtr.Zero, IntPtr.Zero);
                                        }
                                    }
                                    return (IntPtr)1;
                                }
                            }
                        }
                    }
                }
            }
            return Native.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        public void Dispose()
        {
            Stop();
        }
    }

    internal class Config
    {
        public DetectMode Mode = DetectMode.ToDeskAuto;
        public DisplayMode Display = DisplayMode.Black;
        public string ImagePath = string.Empty;
        public ImageFitMode ImageFit = ImageFitMode.Fill;
        public string LockText = "系统已锁定 · 请勿操作";
        public int DetectDelayMs = 1000;
        public int RestoreDelayMs = 2000;

        public List<string> Processes = new List<string>();
        public List<string> WindowKeywords = new List<string>();
        public List<string> WindowClasses = new List<string>();

        public bool AutoStart = false;
        public bool LearnMode = false;
        public bool ShowPanelOnStart = true;
        public bool HideCursor = true;

        public bool WheelFixEnabled = true;
        public WheelFilterPreset WheelFixPreset = WheelFilterPreset.Standard;
        public bool WheelFixOnlyInjected = true;

        public uint HotkeyModifiers = Native.MOD_CONTROL | Native.MOD_ALT;
        public uint HotkeyKey = (uint)Keys.B;

        public uint UnlockHotkeyKey = (uint)Keys.F9;
        public bool UnlockPhysicalOnly = true;
        public uint LockHotkeyModifiers = Native.MOD_CONTROL | Native.MOD_ALT;
        public uint LockHotkeyKey = (uint)Keys.L;

        public static string NormalizeProc(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            s = s.Trim().ToLowerInvariant();
            if (s.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring(0, s.Length - 4);
            }
            return s;
        }

        public static bool ProcessMatches(string processName, string target)
        {
            return NormalizeProc(processName) == NormalizeProc(target);
        }

        public static Config CreateDefault()
        {
            Config c = new Config();
            c.Processes.Add("ToDesk.exe");
            c.Processes.Add("SunloginClient.exe");
            c.Processes.Add("RustDesk.exe");
            c.WindowKeywords.Add("远程控制");
            c.WindowClasses.Add("TODESK_CLIENT");
            return c;
        }

        public static Config Load(string path)
        {
            if (!File.Exists(path))
            {
                return CreateDefault();
            }

            Config c = new Config();
            bool sawProcessKey = false;
            bool sawKeywordKey = false;
            bool sawClassKey = false;

            foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line[0] == '#' || line[0] == ';') continue;
                int idx = line.IndexOf('=');
                if (idx < 0) continue;

                string key = line.Substring(0, idx).Trim();
                string val = line.Substring(idx + 1).Trim();

                switch (key.ToLowerInvariant())
                {
                    case "mode":
                        if (val.Equals("todeskauto", StringComparison.OrdinalIgnoreCase)) c.Mode = DetectMode.ToDeskAuto;
                        else if (val.Equals("window", StringComparison.OrdinalIgnoreCase)) c.Mode = DetectMode.Window;
                        else if (val.Equals("process", StringComparison.OrdinalIgnoreCase)) c.Mode = DetectMode.Process;
                        else c.Mode = DetectMode.Manual;
                        break;
                    case "displaymode":
                    case "blackscreenmethod":
                        if (val.Equals("image", StringComparison.OrdinalIgnoreCase)) c.Display = DisplayMode.Image;
                        else if (val.Equals("lockscreen", StringComparison.OrdinalIgnoreCase)) c.Display = DisplayMode.LockScreen;
                        else if (val.Equals("monitoroff", StringComparison.OrdinalIgnoreCase)) c.Display = DisplayMode.MonitorOff;
                        else c.Display = DisplayMode.Black;
                        break;
                    case "imagepath":
                        c.ImagePath = val;
                        break;
                    case "imagefit":
                        if (val.Equals("fit", StringComparison.OrdinalIgnoreCase)) c.ImageFit = ImageFitMode.Fit;
                        else if (val.Equals("stretch", StringComparison.OrdinalIgnoreCase)) c.ImageFit = ImageFitMode.Stretch;
                        else c.ImageFit = ImageFitMode.Fill;
                        break;
                    case "locktext":
                        if (val.Length > 0) c.LockText = val;
                        break;
                    case "detectdelayms":
                        int dd;
                        if (int.TryParse(val, out dd) && dd >= 0 && dd <= 60000) c.DetectDelayMs = dd;
                        break;
                    case "restoredelayms":
                        int rd;
                        if (int.TryParse(val, out rd) && rd >= 0 && rd <= 60000) c.RestoreDelayMs = rd;
                        break;
                    case "process":
                        sawProcessKey = true;
                        if (val.Length > 0) c.Processes.Add(val);
                        break;
                    case "windowkeyword":
                        sawKeywordKey = true;
                        if (val.Length > 0) c.WindowKeywords.Add(val);
                        break;
                    case "windowclass":
                        sawClassKey = true;
                        if (val.Length > 0) c.WindowClasses.Add(val);
                        break;
                    case "autostart":
                        c.AutoStart = ParseBool(val);
                        break;
                    case "learnmode":
                        c.LearnMode = ParseBool(val);
                        break;
                    case "showpanelonstart":
                        c.ShowPanelOnStart = ParseBool(val);
                        break;
                    case "hidecursor":
                        c.HideCursor = ParseBool(val);
                        break;
                    case "wheelfixenabled":
                        c.WheelFixEnabled = ParseBool(val);
                        break;
                    case "wheelfixpreset":
                        c.WheelFixPreset = WheelFilterProfile.ParsePreset(val);
                        break;
                    case "wheelfixonlyinjected":
                        c.WheelFixOnlyInjected = ParseBool(val);
                        break;
                    case "unlockphysicalonly":
                        c.UnlockPhysicalOnly = ParseBool(val);
                        break;
                    case "hotkey":
                        if (val.Length == 0)
                        {
                            c.HotkeyModifiers = 0;
                            c.HotkeyKey = 0;
                        }
                        else
                        {
                            ParseHotkey(val, c);
                        }
                        break;
                    case "unlockhotkey":
                        if (val.Length == 0)
                        {
                            c.UnlockHotkeyKey = 0;
                        }
                        else
                        {
                            uint uMods;
                            uint uKey;
                            if (TryParseHotkey(val, out uMods, out uKey) && uKey != 0 && uMods == 0)
                            {
                                c.UnlockHotkeyKey = uKey;
                            }
                        }
                        break;
                    case "lockhotkey":
                        if (val.Length == 0)
                        {
                            c.LockHotkeyModifiers = 0;
                            c.LockHotkeyKey = 0;
                        }
                        else
                        {
                            uint lMods;
                            uint lKey;
                            if (TryParseHotkey(val, out lMods, out lKey) && lKey != 0 && lMods != 0)
                            {
                                c.LockHotkeyModifiers = lMods;
                                c.LockHotkeyKey = lKey;
                            }
                        }
                        break;
                }
            }

            if (!sawProcessKey)
            {
                c.Processes.Add("ToDesk.exe");
                c.Processes.Add("SunloginClient.exe");
                c.Processes.Add("RustDesk.exe");
            }
            if (!sawKeywordKey && !sawClassKey)
            {
                c.WindowKeywords.Add("远程控制");
                c.WindowClasses.Add("TODESK_CLIENT");
            }

            return c;
        }

        private static bool ParseBool(string val)
        {
            return val.Equals("1") || val.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        public static bool TryParseHotkey(string val, out uint outMods, out uint outKey)
        {
            outMods = 0;
            outKey = 0;
            if (string.IsNullOrEmpty(val)) return false;

            string[] parts = val.Split('+');
            uint mods = 0;
            uint key = 0;
            foreach (string rawPart in parts)
            {
                string t = rawPart.Trim();
                if (t.Length == 0) continue;
                if (t.Equals("control", StringComparison.OrdinalIgnoreCase) || t.Equals("ctrl", StringComparison.OrdinalIgnoreCase))
                    mods |= Native.MOD_CONTROL;
                else if (t.Equals("alt", StringComparison.OrdinalIgnoreCase))
                    mods |= Native.MOD_ALT;
                else if (t.Equals("shift", StringComparison.OrdinalIgnoreCase))
                    mods |= Native.MOD_SHIFT;
                else if (t.Equals("win", StringComparison.OrdinalIgnoreCase))
                    mods |= Native.MOD_WIN;
                else
                    key = KeyFromString(t);
            }

            if (key != 0)
            {
                outMods = mods;
                outKey = key;
                return true;
            }
            return false;
        }

        private static void ParseHotkey(string val, Config c)
        {
            uint mods;
            uint key;
            if (TryParseHotkey(val, out mods, out key))
            {
                c.HotkeyModifiers = mods;
                c.HotkeyKey = key;
            }
        }

        public static bool IsModifierKey(Keys k)
        {
            if (k == Keys.Control || k == Keys.Shift || k == Keys.Alt)
            {
                return true;
            }
            Keys code = k & Keys.KeyCode;
            return code == Keys.None
                || code == Keys.ControlKey
                || code == Keys.LControlKey
                || code == Keys.RControlKey
                || code == Keys.ShiftKey
                || code == Keys.LShiftKey
                || code == Keys.RShiftKey
                || code == Keys.Menu
                || code == Keys.LMenu
                || code == Keys.RMenu
                || code == Keys.LWin
                || code == Keys.RWin
                || code == Keys.Packet;
        }

        private static uint KeyFromString(string t)
        {
            if (string.IsNullOrEmpty(t)) return 0;

            if (t.Length == 1)
            {
                char ch = char.ToUpperInvariant(t[0]);
                if (ch >= 'A' && ch <= 'Z') return (uint)ch;
                if (ch >= '0' && ch <= '9') return (uint)ch;
                switch (t[0])
                {
                    case '~':
                    case '`': return (uint)Keys.Oemtilde;
                    case '-': return (uint)Keys.OemMinus;
                    case '=': return (uint)Keys.Oemplus;
                    case '[': return (uint)Keys.OemOpenBrackets;
                    case ']': return (uint)Keys.OemCloseBrackets;
                    case '\\': return (uint)Keys.OemPipe;
                    case ';': return (uint)Keys.OemSemicolon;
                    case '\'': return (uint)Keys.OemQuotes;
                    case ',': return (uint)Keys.Oemcomma;
                    case '.': return (uint)Keys.OemPeriod;
                    case '/': return (uint)Keys.OemQuestion;
                }
            }

            if (t.Length == 2 && (t[0] == 'D' || t[0] == 'd') && t[1] >= '0' && t[1] <= '9')
            {
                return (uint)t[1];
            }

            if (t.StartsWith("F", StringComparison.OrdinalIgnoreCase) && t.Length > 1)
            {
                int n;
                if (int.TryParse(t.Substring(1), out n) && n >= 1 && n <= 24)
                {
                    return (uint)((int)Keys.F1 + n - 1);
                }
            }

            switch (t.ToLowerInvariant())
            {
                case "esc":
                case "escape": return (uint)Keys.Escape;
                case "space":
                case "spacebar": return (uint)Keys.Space;
                case "enter":
                case "return": return (uint)Keys.Return;
                case "tab": return (uint)Keys.Tab;
                case "back":
                case "backspace": return (uint)Keys.Back;
                case "ins":
                case "insert": return (uint)Keys.Insert;
                case "del":
                case "delete": return (uint)Keys.Delete;
                case "home": return (uint)Keys.Home;
                case "end": return (uint)Keys.End;
                case "pgup":
                case "pageup":
                case "prior": return (uint)Keys.PageUp;
                case "pgdn":
                case "pagedown":
                case "next": return (uint)Keys.PageDown;
                case "pause":
                case "break": return (uint)Keys.Pause;
                case "scroll":
                case "scrolllock": return (uint)Keys.Scroll;
                case "capslock":
                case "capital": return (uint)Keys.CapsLock;
                case "numlock": return (uint)Keys.NumLock;
                case "oemtilde":
                case "oem3": return (uint)Keys.Oemtilde;
            }

            if (!char.IsDigit(t[0]) && t[0] != '-' && t[0] != '+')
            {
                Keys parsed;
                if (Enum.TryParse<Keys>(t, true, out parsed))
                {
                    Keys code = parsed & Keys.KeyCode;
                    int vk = (int)code;
                    if (vk >= 1 && vk <= 254 && !IsModifierKey(parsed))
                    {
                        return (uint)vk;
                    }
                }
            }

            return 0;
        }

        public static string FormatHotkeyString(uint mods, uint vk)
        {
            if (vk == 0) return string.Empty;
            List<string> parts = new List<string>();
            if ((mods & Native.MOD_CONTROL) != 0) parts.Add("Control");
            if ((mods & Native.MOD_ALT) != 0) parts.Add("Alt");
            if ((mods & Native.MOD_SHIFT) != 0) parts.Add("Shift");
            if ((mods & Native.MOD_WIN) != 0) parts.Add("Win");

            Keys k = (Keys)vk;
            string keyStr;
            if (vk >= (uint)Keys.D0 && vk <= (uint)Keys.D9)
            {
                keyStr = ((char)vk).ToString();
            }
            else if (k == Keys.Escape) keyStr = "Escape";
            else if (k == Keys.Scroll) keyStr = "Scroll";
            else if (k == Keys.Pause) keyStr = "Pause";
            else if (k == Keys.PageUp) keyStr = "PageUp";
            else if (k == Keys.PageDown) keyStr = "PageDown";
            else if (k == Keys.Oemtilde) keyStr = "Oemtilde";
            else keyStr = k.ToString();

            parts.Add(keyStr);
            return string.Join("+", parts.ToArray());
        }

        public static string FormatHotkeyDisplayString(uint mods, uint vk)
        {
            if (vk == 0) return "未设置";
            List<string> parts = new List<string>();
            if ((mods & Native.MOD_CONTROL) != 0) parts.Add("Ctrl");
            if ((mods & Native.MOD_ALT) != 0) parts.Add("Alt");
            if ((mods & Native.MOD_SHIFT) != 0) parts.Add("Shift");
            if ((mods & Native.MOD_WIN) != 0) parts.Add("Win");

            Keys k = (Keys)vk;
            string keyStr;
            if (vk >= (uint)Keys.D0 && vk <= (uint)Keys.D9)
            {
                keyStr = ((char)vk).ToString();
            }
            else if (vk >= (uint)Keys.NumPad0 && vk <= (uint)Keys.NumPad9)
            {
                keyStr = "Num" + (vk - (uint)Keys.NumPad0).ToString();
            }
            else
            {
                switch (k)
                {
                    case Keys.Escape: keyStr = "Esc"; break;
                    case Keys.Scroll: keyStr = "ScrollLock"; break;
                    case Keys.Capital: keyStr = "CapsLock"; break;
                    case Keys.Back: keyStr = "Backspace"; break;
                    case Keys.Return: keyStr = "Enter"; break;
                    case Keys.PageUp: keyStr = "PageUp"; break;
                    case Keys.PageDown: keyStr = "PageDown"; break;
                    case Keys.Oemtilde: keyStr = "~"; break;
                    case Keys.OemMinus: keyStr = "-"; break;
                    case Keys.Oemplus: keyStr = "="; break;
                    case Keys.OemOpenBrackets: keyStr = "["; break;
                    case Keys.OemCloseBrackets: keyStr = "]"; break;
                    case Keys.OemPipe: keyStr = "\\"; break;
                    case Keys.OemSemicolon: keyStr = ";"; break;
                    case Keys.OemQuotes: keyStr = "'"; break;
                    case Keys.Oemcomma: keyStr = ","; break;
                    case Keys.OemPeriod: keyStr = "."; break;
                    case Keys.OemQuestion: keyStr = "/"; break;
                    default: keyStr = k.ToString(); break;
                }
            }

            parts.Add(keyStr);
            return string.Join("+", parts.ToArray());
        }

        public string FormatHotkey()
        {
            return FormatHotkeyString(HotkeyModifiers, HotkeyKey);
        }

        public string FormatHotkeyDisplay()
        {
            return FormatHotkeyDisplayString(HotkeyModifiers, HotkeyKey);
        }

        public string FormatUnlockHotkey()
        {
            return FormatHotkeyString(0, UnlockHotkeyKey);
        }

        public string FormatUnlockHotkeyDisplay()
        {
            return FormatHotkeyDisplayString(0, UnlockHotkeyKey);
        }

        public string FormatLockHotkey()
        {
            return FormatHotkeyString(LockHotkeyModifiers, LockHotkeyKey);
        }

        public string FormatLockHotkeyDisplay()
        {
            return FormatHotkeyDisplayString(LockHotkeyModifiers, LockHotkeyKey);
        }

        public string ResolveImagePath(string baseDir)
        {
            if (string.IsNullOrEmpty(ImagePath)) return string.Empty;
            string p = ImagePath.Trim().Trim('"');
            if (p.Length == 0) return string.Empty;
            if (Path.IsPathRooted(p)) return p;
            return Path.Combine(baseDir, p);
        }

        public void Save(string path)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# =======================================================");
            sb.AppendLine("# ToDesk MOD+ 配置文件（UTF-8）");
            sb.AppendLine("# =======================================================");
            sb.AppendLine("# 检测模式：ToDeskAuto(ToDesk智能自动,推荐) / Window(窗口规则) / Process(进程) / Manual(手动)");
            sb.AppendLine("Mode=" + Mode.ToString());
            sb.AppendLine();
            sb.AppendLine("# 遮罩显示模式：Black(纯黑屏) / Image(自定义伪装图片) / LockScreen(假锁屏) / MonitorOff(关闭物理显示器)");
            sb.AppendLine("DisplayMode=" + Display.ToString());
            sb.AppendLine();
            sb.AppendLine("# 自定义伪装图片路径（支持相对路径如 mask.png 或完整路径）");
            sb.AppendLine("ImagePath=" + (ImagePath ?? string.Empty));
            sb.AppendLine();
            sb.AppendLine("# 图片填充方式：Fill(等比裁剪铺满,无黑边) / Fit(等比居中) / Stretch(拉伸铺满)");
            sb.AppendLine("ImageFit=" + ImageFit.ToString());
            sb.AppendLine();
            sb.AppendLine("# 假锁屏模式底部提示文字");
            sb.AppendLine("LockText=" + (LockText ?? string.Empty));
            sb.AppendLine();
            sb.AppendLine("# 检测到远控连接后延迟开启毫秒数 / 断开后延迟恢复毫秒数");
            sb.AppendLine("DetectDelayMs=" + DetectDelayMs);
            sb.AppendLine("RestoreDelayMs=" + RestoreDelayMs);
            sb.AppendLine();
            sb.AppendLine("# 监视的进程名（Process 模式 / 学习模式使用，可多行）");
            if (Processes.Count == 0)
            {
                sb.AppendLine("Process=");
            }
            else
            {
                foreach (string p in Processes) sb.AppendLine("Process=" + p);
            }
            sb.AppendLine();
            sb.AppendLine("# 窗口标题关键字（Window 模式使用，可多行）");
            if (WindowKeywords.Count == 0)
            {
                sb.AppendLine("WindowKeyword=");
            }
            else
            {
                foreach (string k in WindowKeywords) sb.AppendLine("WindowKeyword=" + k);
            }
            sb.AppendLine();
            sb.AppendLine("# 窗口类名关键字（Window 模式使用，可多行）");
            if (WindowClasses.Count == 0)
            {
                sb.AppendLine("WindowClass=");
            }
            else
            {
                foreach (string wc in WindowClasses) sb.AppendLine("WindowClass=" + wc);
            }
            sb.AppendLine();
            sb.AppendLine("# 开机自启：1 / 0");
            sb.AppendLine("AutoStart=" + (AutoStart ? "1" : "0"));
            sb.AppendLine("# 学习模式（窗口侦探）：1 / 0");
            sb.AppendLine("LearnMode=" + (LearnMode ? "1" : "0"));
            sb.AppendLine("# 启动时显示远控端控制面板：1 / 0");
            sb.AppendLine("ShowPanelOnStart=" + (ShowPanelOnStart ? "1" : "0"));
            sb.AppendLine("# 防窥开启时隐藏本机物理鼠标（不影响远控端）：1 / 0");
            sb.AppendLine("HideCursor=" + (HideCursor ? "1" : "0"));
            sb.AppendLine();
            sb.AppendLine("# 全局热键 - 开/关切换（例如 Control+Alt+B，留空禁用）");
            sb.AppendLine("Hotkey=" + FormatHotkey());
            sb.AppendLine("# 一键解开黑屏热键 - 单个按键（仅黑屏/防窥开启时生效，例如 F9，留空禁用）");
            sb.AppendLine("UnlockHotkey=" + FormatUnlockHotkey());
            sb.AppendLine("# 单键解开黑屏仅限本机物理键盘（防止平板/手机远控键盘误触）：1 / 0");
            sb.AppendLine("UnlockPhysicalOnly=" + (UnlockPhysicalOnly ? "1" : "0"));
            sb.AppendLine("# 一键锁定黑屏热键 - 联合按键（例如 Control+Alt+L，留空禁用）");
            sb.AppendLine("LockHotkey=" + FormatLockHotkey());
            sb.AppendLine();
            sb.AppendLine("# 远控鼠标滚轮防回跳（默认开启）：1 / 0");
            sb.AppendLine("WheelFixEnabled=" + (WheelFixEnabled ? "1" : "0"));
            sb.AppendLine("# 滚轮防回跳强度：Auto(自适应P90) / Standard(均衡,推荐) / Fast(极速,2格反滚) / Strong(强力)");
            sb.AppendLine("WheelFixPreset=" + WheelFilterProfile.FromPreset(WheelFixPreset).Key);
            sb.AppendLine("# 滚轮过滤范围：1=仅远控注入滚轮(推荐,不影响本机鼠标) / 0=全部滚轮");
            sb.AppendLine("WheelFixOnlyInjected=" + (WheelFixOnlyInjected ? "1" : "0"));

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }
    }

    internal static class ImageLoader
    {
        public static Bitmap LoadNonLockingBitmap(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return null;
            }
            byte[] bytes = File.ReadAllBytes(filePath);
            using (MemoryStream ms = new MemoryStream(bytes))
            using (Image raw = Image.FromStream(ms))
            {
                Bitmap bmp = new Bitmap(raw.Width, raw.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.DrawImage(raw, 0, 0, raw.Width, raw.Height);
                }
                return bmp;
            }
        }

        public static void DrawFittedImage(Graphics g, Image img, Rectangle destBounds, ImageFitMode fit)
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;

            if (fit == ImageFitMode.Stretch)
            {
                g.DrawImage(img, destBounds);
                return;
            }

            float imgW = img.Width;
            float imgH = img.Height;
            float dstW = destBounds.Width;
            float dstH = destBounds.Height;
            if (imgW <= 0 || imgH <= 0 || dstW <= 0 || dstH <= 0) return;

            float ratioX = dstW / imgW;
            float ratioY = dstH / imgH;

            if (fit == ImageFitMode.Fit)
            {
                float scale = Math.Min(ratioX, ratioY);
                int w = (int)Math.Round(imgW * scale);
                int h = (int)Math.Round(imgH * scale);
                int x = destBounds.X + (destBounds.Width - w) / 2;
                int y = destBounds.Y + (destBounds.Height - h) / 2;
                g.DrawImage(img, new Rectangle(x, y, w, h));
            }
            else
            {
                float scale = Math.Max(ratioX, ratioY);
                float cropW = dstW / scale;
                float cropH = dstH / scale;
                float srcX = (imgW - cropW) / 2f;
                float srcY = (imgH - cropH) / 2f;
                g.DrawImage(img, destBounds, new RectangleF(srcX, srcY, cropW, cropH), GraphicsUnit.Pixel);
            }
        }
    }

    internal class CursorHider : IDisposable
    {
        private bool magInitialized = false;
        private bool cursorHidden = false;

        private bool EnsureInit()
        {
            if (magInitialized) return true;
            try
            {
                magInitialized = Native.MagInitialize();
            }
            catch
            {
                magInitialized = false;
            }
            return magInitialized;
        }

        public bool Hide()
        {
            if (!EnsureInit()) return false;
            try
            {
                bool ok = Native.MagShowSystemCursor(false);
                if (ok) cursorHidden = true;
                return ok;
            }
            catch
            {
                return false;
            }
        }

        public void KeepHidden()
        {
            if (!magInitialized || !cursorHidden) return;
            try
            {
                Native.MagShowSystemCursor(false);
            }
            catch
            {
            }
        }

        public void Show()
        {
            if (!magInitialized || !cursorHidden) return;
            try
            {
                Native.MagShowSystemCursor(true);
            }
            catch
            {
            }
            cursorHidden = false;
        }

        public void Dispose()
        {
            Show();
            if (magInitialized)
            {
                try
                {
                    Native.MagUninitialize();
                }
                catch
                {
                }
                magInitialized = false;
            }
        }
    }

    internal class OverlayForm : Form
    {
        private Rectangle targetBounds;
        private DisplayMode displayMode = DisplayMode.Black;
        private ImageFitMode imageFit = ImageFitMode.Fill;
        private Image customImage;
        private Image wallpaperImage;
        private string lockText = "系统已锁定 · 请勿操作";
        private int lastForceTopTick = 0;
        private bool retopQueued = false;
        private HashSet<IntPtr> siblingOverlays;

        public OverlayForm(Rectangle monitorBounds)
        {
            this.targetBounds = monitorBounds;
            this.AutoScaleMode = AutoScaleMode.None;
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.Manual;
            this.TopMost = true;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.Bounds = monitorBounds;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_TOPMOST
                            | Native.WS_EX_TRANSPARENT
                            | Native.WS_EX_TOOLWINDOW
                            | Native.WS_EX_LAYERED
                            | Native.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_DPICHANGED)
            {
                // 保持物理像素坐标，禁止系统跨屏 DPI 自动缩放覆盖层
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
            if (m.Msg == Native.WM_WINDOWPOSCHANGED)
            {
                if (this.Visible && !retopQueued && unchecked(Environment.TickCount - lastForceTopTick) >= 40
                    && Native.HasVisibleSameBandWindowAbove(this.Handle, siblingOverlays))
                {
                    retopQueued = true;
                    this.BeginInvoke(new MethodInvoker(delegate
                    {
                        retopQueued = false;
                        if (!this.IsDisposed && this.IsHandleCreated && this.Visible)
                        {
                            ForceTopMost(false, siblingOverlays);
                        }
                    }));
                }
            }
        }

        public void SetContent(DisplayMode mode, Image customImg, ImageFitMode fit, Image wallpaperImg, string lockMsg)
        {
            this.displayMode = mode;
            this.customImage = customImg;
            this.imageFit = fit;
            this.wallpaperImage = wallpaperImg;
            this.lockText = lockMsg ?? string.Empty;
            if (this.IsHandleCreated && this.Visible)
            {
                this.Invalidate();
            }
        }

        public void UpdateBoundsRect(Rectangle monitorBounds)
        {
            this.targetBounds = monitorBounds;
            if (this.IsHandleCreated)
            {
                Native.SetWindowPos(this.Handle, Native.HWND_TOPMOST,
                    targetBounds.Left, targetBounds.Top, targetBounds.Width, targetBounds.Height,
                    Native.SWP_NOACTIVATE);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyCaptureProtectionAndBounds();
        }

        public void ApplyCaptureProtectionAndBounds()
        {
            if (!this.IsHandleCreated) return;
            Native.SetWindowDisplayAffinity(this.Handle, Native.WDA_EXCLUDEFROMCAPTURE);
            Native.SetLayeredWindowAttributes(this.Handle, 0, 255, Native.LWA_ALPHA);
            Native.SetWindowPos(this.Handle, Native.HWND_TOPMOST,
                targetBounds.Left, targetBounds.Top, targetBounds.Width, targetBounds.Height,
                Native.SWP_NOACTIVATE);
            lastForceTopTick = Environment.TickCount;
        }

        public void SetSiblingOverlays(HashSet<IntPtr> siblings)
        {
            this.siblingOverlays = siblings;
        }

        public void ForceTopMost()
        {
            ForceTopMost(true, siblingOverlays);
        }

        public void ForceTopMost(bool forceUnconditional, HashSet<IntPtr> siblings)
        {
            if (siblings != null)
            {
                this.siblingOverlays = siblings;
            }
            if (!this.IsHandleCreated || !this.Visible) return;
            if (!forceUnconditional && !Native.HasVisibleSameBandWindowAbove(this.Handle, siblingOverlays))
            {
                return;
            }
            Native.SetWindowPos(this.Handle, Native.HWND_TOPMOST,
                targetBounds.Left, targetBounds.Top, targetBounds.Width, targetBounds.Height,
                Native.SWP_NOACTIVATE);
            lastForceTopTick = Environment.TickCount;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);
            g.Clear(Color.Black);

            if (displayMode == DisplayMode.Image)
            {
                if (customImage != null)
                {
                    ImageLoader.DrawFittedImage(g, customImage, rect, imageFit);
                }
                return;
            }

            if (displayMode == DisplayMode.LockScreen)
            {
                if (wallpaperImage != null)
                {
                    ImageLoader.DrawFittedImage(g, wallpaperImage, rect, ImageFitMode.Fill);
                    using (SolidBrush dim = new SolidBrush(Color.FromArgb(115, 0, 0, 0)))
                    {
                        g.FillRectangle(dim, rect);
                    }
                }
                else
                {
                    using (LinearGradientBrush grad = new LinearGradientBrush(
                        rect,
                        Color.FromArgb(18, 28, 48),
                        Color.FromArgb(10, 14, 24),
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(grad, rect);
                    }
                }

                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                float h = Math.Max(480f, rect.Height);
                float clockPx = Math.Max(48f, h * 0.095f);
                float datePx = Math.Max(18f, h * 0.025f);
                float tipPx = Math.Max(14f, h * 0.017f);

                DateTime now = DateTime.Now;
                string timeText = now.ToString("HH:mm");
                string dateText = now.ToString("M月d日 dddd", new CultureInfo("zh-CN"));

                using (Font clockFont = CreateBestFont("Microsoft YaHei UI Light", "Microsoft YaHei UI", clockPx))
                using (Font dateFont = CreateBestFont("Microsoft YaHei UI", "Segoe UI", datePx))
                using (Font tipFont = CreateBestFont("Microsoft YaHei UI", "Segoe UI", tipPx))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Near;

                    RectangleF clockRect = new RectangleF(0, h * 0.14f, rect.Width, clockPx * 1.4f);
                    RectangleF dateRect = new RectangleF(0, h * 0.14f + clockPx * 1.15f, rect.Width, datePx * 1.8f);
                    RectangleF tipRect = new RectangleF(0, h * 0.85f, rect.Width, tipPx * 2.2f);

                    using (SolidBrush shadow = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                    {
                        g.DrawString(timeText, clockFont, shadow, new RectangleF(clockRect.X, clockRect.Y + 2, clockRect.Width, clockRect.Height), sf);
                        g.DrawString(dateText, dateFont, shadow, new RectangleF(dateRect.X, dateRect.Y + 2, dateRect.Width, dateRect.Height), sf);
                    }

                    g.DrawString(timeText, clockFont, Brushes.White, clockRect, sf);
                    using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(230, 240, 245, 255)))
                    {
                        g.DrawString(dateText, dateFont, subBrush, dateRect, sf);
                    }
                    if (!string.IsNullOrEmpty(lockText))
                    {
                        using (SolidBrush tipBrush = new SolidBrush(Color.FromArgb(185, 225, 230, 240)))
                        {
                            g.DrawString(lockText, tipFont, tipBrush, tipRect, sf);
                        }
                    }
                }
            }
        }

        private static Font CreateBestFont(string preferred, string fallback, float pixelSize)
        {
            try
            {
                return new Font(preferred, pixelSize, FontStyle.Regular, GraphicsUnit.Pixel);
            }
            catch
            {
                return new Font(fallback, pixelSize, FontStyle.Regular, GraphicsUnit.Pixel);
            }
        }
    }

    internal class OverlayManager : IDisposable
    {
        private List<OverlayForm> overlays = new List<OverlayForm>();
        private HashSet<IntPtr> overlayHandles = new HashSet<IntPtr>();
        private Bitmap customBitmap;
        private Bitmap wallpaperBitmap;
        private string loadedCustomPath = string.Empty;
        private string loadedWallpaperPath = string.Empty;
        private bool isShowing = false;

        public OverlayManager()
        {
            RebuildMonitors();
        }

        public void RebuildMonitors()
        {
            List<Rectangle> rects = Native.GetPhysicalMonitorRects();
            bool wasShowing = isShowing;

            foreach (OverlayForm f in overlays)
            {
                try
                {
                    f.Hide();
                    f.Dispose();
                }
                catch
                {
                }
            }
            overlays.Clear();

            foreach (Rectangle r in rects)
            {
                overlays.Add(new OverlayForm(r));
            }

            if (wasShowing)
            {
                ShowAll();
            }
        }

        public bool ReloadResources(Config config, string baseDir, out string errorMsg)
        {
            errorMsg = string.Empty;
            bool ok = true;

            if (config.Display == DisplayMode.Image)
            {
                string path = config.ResolveImagePath(baseDir);
                if (!string.Equals(path, loadedCustomPath, StringComparison.OrdinalIgnoreCase) || customBitmap == null)
                {
                    DisposeBitmap(ref customBitmap);
                    loadedCustomPath = string.Empty;
                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        try
                        {
                            customBitmap = ImageLoader.LoadNonLockingBitmap(path);
                            loadedCustomPath = path;
                        }
                        catch (Exception ex)
                        {
                            errorMsg = "加载自定义图片失败：" + ex.Message;
                            ok = false;
                        }
                    }
                    else if (!string.IsNullOrEmpty(path))
                    {
                        errorMsg = "找不到自定义图片：" + path;
                        ok = false;
                    }
                }
            }

            if (config.Display == DisplayMode.LockScreen)
            {
                string wp = Native.GetDesktopWallpaperPath();
                if (!string.Equals(wp, loadedWallpaperPath, StringComparison.OrdinalIgnoreCase))
                {
                    DisposeBitmap(ref wallpaperBitmap);
                    loadedWallpaperPath = wp;
                    if (!string.IsNullOrEmpty(wp) && File.Exists(wp))
                    {
                        try
                        {
                            wallpaperBitmap = ImageLoader.LoadNonLockingBitmap(wp);
                        }
                        catch
                        {
                            wallpaperBitmap = null;
                        }
                    }
                }
            }

            ApplyContent(config);
            return ok;
        }

        public void ApplyContent(Config config)
        {
            foreach (OverlayForm f in overlays)
            {
                f.SetContent(config.Display, customBitmap, config.ImageFit, wallpaperBitmap, config.LockText);
            }
        }

        private void RefreshOverlayHandles()
        {
            overlayHandles.Clear();
            foreach (OverlayForm f in overlays)
            {
                if (f.IsHandleCreated)
                {
                    overlayHandles.Add(f.Handle);
                }
            }
            foreach (OverlayForm f in overlays)
            {
                f.SetSiblingOverlays(overlayHandles);
            }
        }

        public void ShowAll()
        {
            isShowing = true;
            foreach (OverlayForm f in overlays)
            {
                if (!f.Visible)
                {
                    f.Show();
                }
                f.ApplyCaptureProtectionAndBounds();
                f.Invalidate();
            }
            RefreshOverlayHandles();
        }

        public void HideAll()
        {
            isShowing = false;
            foreach (OverlayForm f in overlays)
            {
                if (f.Visible)
                {
                    f.Hide();
                }
            }
        }

        public void EnsureTopMostAll(bool forceUnconditional)
        {
            if (!isShowing) return;
            RefreshOverlayHandles();
            foreach (OverlayForm f in overlays)
            {
                f.ForceTopMost(forceUnconditional, overlayHandles);
            }
        }

        public void ForceTopMostAll()
        {
            EnsureTopMostAll(true);
        }

        public void RefreshClockIfNeeded(DisplayMode mode)
        {
            if (!isShowing || mode != DisplayMode.LockScreen) return;
            foreach (OverlayForm f in overlays)
            {
                if (f.Visible) f.Invalidate();
            }
        }

        private static void DisposeBitmap(ref Bitmap bmp)
        {
            if (bmp != null)
            {
                try { bmp.Dispose(); }
                catch { }
                bmp = null;
            }
        }

        public void Dispose()
        {
            HideAll();
            foreach (OverlayForm f in overlays)
            {
                try { f.Dispose(); }
                catch { }
            }
            overlays.Clear();
            DisposeBitmap(ref customBitmap);
            DisposeBitmap(ref wallpaperBitmap);
        }
    }

    internal static class SessionDetector
    {
        public static bool Evaluate(Config config, bool collectLearnWindows, out string reason, List<string> learnEntries)
        {
            reason = string.Empty;
            if (config.Mode == DetectMode.Manual)
            {
                reason = "手动模式";
                return false;
            }

            Dictionary<int, string> pidNames = BuildProcessNameMap();
            int currentSessionId = Process.GetCurrentProcess().SessionId;

            if (collectLearnWindows)
            {
                CollectLearnWindows(config, pidNames, learnEntries);
            }

            if (config.Mode == DetectMode.ToDeskAuto)
            {
                string winReason;
                if (DetectToDeskWindows(pidNames, out winReason))
                {
                    reason = winReason;
                    return true;
                }

                int sessionCount = CountUserSessionProcesses("ToDesk", currentSessionId);
                if (sessionCount >= 2)
                {
                    reason = "ToDesk 会话进程数=" + sessionCount;
                    return true;
                }

                reason = "ToDesk 空闲";
                return false;
            }

            if (config.Mode == DetectMode.Process)
            {
                foreach (KeyValuePair<int, string> kv in pidNames)
                {
                    foreach (string target in config.Processes)
                    {
                        if (Config.ProcessMatches(kv.Value, target))
                        {
                            reason = "进程:" + kv.Value;
                            return true;
                        }
                    }
                }
                reason = "未检测到目标进程";
                return false;
            }

            // DetectMode.Window
            string matchedWin = DetectCustomWindows(config, pidNames);
            if (!string.IsNullOrEmpty(matchedWin))
            {
                reason = matchedWin;
                return true;
            }
            reason = "未匹配到远控窗口";
            return false;
        }

        private static Dictionary<int, string> BuildProcessNameMap()
        {
            Dictionary<int, string> map = new Dictionary<int, string>();
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        map[p.Id] = p.ProcessName;
                    }
                    catch
                    {
                    }
                    finally
                    {
                        p.Dispose();
                    }
                }
            }
            catch
            {
            }
            return map;
        }

        private static int CountUserSessionProcesses(string targetName, int currentSessionId)
        {
            int count = 0;
            try
            {
                foreach (Process p in Process.GetProcessesByName(targetName))
                {
                    try
                    {
                        if (p.SessionId == currentSessionId)
                        {
                            count++;
                        }
                    }
                    catch
                    {
                    }
                    finally
                    {
                        p.Dispose();
                    }
                }
            }
            catch
            {
            }
            return count;
        }

        private static bool DetectToDeskWindows(Dictionary<int, string> pidNames, out string reason)
        {
            bool found = false;
            string foundDesc = string.Empty;

            Native.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                uint pid;
                Native.GetWindowThreadProcessId(hWnd, out pid);
                string procName;
                if (!pidNames.TryGetValue((int)pid, out procName)) return true;
                if (!Config.ProcessMatches(procName, "ToDesk")) return true;

                StringBuilder clsSb = new StringBuilder(256);
                Native.GetClassName(hWnd, clsSb, clsSb.Capacity);
                string cls = clsSb.ToString();

                StringBuilder titleSb = new StringBuilder(256);
                Native.GetWindowText(hWnd, titleSb, titleSb.Capacity);
                string title = titleSb.ToString();

                if (cls.Equals("TODESK_CLIENT", StringComparison.OrdinalIgnoreCase) ||
                    cls.Equals("ToDesk_Private_Screen", StringComparison.OrdinalIgnoreCase) ||
                    title.Equals("ToDesk_Client", StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    foundDesc = "ToDesk 窗口:" + cls;
                    return false;
                }
                return true;
            }, IntPtr.Zero);

            reason = foundDesc;
            return found;
        }

        private static string DetectCustomWindows(Config config, Dictionary<int, string> pidNames)
        {
            string matched = string.Empty;
            Native.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                StringBuilder titleSb = new StringBuilder(512);
                Native.GetWindowText(hWnd, titleSb, titleSb.Capacity);
                string title = titleSb.ToString();

                StringBuilder clsSb = new StringBuilder(256);
                Native.GetClassName(hWnd, clsSb, clsSb.Capacity);
                string cls = clsSb.ToString();

                if (title.Length == 0 && cls.Length == 0) return true;

                // 如果同时配置了进程列表，优先限制仅匹配受监控进程的窗口；否则全局匹配
                if (config.Processes.Count > 0)
                {
                    uint pid;
                    Native.GetWindowThreadProcessId(hWnd, out pid);
                    string procName;
                    if (!pidNames.TryGetValue((int)pid, out procName)) return true;
                    bool procHit = false;
                    foreach (string target in config.Processes)
                    {
                        if (Config.ProcessMatches(procName, target))
                        {
                            procHit = true;
                            break;
                        }
                    }
                    if (!procHit) return true;
                }

                foreach (string kw in config.WindowKeywords)
                {
                    if (!string.IsNullOrEmpty(kw) &&
                        title.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        matched = "标题:" + title;
                        return false;
                    }
                }

                foreach (string wc in config.WindowClasses)
                {
                    if (!string.IsNullOrEmpty(wc) &&
                        cls.IndexOf(wc, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        matched = "类名:" + cls;
                        return false;
                    }
                }
                return true;
            }, IntPtr.Zero);
            return matched;
        }

        private static void CollectLearnWindows(Config config, Dictionary<int, string> pidNames, List<string> entries)
        {
            if (entries == null) return;
            Native.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
            {
                uint pid;
                Native.GetWindowThreadProcessId(hWnd, out pid);
                string procName;
                if (!pidNames.TryGetValue((int)pid, out procName)) return true;

                bool watched = false;
                foreach (string target in config.Processes)
                {
                    if (Config.ProcessMatches(procName, target))
                    {
                        watched = true;
                        break;
                    }
                }
                if (!watched) return true;

                StringBuilder titleSb = new StringBuilder(512);
                Native.GetWindowText(hWnd, titleSb, titleSb.Capacity);
                string title = titleSb.ToString();

                StringBuilder clsSb = new StringBuilder(256);
                Native.GetClassName(hWnd, clsSb, clsSb.Capacity);
                string cls = clsSb.ToString();

                bool vis = Native.IsWindowVisible(hWnd);
                if (title.Length == 0 && cls.Length == 0) return true;

                entries.Add(string.Format("Proc={0} PID={1} Vis={2} Class=\"{3}\" Title=\"{4}\"",
                    procName, pid, vis, cls, title));
                return true;
            }, IntPtr.Zero);
        }
    }

    internal delegate string HotkeyValidator(uint unlockKey, uint lockMods, uint lockKey, uint toggleMods, uint toggleKey);

    internal static class DpiHelper
    {
        public static float GetScale()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                float scale = g.DpiX / 96f;
                return scale < 1f ? 1f : scale;
            }
        }

        public static int Scale(int logicalPx, float scale)
        {
            return (int)Math.Round(logicalPx * scale);
        }
    }

    internal class HotkeySettingsDialog : Form
    {
        private const int SlotNone = 0;
        private const int SlotUnlock = 1;
        private const int SlotLock = 2;
        private const int SlotToggle = 3;

        private enum FeedbackKind
        {
            Info,
            Warning,
            Error
        }

        private HotkeyValidator validator;
        private float dpiScale = 1f;
        private int recordingSlot = SlotNone;

        private uint unlockKey;
        private uint lockMods;
        private uint lockKey;
        private uint toggleMods;
        private uint toggleKey;

        private TextBox txtUnlock;
        private Button btnRecordUnlock;
        private Button btnClearUnlock;

        private TextBox txtLock;
        private Button btnRecordLock;
        private Button btnClearLock;

        private TextBox txtToggle;
        private Button btnRecordToggle;
        private Button btnClearToggle;

        private Label feedbackLabel;

        public uint UnlockHotkeyKey { get { return unlockKey; } }
        public uint LockHotkeyModifiers { get { return lockMods; } }
        public uint LockHotkeyKey { get { return lockKey; } }
        public uint ToggleHotkeyModifiers { get { return toggleMods; } }
        public uint ToggleHotkeyKey { get { return toggleKey; } }

        private int S(int logicalPx)
        {
            return DpiHelper.Scale(logicalPx, dpiScale);
        }

        public HotkeySettingsDialog(Config currentConfig, HotkeyValidator validator)
        {
            this.validator = validator;
            this.unlockKey = currentConfig.UnlockHotkeyKey;
            this.lockMods = currentConfig.LockHotkeyModifiers;
            this.lockKey = currentConfig.LockHotkeyKey;
            this.toggleMods = currentConfig.HotkeyModifiers;
            this.toggleKey = currentConfig.HotkeyKey;

            this.Text = "快捷键设置 - ToDesk MOD+";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.AutoScaleMode = AutoScaleMode.None;
            this.KeyPreview = true;
            this.ImeMode = ImeMode.Disable;

            dpiScale = DpiHelper.GetScale();
            this.Font = new Font("Microsoft YaHei UI", 9f);
            this.BackColor = Color.FromArgb(248, 249, 251);
            this.ClientSize = new Size(S(460), S(388));

            Label introLabel = new Label();
            introLabel.Location = new Point(S(16), S(14));
            introLabel.Size = new Size(S(428), S(20));
            introLabel.Font = new Font("Microsoft YaHei UI", 8.5f);
            introLabel.ForeColor = Color.FromArgb(80, 88, 100);
            introLabel.Text = "点击「录键」后直接按下目标按键；可点击「清除」留空禁用。";
            this.Controls.Add(introLabel);

            CreateHotkeyRow(
                SlotUnlock,
                44,
                "1. 一键解开黑屏（单个按键）",
                "仅本机物理键盘在防窥开启时生效，平板/手机远控打字不误触",
                out txtUnlock,
                out btnRecordUnlock,
                out btnClearUnlock);

            CreateHotkeyRow(
                SlotLock,
                128,
                "2. 一键再锁定黑屏（联合按键）",
                "需至少含 Ctrl / Alt / Shift / Win 之一，按下后立即锁定黑屏",
                out txtLock,
                out btnRecordLock,
                out btnClearLock);

            CreateHotkeyRow(
                SlotToggle,
                212,
                "3. 总开关热键（开/关切换）",
                "需含修饰键，随时在开启与恢复之间切换",
                out txtToggle,
                out btnRecordToggle,
                out btnClearToggle);

            feedbackLabel = new Label();
            feedbackLabel.Location = new Point(S(16), S(294));
            feedbackLabel.Size = new Size(S(428), S(38));
            feedbackLabel.Font = new Font("Microsoft YaHei UI", 8.5f);
            feedbackLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(feedbackLabel);

            Button btnResetDefault = new Button();
            btnResetDefault.Location = new Point(S(16), S(340));
            btnResetDefault.Size = new Size(S(104), S(32));
            btnResetDefault.FlatStyle = FlatStyle.Standard;
            btnResetDefault.Font = new Font("Microsoft YaHei UI", 8.5f);
            btnResetDefault.Text = "恢复默认";
            btnResetDefault.Click += delegate { ResetDefaults(); };

            Button btnSave = new Button();
            btnSave.Location = new Point(S(258), S(340));
            btnSave.Size = new Size(S(92), S(32));
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.BackColor = Color.FromArgb(0, 103, 192);
            btnSave.ForeColor = Color.White;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 82, 158);
            btnSave.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            btnSave.Text = "保存生效";
            btnSave.Click += delegate { SaveAndClose(); };

            Button btnCancel = new Button();
            btnCancel.Location = new Point(S(356), S(340));
            btnCancel.Size = new Size(S(88), S(32));
            btnCancel.FlatStyle = FlatStyle.Standard;
            btnCancel.Font = new Font("Microsoft YaHei UI", 9f);
            btnCancel.Text = "取消";
            btnCancel.Click += delegate
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { btnResetDefault, btnSave, btnCancel });

            RefreshFields();
            SetFeedback("修改后请点击「保存生效」，立即注册到系统热键。", FeedbackKind.Info);
        }

        private void CreateHotkeyRow(int slot, int topY, string title, string note,
            out TextBox box, out Button btnRecord, out Button btnClear)
        {
            Label lblTitle = new Label();
            lblTitle.Location = new Point(S(16), S(topY));
            lblTitle.Size = new Size(S(428), S(20));
            lblTitle.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 36, 46);
            lblTitle.Text = title;

            box = new TextBox();
            box.Location = new Point(S(16), S(topY + 24));
            box.Size = new Size(S(252), S(26));
            box.ReadOnly = true;
            box.TabStop = false;
            box.ImeMode = ImeMode.Disable;
            box.BackColor = Color.White;
            box.ForeColor = Color.FromArgb(24, 30, 42);
            box.TextAlign = HorizontalAlignment.Center;
            box.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);

            btnRecord = new Button();
            btnRecord.Location = new Point(S(276), S(topY + 23));
            btnRecord.Size = new Size(S(86), S(28));
            btnRecord.FlatStyle = FlatStyle.Standard;
            btnRecord.Font = new Font("Microsoft YaHei UI", 8.5f);
            btnRecord.Text = "录键";
            btnRecord.Click += delegate { ToggleRecording(slot); };

            btnClear = new Button();
            btnClear.Location = new Point(S(368), S(topY + 23));
            btnClear.Size = new Size(S(76), S(28));
            btnClear.FlatStyle = FlatStyle.Standard;
            btnClear.Font = new Font("Microsoft YaHei UI", 8.5f);
            btnClear.Text = "清除";
            btnClear.Click += delegate { ClearSlot(slot); };

            Label lblNote = new Label();
            lblNote.Location = new Point(S(16), S(topY + 54));
            lblNote.Size = new Size(S(428), S(18));
            lblNote.Font = new Font("Microsoft YaHei UI", 8f);
            lblNote.ForeColor = Color.FromArgb(105, 114, 126);
            lblNote.Text = note;

            this.Controls.AddRange(new Control[] { lblTitle, box, btnRecord, btnClear, lblNote });
        }

        private void ToggleRecording(int slot)
        {
            if (recordingSlot == slot)
            {
                StopRecording();
                RefreshFields();
                SetFeedback("已取消录键。", FeedbackKind.Info);
                return;
            }
            recordingSlot = slot;
            RefreshFields();
            if (slot == SlotUnlock)
            {
                SetFeedback("正在录制「一键解开黑屏」：请按单个按键（再点「取消录键」退出）。", FeedbackKind.Info);
            }
            else if (slot == SlotLock)
            {
                SetFeedback("正在录制「一键再锁定黑屏」：请按组合键，如 Ctrl+Alt+L（Esc 取消）。", FeedbackKind.Info);
            }
            else
            {
                SetFeedback("正在录制「总开关热键」：请按组合键，如 Ctrl+Alt+B（Esc 取消）。", FeedbackKind.Info);
            }
        }

        private void StopRecording()
        {
            recordingSlot = SlotNone;
        }

        private void ClearSlot(int slot)
        {
            StopRecording();
            if (slot == SlotUnlock) unlockKey = 0;
            else if (slot == SlotLock) { lockMods = 0; lockKey = 0; }
            else if (slot == SlotToggle) { toggleMods = 0; toggleKey = 0; }
            RefreshFields();
            SetFeedback("已清除该快捷键（点击「保存生效」后应用）。", FeedbackKind.Info);
        }

        private void ResetDefaults()
        {
            StopRecording();
            unlockKey = (uint)Keys.F9;
            lockMods = Native.MOD_CONTROL | Native.MOD_ALT;
            lockKey = (uint)Keys.L;
            toggleMods = Native.MOD_CONTROL | Native.MOD_ALT;
            toggleKey = (uint)Keys.B;
            RefreshFields();
            SetFeedback("已恢复默认方案（F9 解锁 / Ctrl+Alt+L 锁定 / Ctrl+Alt+B 切换）。", FeedbackKind.Info);
        }

        private void RefreshFields()
        {
            ApplySlotVisual(SlotUnlock, txtUnlock, btnRecordUnlock, Config.FormatHotkeyDisplayString(0, unlockKey));
            ApplySlotVisual(SlotLock, txtLock, btnRecordLock, Config.FormatHotkeyDisplayString(lockMods, lockKey));
            ApplySlotVisual(SlotToggle, txtToggle, btnRecordToggle, Config.FormatHotkeyDisplayString(toggleMods, toggleKey));
        }

        private void ApplySlotVisual(int slot, TextBox box, Button btnRecord, string text)
        {
            if (recordingSlot == slot)
            {
                box.Text = "请按按键…";
                box.BackColor = Color.FromArgb(232, 243, 255);
                box.ForeColor = Color.FromArgb(0, 82, 158);
                btnRecord.Text = "取消录键";
            }
            else
            {
                box.Text = text;
                box.BackColor = Color.White;
                box.ForeColor = text == "未设置" ? Color.FromArgb(140, 146, 156) : Color.FromArgb(24, 30, 42);
                btnRecord.Text = "录键";
            }
        }

        private void SetFeedback(string message, FeedbackKind kind)
        {
            feedbackLabel.Text = message ?? string.Empty;
            if (kind == FeedbackKind.Error)
            {
                feedbackLabel.ForeColor = Color.FromArgb(196, 43, 28);
            }
            else if (kind == FeedbackKind.Warning)
            {
                feedbackLabel.ForeColor = Color.FromArgb(178, 102, 0);
            }
            else
            {
                feedbackLabel.ForeColor = Color.FromArgb(80, 88, 100);
            }
        }

        private void SaveAndClose()
        {
            StopRecording();
            RefreshFields();

            if (lockKey != 0 && toggleKey != 0 && lockMods == toggleMods && lockKey == toggleKey)
            {
                SetFeedback("「一键再锁定黑屏」与「总开关热键」不能相同，请修改其中一个。", FeedbackKind.Error);
                return;
            }

            if (validator != null)
            {
                string err = validator(unlockKey, lockMods, lockKey, toggleMods, toggleKey);
                if (!string.IsNullOrEmpty(err))
                {
                    SetFeedback(err, FeedbackKind.Error);
                    return;
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private static bool IsCommonOrReservedSingleKey(Keys k)
        {
            Keys code = k & Keys.KeyCode;
            if (code == Keys.F12 || code == Keys.Escape || code == Keys.Space ||
                code == Keys.Return || code == Keys.Tab || code == Keys.Back)
            {
                return true;
            }
            int vk = (int)code;
            if ((vk >= (int)Keys.A && vk <= (int)Keys.Z) ||
                (vk >= (int)Keys.D0 && vk <= (int)Keys.D9))
            {
                return true;
            }
            return false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (recordingSlot == SlotNone)
            {
                if (keyData == Keys.Escape)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return true;
                }
                return base.ProcessCmdKey(ref msg, keyData);
            }

            Keys keyCode = keyData & Keys.KeyCode;
            if (keyCode == Keys.ProcessKey)
            {
                uint scanCode = (uint)((msg.LParam.ToInt64() >> 16) & 0xFF);
                uint mappedVk = Native.MapVirtualKey(scanCode, Native.MAPVK_VSC_TO_VK_EX);
                if (mappedVk != 0)
                {
                    keyCode = (Keys)mappedVk;
                }
            }

            if (Config.IsModifierKey(keyCode))
            {
                return true;
            }

            uint mods = 0;
            if ((keyData & Keys.Control) != 0) mods |= Native.MOD_CONTROL;
            if ((keyData & Keys.Alt) != 0) mods |= Native.MOD_ALT;
            if ((keyData & Keys.Shift) != 0) mods |= Native.MOD_SHIFT;
            if ((Native.GetAsyncKeyState(Native.VK_LWIN) & 0x8000) != 0 ||
                (Native.GetAsyncKeyState(Native.VK_RWIN) & 0x8000) != 0)
            {
                mods |= Native.MOD_WIN;
            }

            uint vk = (uint)keyCode;
            if (vk == 0 || vk > 254)
            {
                return true;
            }

            if (recordingSlot == SlotUnlock)
            {
                if (mods != 0)
                {
                    SetFeedback("「一键解开黑屏」仅支持单个按键，请不要同时按 Ctrl / Alt / Shift / Win。", FeedbackKind.Error);
                    return true;
                }

                unlockKey = vk;
                StopRecording();
                RefreshFields();
                if (IsCommonOrReservedSingleKey(keyCode))
                {
                    SetFeedback("已录入单键 " + Config.FormatHotkeyDisplayString(0, vk) + "（提示：若该键为常用键或 F12，建议优先选 F9 / Pause / ScrollLock 等功能键）。", FeedbackKind.Warning);
                }
                else
                {
                    SetFeedback("已录入单键 " + Config.FormatHotkeyDisplayString(0, vk) + "，点击「保存生效」即可应用。", FeedbackKind.Info);
                }
                return true;
            }

            if (mods == 0)
            {
                if (keyCode == Keys.Escape)
                {
                    StopRecording();
                    RefreshFields();
                    SetFeedback("已取消录键。", FeedbackKind.Info);
                    return true;
                }
                SetFeedback("联合按键必须包含至少一个修饰键（Ctrl / Alt / Shift / Win）。", FeedbackKind.Error);
                return true;
            }

            if (recordingSlot == SlotLock)
            {
                lockMods = mods;
                lockKey = vk;
                StopRecording();
                RefreshFields();
                SetFeedback("已录入组合键 " + Config.FormatHotkeyDisplayString(mods, vk) + "，点击「保存生效」即可应用。", FeedbackKind.Info);
            }
            else if (recordingSlot == SlotToggle)
            {
                toggleMods = mods;
                toggleKey = vk;
                StopRecording();
                RefreshFields();
                SetFeedback("已录入组合键 " + Config.FormatHotkeyDisplayString(mods, vk) + "，点击「保存生效」即可应用。", FeedbackKind.Info);
            }
            return true;
        }
    }

    internal class ControlPanel : Form
    {
        private AppContext owner;
        private Label statusLabel;
        private Label detectLabel;
        private Button toggleButton;

        private Button btnBlack;
        private Button btnImage;
        private Button btnLock;
        private Button btnMonitorOff;

        private Button btnPickImage;
        private ComboBox fitCombo;
        private Label imagePathLabel;
        private CheckBox chkHideCursor;
        private CheckBox chkWheelFix;
        private ComboBox wheelPresetCombo;
        private Label hotkeySummaryLabel;
        private Button btnHotkeySettings;
        private Label hintLabel;

        private bool suppressEvents = false;
        private float dpiScale = 1f;

        private int S(int logicalPx)
        {
            return DpiHelper.Scale(logicalPx, dpiScale);
        }

        public ControlPanel(AppContext owner)
        {
            this.owner = owner;
            this.Text = "ToDesk MOD+";
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.StartPosition = FormStartPosition.Manual;
            this.TopMost = true;
            this.ShowInTaskbar = true;
            this.AutoScaleMode = AutoScaleMode.None;
            dpiScale = DpiHelper.GetScale();
            this.Font = new Font("Microsoft YaHei UI", 9f);
            this.BackColor = Color.FromArgb(248, 249, 251);
            this.ClientSize = new Size(S(388), S(388));

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            this.Location = new Point(wa.Right - this.Width - S(16), wa.Top + S(16));

            statusLabel = new Label();
            statusLabel.Location = new Point(S(16), S(14));
            statusLabel.Size = new Size(S(356), S(26));
            statusLabel.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.AutoEllipsis = true;

            detectLabel = new Label();
            detectLabel.Location = new Point(S(16), S(42));
            detectLabel.Size = new Size(S(356), S(22));
            detectLabel.Font = new Font("Microsoft YaHei UI", 8.5f);
            detectLabel.ForeColor = Color.FromArgb(90, 98, 110);
            detectLabel.TextAlign = ContentAlignment.MiddleLeft;
            detectLabel.AutoEllipsis = true;

            toggleButton = new Button();
            toggleButton.Location = new Point(S(16), S(70));
            toggleButton.Size = new Size(S(356), S(40));
            toggleButton.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            toggleButton.FlatStyle = FlatStyle.Flat;
            toggleButton.Click += delegate { if (this.owner != null) this.owner.ToggleBlank(); };

            Label modeTitle = new Label();
            modeTitle.Location = new Point(S(16), S(120));
            modeTitle.Size = new Size(S(356), S(22));
            modeTitle.Font = new Font("Microsoft YaHei UI", 8.5f);
            modeTitle.ForeColor = Color.FromArgb(90, 98, 110);
            modeTitle.TextAlign = ContentAlignment.MiddleLeft;
            modeTitle.Text = "本机物理屏幕显示内容：";

            btnBlack = CreateModeButton("纯黑屏", 16, 146, 84);
            btnImage = CreateModeButton("伪装图片", 106, 146, 84);
            btnLock = CreateModeButton("假锁屏", 196, 146, 84);
            btnMonitorOff = CreateModeButton("息屏断电", 286, 146, 86);

            btnBlack.Click += delegate { if (this.owner != null) this.owner.SetDisplayMode(DisplayMode.Black); };
            btnImage.Click += delegate { if (this.owner != null) this.owner.SetDisplayMode(DisplayMode.Image); };
            btnLock.Click += delegate { if (this.owner != null) this.owner.SetDisplayMode(DisplayMode.LockScreen); };
            btnMonitorOff.Click += delegate { if (this.owner != null) this.owner.SetDisplayMode(DisplayMode.MonitorOff); };

            btnPickImage = new Button();
            btnPickImage.Location = new Point(S(16), S(188));
            btnPickImage.Size = new Size(S(136), S(32));
            btnPickImage.FlatStyle = FlatStyle.Standard;
            btnPickImage.Font = new Font("Microsoft YaHei UI", 8.5f);
            btnPickImage.Text = "选择伪装图片…";
            btnPickImage.Click += delegate { if (this.owner != null) this.owner.PickCustomImage(); };

            fitCombo = new ComboBox();
            fitCombo.Location = new Point(S(160), S(190));
            fitCombo.Size = new Size(S(112), S(28));
            fitCombo.Font = new Font("Microsoft YaHei UI", 8.5f);
            fitCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            fitCombo.Items.AddRange(new object[] { "填充裁剪", "等比居中", "拉伸铺满" });
            fitCombo.SelectedIndexChanged += delegate
            {
                if (suppressEvents || this.owner == null) return;
                ImageFitMode fit = ImageFitMode.Fill;
                if (fitCombo.SelectedIndex == 1) fit = ImageFitMode.Fit;
                else if (fitCombo.SelectedIndex == 2) fit = ImageFitMode.Stretch;
                this.owner.SetImageFit(fit);
            };

            Button btnMore = new Button();
            btnMore.Location = new Point(S(280), S(188));
            btnMore.Size = new Size(S(92), S(32));
            btnMore.FlatStyle = FlatStyle.Standard;
            btnMore.Font = new Font("Microsoft YaHei UI", 8.5f);
            btnMore.Text = "恢复自动";
            btnMore.Click += delegate { if (this.owner != null) this.owner.ResetManualOverride(); };

            imagePathLabel = new Label();
            imagePathLabel.Location = new Point(S(16), S(228));
            imagePathLabel.Size = new Size(S(356), S(20));
            imagePathLabel.Font = new Font("Microsoft YaHei UI", 8f);
            imagePathLabel.ForeColor = Color.FromArgb(100, 108, 120);
            imagePathLabel.TextAlign = ContentAlignment.MiddleLeft;
            imagePathLabel.AutoEllipsis = true;

            chkHideCursor = new CheckBox();
            chkHideCursor.Location = new Point(S(16), S(250));
            chkHideCursor.Size = new Size(S(356), S(22));
            chkHideCursor.Font = new Font("Microsoft YaHei UI", 8.5f);
            chkHideCursor.ForeColor = Color.FromArgb(40, 46, 56);
            chkHideCursor.Text = "防窥时隐藏本机鼠标（不影响远控端）";
            chkHideCursor.CheckedChanged += delegate
            {
                if (suppressEvents || this.owner == null) return;
                this.owner.SetHideCursor(chkHideCursor.Checked);
            };

            chkWheelFix = new CheckBox();
            chkWheelFix.Location = new Point(S(16), S(276));
            chkWheelFix.Size = new Size(S(232), S(24));
            chkWheelFix.Font = new Font("Microsoft YaHei UI", 8.5f);
            chkWheelFix.ForeColor = Color.FromArgb(40, 46, 56);
            chkWheelFix.Text = "远控滚轮防回跳（已拦 0）";
            chkWheelFix.CheckedChanged += delegate
            {
                if (suppressEvents || this.owner == null) return;
                this.owner.SetWheelFixEnabled(chkWheelFix.Checked);
            };

            wheelPresetCombo = new ComboBox();
            wheelPresetCombo.Location = new Point(S(256), S(275));
            wheelPresetCombo.Size = new Size(S(116), S(26));
            wheelPresetCombo.Font = new Font("Microsoft YaHei UI", 8.5f);
            wheelPresetCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            wheelPresetCombo.Items.AddRange(new object[] { "自适应(Auto)", "均衡(推荐)", "极速(2格)", "强力" });
            wheelPresetCombo.SelectedIndexChanged += delegate
            {
                if (suppressEvents || this.owner == null) return;
                WheelFilterPreset preset = WheelFilterPreset.Auto;
                if (wheelPresetCombo.SelectedIndex == 1) preset = WheelFilterPreset.Standard;
                else if (wheelPresetCombo.SelectedIndex == 2) preset = WheelFilterPreset.Mild;
                else if (wheelPresetCombo.SelectedIndex == 3) preset = WheelFilterPreset.Strong;
                this.owner.SetWheelFixPreset(preset);
            };

            hotkeySummaryLabel = new Label();
            hotkeySummaryLabel.Location = new Point(S(16), S(310));
            hotkeySummaryLabel.Size = new Size(S(254), S(42));
            hotkeySummaryLabel.Font = new Font("Microsoft YaHei UI", 8.5f);
            hotkeySummaryLabel.ForeColor = Color.FromArgb(60, 68, 80);
            hotkeySummaryLabel.TextAlign = ContentAlignment.MiddleLeft;

            btnHotkeySettings = new Button();
            btnHotkeySettings.Location = new Point(S(278), S(314));
            btnHotkeySettings.Size = new Size(S(94), S(34));
            btnHotkeySettings.FlatStyle = FlatStyle.Standard;
            btnHotkeySettings.Font = new Font("Microsoft YaHei UI", 8.5f);
            btnHotkeySettings.Text = "设置快捷键…";
            btnHotkeySettings.Click += delegate { if (this.owner != null) this.owner.OpenHotkeySettings(); };

            hintLabel = new Label();
            hintLabel.Location = new Point(S(16), S(358));
            hintLabel.Size = new Size(S(356), S(20));
            hintLabel.Font = new Font("Microsoft YaHei UI", 8f);
            hintLabel.ForeColor = Color.FromArgb(120, 128, 140);
            hintLabel.TextAlign = ContentAlignment.MiddleLeft;
            hintLabel.AutoEllipsis = true;
            hintLabel.Text = "此面板远控端可见 · 本机被遮罩挡住";

            this.Controls.AddRange(new Control[]
            {
                statusLabel, detectLabel, toggleButton, modeTitle,
                btnBlack, btnImage, btnLock, btnMonitorOff,
                btnPickImage, fitCombo, btnMore, imagePathLabel, chkHideCursor,
                chkWheelFix, wheelPresetCombo,
                hotkeySummaryLabel, btnHotkeySettings, hintLabel
            });
        }

        private Button CreateModeButton(string text, int x, int y, int w)
        {
            Button b = new Button();
            b.Location = new Point(S(x), S(y));
            b.Size = new Size(S(w), S(32));
            b.FlatStyle = FlatStyle.Flat;
            b.Padding = Padding.Empty;
            b.Text = text;
            b.Font = new Font("Microsoft YaHei UI", 8.5f);
            return b;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                return;
            }
            base.OnFormClosing(e);
        }

        public void UpdateState(bool blanked, Config cfg, string detectReason, bool manualOverride, long wheelBlockedCount)
        {
            if (blanked)
            {
                statusLabel.Text = "● 防窥保护中（本机不可见 / 远控正常）";
                statusLabel.ForeColor = Color.FromArgb(196, 43, 28);
                toggleButton.Text = "立即恢复本机显示";
                toggleButton.BackColor = Color.FromArgb(253, 236, 234);
                toggleButton.ForeColor = Color.FromArgb(170, 30, 20);
                toggleButton.FlatAppearance.BorderColor = Color.FromArgb(220, 110, 100);
            }
            else
            {
                statusLabel.Text = "○ 本机屏幕正常显示中";
                statusLabel.ForeColor = Color.FromArgb(16, 124, 65);
                toggleButton.Text = "立即开启防窥";
                toggleButton.BackColor = Color.FromArgb(232, 245, 236);
                toggleButton.ForeColor = Color.FromArgb(16, 110, 56);
                toggleButton.FlatAppearance.BorderColor = Color.FromArgb(110, 185, 135);
            }

            string modeName = cfg.Mode == DetectMode.ToDeskAuto ? "ToDesk智能自动"
                : cfg.Mode == DetectMode.Window ? "窗口检测"
                : cfg.Mode == DetectMode.Process ? "进程检测"
                : "仅手动";
            string overText = manualOverride ? " [手动接管中]" : string.Empty;
            detectLabel.Text = string.Format("检测: {0}{1} · {2}", modeName, overText, detectReason);

            StyleModeButton(btnBlack, cfg.Display == DisplayMode.Black);
            StyleModeButton(btnImage, cfg.Display == DisplayMode.Image);
            StyleModeButton(btnLock, cfg.Display == DisplayMode.LockScreen);
            StyleModeButton(btnMonitorOff, cfg.Display == DisplayMode.MonitorOff);

            suppressEvents = true;
            fitCombo.SelectedIndex = cfg.ImageFit == ImageFitMode.Fit ? 1
                : cfg.ImageFit == ImageFitMode.Stretch ? 2 : 0;
            chkHideCursor.Checked = cfg.HideCursor;
            chkWheelFix.Checked = cfg.WheelFixEnabled;
            chkWheelFix.Text = string.Format("远控滚轮防回跳（已拦 {0}）", wheelBlockedCount);
            wheelPresetCombo.SelectedIndex = cfg.WheelFixPreset == WheelFilterPreset.Auto ? 0
                : cfg.WheelFixPreset == WheelFilterPreset.Standard ? 1
                : cfg.WheelFixPreset == WheelFilterPreset.Mild ? 2 : 3;
            wheelPresetCombo.Enabled = cfg.WheelFixEnabled;
            suppressEvents = false;

            if (string.IsNullOrEmpty(cfg.ImagePath))
            {
                imagePathLabel.Text = "当前伪装图：未选择（点击上方按钮选择）";
            }
            else
            {
                imagePathLabel.Text = "当前伪装图：" + Path.GetFileName(cfg.ImagePath);
            }

            hotkeySummaryLabel.Text = string.Format("{0}{1}\r\n组合键锁黑屏：{2}",
                (cfg.UnlockPhysicalOnly && cfg.UnlockHotkeyKey != 0) ? "单键解黑屏(仅本机)：" : "单键解黑屏：",
                cfg.FormatUnlockHotkeyDisplay(),
                cfg.FormatLockHotkeyDisplay());

            string toggleText = cfg.HotkeyKey != 0
                ? string.Format("总开关 {0}", cfg.FormatHotkeyDisplay())
                : "总开关未设置";
            hintLabel.Text = toggleText + " · 远控端可见";
        }

        private static void StyleModeButton(Button b, bool active)
        {
            if (active)
            {
                b.BackColor = Color.FromArgb(0, 103, 192);
                b.ForeColor = Color.White;
                b.FlatAppearance.BorderColor = Color.FromArgb(0, 82, 158);
            }
            else
            {
                b.BackColor = Color.White;
                b.ForeColor = Color.FromArgb(40, 45, 55);
                b.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 218);
            }
        }
    }

    internal class MessageForm : Form
    {
        private AppContext owner;

        public MessageForm(AppContext owner)
        {
            this.owner = owner;
            this.ShowInTaskbar = false;
            this.WindowState = FormWindowState.Minimized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Opacity = 0.0;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_HOTKEY)
            {
                owner.OnHotkey(m.WParam.ToInt32());
                return;
            }
            if (m.Msg == Native.WM_APP_PHYSICAL_UNLOCK)
            {
                owner.OnHotkey(AppContext.HOTKEY_ID_UNLOCK);
                return;
            }
            base.WndProc(ref m);
        }
    }

    internal class AppContext : ApplicationContext
    {
        private const int HOTKEY_ID_TOGGLE = 1;
        internal const int HOTKEY_ID_UNLOCK = 2;
        private const int HOTKEY_ID_LOCK = 3;

        private string baseDir;
        private string configPath;
        private string logPath;

        private Config config;
        private NotifyIcon tray;
        private Icon idleIcon;
        private Icon activeIcon;

        private MessageForm messageForm;
        private OverlayManager overlayManager;
        private CursorHider cursorHider;
        private WheelAntiBounceEngine wheelEngine;
        private PhysicalUnlockHookEngine physicalUnlockHook;
        private ControlPanel panel;
        private HotkeySettingsDialog hotkeyDialog;

        private System.Windows.Forms.Timer pollTimer;
        private System.Windows.Forms.Timer keepAliveTimer;
        private System.Windows.Forms.Timer clockTimer;
        private System.Windows.Forms.Timer zOrderTimer;

        private Native.WinEventDelegate winEventCallback;
        private IntPtr winEventHookForeground = IntPtr.Zero;
        private IntPtr winEventHookShowReorder = IntPtr.Zero;
        private int lastWinEventRetopTick = 0;

        private bool blanked = false;
        private bool manualOverride = false;
        private bool overrideAtSessionState = false;
        private bool toggleHotkeyRegistered = false;
        private bool unlockHotkeyRegistered = false;
        private bool lockHotkeyRegistered = false;
        private bool hotkeysPaused = false;

        private bool rawDetected = false;
        private bool debouncedSessionActive = false;
        private DateTime rawChangedAt = DateTime.UtcNow;
        private string lastDetectReason = "初始化中";

        private HashSet<string> loggedLearn = new HashSet<string>();

        private ToolStripMenuItem toggleItem;
        private ToolStripMenuItem unlockPhysicalOnlyItem;
        private ToolStripMenuItem dispBlackItem;
        private ToolStripMenuItem dispImageItem;
        private ToolStripMenuItem dispLockItem;
        private ToolStripMenuItem dispMonitorOffItem;
        private ToolStripMenuItem hideCursorItem;

        private ToolStripMenuItem wheelFixEnabledItem;
        private ToolStripMenuItem wheelAutoItem;
        private ToolStripMenuItem wheelStrongItem;
        private ToolStripMenuItem wheelStandardItem;
        private ToolStripMenuItem wheelMildItem;
        private ToolStripMenuItem wheelOnlyInjectedItem;
        private ToolStripMenuItem wheelStatsItem;

        private ToolStripMenuItem modeToDeskAutoItem;
        private ToolStripMenuItem modeWindowItem;
        private ToolStripMenuItem modeProcessItem;
        private ToolStripMenuItem modeManualItem;

        private ToolStripMenuItem learnModeItem;
        private ToolStripMenuItem autoStartItem;

        public AppContext()
        {
            baseDir = AppDomain.CurrentDomain.BaseDirectory;
            configPath = Path.Combine(baseDir, "ToDesk MOD+.config");
            logPath = Path.Combine(baseDir, "ToDesk MOD+.log");

            if (!File.Exists(configPath))
            {
                Config def = Config.CreateDefault();
                def.Save(configPath);
            }
            config = Config.Load(configPath);

            overlayManager = new OverlayManager();
            cursorHider = new CursorHider();
            wheelEngine = new WheelAntiBounceEngine();
            physicalUnlockHook = new PhysicalUnlockHookEngine();
            string resErr;
            if (!overlayManager.ReloadResources(config, baseDir, out resErr) && !string.IsNullOrEmpty(resErr))
            {
                WriteLog(resErr);
            }

            if (!wheelEngine.ApplySettings(config.WheelFixEnabled, config.WheelFixPreset, config.WheelFixOnlyInjected))
            {
                WriteLog("远控滚轮防回跳钩子安装失败");
            }

            SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
            SystemEvents.SessionEnding += OnSessionEnding;
            SystemEvents.PowerModeChanged += OnPowerModeChanged;

            messageForm = new MessageForm(this);
            IntPtr h = messageForm.Handle;

            idleIcon = CreateTrayIcon(Color.FromArgb(26, 158, 92));
            activeIcon = CreateTrayIcon(Color.FromArgb(215, 58, 42));

            BuildTray();
            RegisterAllHotkeys();

            pollTimer = new System.Windows.Forms.Timer();
            pollTimer.Interval = 500;
            pollTimer.Tick += delegate { PollDetection(); };
            pollTimer.Start();

            keepAliveTimer = new System.Windows.Forms.Timer();
            keepAliveTimer.Interval = 1000;
            keepAliveTimer.Tick += delegate { KeepAlive(); };
            keepAliveTimer.Start();

            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 15000;
            clockTimer.Tick += delegate { overlayManager.RefreshClockIfNeeded(config.Display); };
            clockTimer.Start();

            winEventCallback = new Native.WinEventDelegate(OnWinEvent);
            lastWinEventRetopTick = unchecked(Environment.TickCount - 1000);
            zOrderTimer = new System.Windows.Forms.Timer();
            zOrderTimer.Interval = 120;
            zOrderTimer.Tick += delegate
            {
                if (blanked && config.Display != DisplayMode.MonitorOff && overlayManager != null)
                {
                    overlayManager.EnsureTopMostAll(false);
                }
            };

            ApplyAutoStart();

            panel = new ControlPanel(this);
            if (config.ShowPanelOnStart)
            {
                panel.Show();
            }

            PollDetection();
            RefreshUiState();
            WriteLog(string.Format("程序已启动，Mode={0} DisplayMode={1} WheelFix={2}({3})",
                config.Mode, config.Display, config.WheelFixEnabled, config.WheelFixPreset));
        }

        private void OnDisplaySettingsChanged(object sender, EventArgs e)
        {
            try
            {
                overlayManager.RebuildMonitors();
                overlayManager.ApplyContent(config);
                if (blanked && config.Display != DisplayMode.MonitorOff)
                {
                    overlayManager.ShowAll();
                }
            }
            catch (Exception ex)
            {
                WriteLog("显示器变化重建失败：" + ex.Message);
            }
        }

        private void OnSessionEnding(object sender, SessionEndingEventArgs e)
        {
            if (cursorHider != null) cursorHider.Show();
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Suspend && cursorHider != null)
            {
                cursorHider.Show();
            }
        }

        private static Icon CreateTrayIcon(Color accentColor)
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, 36, 48)))
                    {
                        g.FillRectangle(bg, 3, 4, 26, 20);
                    }
                    using (Pen border = new Pen(Color.FromArgb(210, 220, 232), 2f))
                    {
                        g.DrawRectangle(border, 3, 4, 26, 20);
                    }
                    using (SolidBrush stand = new SolidBrush(Color.FromArgb(190, 200, 215)))
                    {
                        g.FillRectangle(stand, 12, 24, 8, 3);
                        g.FillRectangle(stand, 9, 27, 14, 2);
                    }
                    using (SolidBrush dot = new SolidBrush(accentColor))
                    {
                        g.FillEllipse(dot, 10, 8, 12, 12);
                    }
                }
                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon tmp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)tmp.Clone();
                    }
                }
                finally
                {
                    Native.DestroyIcon(hIcon);
                }
            }
        }

        private void BuildTray()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            toggleItem = new ToolStripMenuItem("开启 / 恢复防窥");
            toggleItem.Click += delegate { ToggleBlank(); };

            ToolStripMenuItem hotkeySettingsItem = new ToolStripMenuItem("设置快捷键…");
            hotkeySettingsItem.Click += delegate { OpenHotkeySettings(); };

            unlockPhysicalOnlyItem = new ToolStripMenuItem("单键解锁仅限本机键盘");
            unlockPhysicalOnlyItem.Click += delegate { ToggleUnlockPhysicalOnly(); };

            ToolStripMenuItem dispMenu = new ToolStripMenuItem("遮罩显示方式");
            dispBlackItem = new ToolStripMenuItem("纯黑屏");
            dispImageItem = new ToolStripMenuItem("自定义伪装图片");
            dispLockItem = new ToolStripMenuItem("假锁屏（壁纸+时钟）");
            dispMonitorOffItem = new ToolStripMenuItem("关闭物理显示器");
            dispBlackItem.Click += delegate { SetDisplayMode(DisplayMode.Black); };
            dispImageItem.Click += delegate { SetDisplayMode(DisplayMode.Image); };
            dispLockItem.Click += delegate { SetDisplayMode(DisplayMode.LockScreen); };
            dispMonitorOffItem.Click += delegate { SetDisplayMode(DisplayMode.MonitorOff); };
            dispMenu.DropDownItems.AddRange(new ToolStripItem[]
            {
                dispBlackItem, dispImageItem, dispLockItem, dispMonitorOffItem
            });

            ToolStripMenuItem pickImageItem = new ToolStripMenuItem("选择自定义伪装图片…");
            pickImageItem.Click += delegate { PickCustomImage(); };

            hideCursorItem = new ToolStripMenuItem("防窥时隐藏本机鼠标");
            hideCursorItem.Click += delegate { ToggleHideCursor(); };

            ToolStripMenuItem wheelMenu = new ToolStripMenuItem("远控滚轮防回跳");
            wheelFixEnabledItem = new ToolStripMenuItem("启用远控滚轮防回跳");
            wheelFixEnabledItem.Click += delegate { SetWheelFixEnabled(!config.WheelFixEnabled); };

            wheelAutoItem = new ToolStripMenuItem("自适应（Auto · P90 动态学习）");
            wheelStandardItem = new ToolStripMenuItem("均衡（推荐 · 520ms 解锁 · 60ms 防抖）");
            wheelMildItem = new ToolStripMenuItem("极速（2 格反滚 · 450ms 解锁 · 55ms 防抖）");
            wheelStrongItem = new ToolStripMenuItem("强力（650ms 解锁 · 80ms 防抖）");
            wheelAutoItem.Click += delegate { SetWheelFixPreset(WheelFilterPreset.Auto); };
            wheelStandardItem.Click += delegate { SetWheelFixPreset(WheelFilterPreset.Standard); };
            wheelMildItem.Click += delegate { SetWheelFixPreset(WheelFilterPreset.Mild); };
            wheelStrongItem.Click += delegate { SetWheelFixPreset(WheelFilterPreset.Strong); };

            wheelOnlyInjectedItem = new ToolStripMenuItem("仅过滤远控注入滚轮（推荐）");
            wheelOnlyInjectedItem.Click += delegate { SetWheelFixOnlyInjected(!config.WheelFixOnlyInjected); };

            wheelStatsItem = new ToolStripMenuItem("已拦截回跳: 0 次");
            wheelStatsItem.Enabled = false;

            ToolStripMenuItem wheelExportTraceItem = new ToolStripMenuItem("导出最近滚轮轨迹（诊断）…");
            wheelExportTraceItem.Click += delegate { ExportWheelTrace(); };

            ToolStripMenuItem wheelResetStatsItem = new ToolStripMenuItem("重置拦截计数");
            wheelResetStatsItem.Click += delegate { ResetWheelStats(); };

            wheelMenu.DropDownItems.AddRange(new ToolStripItem[]
            {
                wheelFixEnabledItem,
                new ToolStripSeparator(),
                wheelAutoItem,
                wheelStandardItem,
                wheelMildItem,
                wheelStrongItem,
                new ToolStripSeparator(),
                wheelOnlyInjectedItem,
                wheelStatsItem,
                wheelExportTraceItem,
                wheelResetStatsItem
            });

            ToolStripMenuItem modeMenu = new ToolStripMenuItem("自动检测模式");
            modeToDeskAutoItem = new ToolStripMenuItem("ToDesk 智能自动（推荐）");
            modeWindowItem = new ToolStripMenuItem("窗口关键字/类名模式");
            modeProcessItem = new ToolStripMenuItem("进程存在模式");
            modeManualItem = new ToolStripMenuItem("仅手动开关");
            modeToDeskAutoItem.Click += delegate { SetDetectMode(DetectMode.ToDeskAuto); };
            modeWindowItem.Click += delegate { SetDetectMode(DetectMode.Window); };
            modeProcessItem.Click += delegate { SetDetectMode(DetectMode.Process); };
            modeManualItem.Click += delegate { SetDetectMode(DetectMode.Manual); };
            modeMenu.DropDownItems.AddRange(new ToolStripItem[]
            {
                modeToDeskAutoItem, modeWindowItem, modeProcessItem, modeManualItem
            });

            ToolStripMenuItem resetOverrideItem = new ToolStripMenuItem("恢复自动接管");
            resetOverrideItem.Click += delegate { ResetManualOverride(); };

            learnModeItem = new ToolStripMenuItem("学习模式（窗口侦探）");
            learnModeItem.Click += delegate { ToggleLearnMode(); };

            autoStartItem = new ToolStripMenuItem("开机自启");
            autoStartItem.Click += delegate { ToggleAutoStart(); };

            ToolStripMenuItem showPanelItem = new ToolStripMenuItem("显示控制面板");
            showPanelItem.Click += delegate { ShowPanel(); };

            ToolStripMenuItem openConfigItem = new ToolStripMenuItem("打开配置文件");
            openConfigItem.Click += delegate { OpenFileWithNotepad(configPath); };

            ToolStripMenuItem openLogItem = new ToolStripMenuItem("查看运行日志");
            openLogItem.Click += delegate { OpenFileWithNotepad(logPath); };

            ToolStripMenuItem exitItem = new ToolStripMenuItem("退出");
            exitItem.Click += delegate { ExitThread(); };

            menu.Items.AddRange(new ToolStripItem[]
            {
                toggleItem,
                hotkeySettingsItem,
                unlockPhysicalOnlyItem,
                new ToolStripSeparator(),
                dispMenu,
                pickImageItem,
                hideCursorItem,
                wheelMenu,
                new ToolStripSeparator(),
                modeMenu,
                resetOverrideItem,
                learnModeItem,
                autoStartItem,
                new ToolStripSeparator(),
                showPanelItem,
                openConfigItem,
                openLogItem,
                new ToolStripSeparator(),
                exitItem
            });

            tray = new NotifyIcon();
            tray.Icon = idleIcon;
            tray.Text = "ToDesk MOD+";
            tray.Visible = true;
            tray.ContextMenuStrip = menu;
            tray.DoubleClick += delegate { ToggleBlank(); };
        }

        private void RegisterAllHotkeys()
        {
            if (hotkeysPaused) return;
            UnregisterAllHotkeys();

            if (config.HotkeyKey != 0)
            {
                if (Native.RegisterHotKey(messageForm.Handle, HOTKEY_ID_TOGGLE,
                    config.HotkeyModifiers | Native.MOD_NOREPEAT, config.HotkeyKey))
                {
                    toggleHotkeyRegistered = true;
                }
                else
                {
                    WriteLog("总开关热键注册失败（可能被占用）：" + config.FormatHotkeyDisplay());
                }
            }

            if (config.LockHotkeyKey != 0 && config.LockHotkeyModifiers != 0)
            {
                if (Native.RegisterHotKey(messageForm.Handle, HOTKEY_ID_LOCK,
                    config.LockHotkeyModifiers | Native.MOD_NOREPEAT, config.LockHotkeyKey))
                {
                    lockHotkeyRegistered = true;
                }
                else
                {
                    WriteLog("一键锁定黑屏热键注册失败（可能被占用）：" + config.FormatLockHotkeyDisplay());
                }
            }

            SyncUnlockHotkeyRegistration();
        }

        private void UnregisterAllHotkeys()
        {
            if (toggleHotkeyRegistered)
            {
                Native.UnregisterHotKey(messageForm.Handle, HOTKEY_ID_TOGGLE);
                toggleHotkeyRegistered = false;
            }
            if (unlockHotkeyRegistered)
            {
                Native.UnregisterHotKey(messageForm.Handle, HOTKEY_ID_UNLOCK);
                unlockHotkeyRegistered = false;
            }
            if (physicalUnlockHook != null)
            {
                physicalUnlockHook.Stop();
            }
            if (lockHotkeyRegistered)
            {
                Native.UnregisterHotKey(messageForm.Handle, HOTKEY_ID_LOCK);
                lockHotkeyRegistered = false;
            }
        }

        private void SyncUnlockHotkeyRegistration()
        {
            if (unlockHotkeyRegistered)
            {
                Native.UnregisterHotKey(messageForm.Handle, HOTKEY_ID_UNLOCK);
                unlockHotkeyRegistered = false;
            }

            bool shouldHook = blanked && !hotkeysPaused && config.UnlockHotkeyKey != 0;
            if (shouldHook)
            {
                if (physicalUnlockHook != null && !physicalUnlockHook.Start(messageForm.Handle, config.UnlockHotkeyKey, config.UnlockPhysicalOnly))
                {
                    WriteLog("单键解开黑屏钩子安装失败：" + config.FormatUnlockHotkeyDisplay());
                }
            }
            else
            {
                if (physicalUnlockHook != null)
                {
                    physicalUnlockHook.Stop();
                }
            }
        }

        private void ToggleUnlockPhysicalOnly()
        {
            config.UnlockPhysicalOnly = !config.UnlockPhysicalOnly;
            config.Save(configPath);
            SyncUnlockHotkeyRegistration();
            WriteLog("单键解锁仅限本机键盘: " + (config.UnlockPhysicalOnly ? "已开启" : "已关闭"));
            RefreshUiState();
        }

        public void OnHotkey(int id)
        {
            if (hotkeysPaused) return;
            if (id == HOTKEY_ID_UNLOCK)
            {
                UnlockBlank();
            }
            else if (id == HOTKEY_ID_LOCK)
            {
                LockBlank();
            }
            else
            {
                ToggleBlank();
            }
        }

        internal void ToggleBlank()
        {
            manualOverride = true;
            overrideAtSessionState = debouncedSessionActive;
            SetBlank(!blanked, "手动切换");
        }

        internal void UnlockBlank()
        {
            if (!blanked) return;
            manualOverride = true;
            overrideAtSessionState = debouncedSessionActive;
            SetBlank(false, "单键解开黑屏");
        }

        internal void LockBlank()
        {
            manualOverride = true;
            overrideAtSessionState = debouncedSessionActive;
            if (blanked)
            {
                RefreshUiState();
                return;
            }
            SetBlank(true, "组合键锁定黑屏");
        }

        private string ValidateHotkeyCandidate(uint unlockKey, uint lockMods, uint lockKey, uint toggleMods, uint toggleKey)
        {
            List<int> registeredIds = new List<int>();
            try
            {
                if (toggleKey != 0)
                {
                    if (!Native.RegisterHotKey(messageForm.Handle, 101, toggleMods | Native.MOD_NOREPEAT, toggleKey))
                    {
                        return "「总开关热键」(" + Config.FormatHotkeyDisplayString(toggleMods, toggleKey) + ") 已被其他程序占用，请更换。";
                    }
                    registeredIds.Add(101);
                }
                if (lockKey != 0)
                {
                    if (!Native.RegisterHotKey(messageForm.Handle, 102, lockMods | Native.MOD_NOREPEAT, lockKey))
                    {
                        return "「一键再锁定黑屏」(" + Config.FormatHotkeyDisplayString(lockMods, lockKey) + ") 已被其他程序占用，请更换。";
                    }
                    registeredIds.Add(102);
                }
                return null;
            }
            finally
            {
                foreach (int testId in registeredIds)
                {
                    Native.UnregisterHotKey(messageForm.Handle, testId);
                }
            }
        }

        internal void OpenHotkeySettings()
        {
            if (hotkeyDialog != null && !hotkeyDialog.IsDisposed)
            {
                if (hotkeyDialog.WindowState == FormWindowState.Minimized)
                {
                    hotkeyDialog.WindowState = FormWindowState.Normal;
                }
                hotkeyDialog.Activate();
                return;
            }

            hotkeysPaused = true;
            UnregisterAllHotkeys();
            try
            {
                using (HotkeySettingsDialog dlg = new HotkeySettingsDialog(config, ValidateHotkeyCandidate))
                {
                    hotkeyDialog = dlg;
                    IWin32Window dlgOwner = (panel != null && !panel.IsDisposed && panel.Visible) ? (IWin32Window)panel : null;
                    if (dlg.ShowDialog(dlgOwner) == DialogResult.OK)
                    {
                        config.UnlockHotkeyKey = dlg.UnlockHotkeyKey;
                        config.LockHotkeyModifiers = dlg.LockHotkeyModifiers;
                        config.LockHotkeyKey = dlg.LockHotkeyKey;
                        config.HotkeyModifiers = dlg.ToggleHotkeyModifiers;
                        config.HotkeyKey = dlg.ToggleHotkeyKey;
                        config.Save(configPath);
                        WriteLog(string.Format("已更新快捷键: 解锁={0}, 锁定={1}, 总开关={2}",
                            config.FormatUnlockHotkeyDisplay(),
                            config.FormatLockHotkeyDisplay(),
                            config.FormatHotkeyDisplay()));
                    }
                }
            }
            finally
            {
                hotkeyDialog = null;
                hotkeysPaused = false;
                RegisterAllHotkeys();
                RefreshUiState();
            }
        }

        internal void ResetManualOverride()
        {
            manualOverride = false;
            if (config.Mode != DetectMode.Manual)
            {
                SetBlank(debouncedSessionActive, "恢复自动检测");
            }
            RefreshUiState();
        }

        internal void SetDisplayMode(DisplayMode newMode)
        {
            if (newMode == DisplayMode.Image && string.IsNullOrEmpty(config.ResolveImagePath(baseDir)))
            {
                if (!PickCustomImage())
                {
                    return;
                }
            }

            DisplayMode oldMode = config.Display;
            config.Display = newMode;
            config.Save(configPath);

            string err;
            if (!overlayManager.ReloadResources(config, baseDir, out err) && !string.IsNullOrEmpty(err))
            {
                WriteLog(err);
                if (newMode == DisplayMode.Image)
                {
                    MessageBox.Show(err + "\n将暂时显示纯黑屏。", "ToDesk MOD+",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            if (blanked)
            {
                if (oldMode == DisplayMode.MonitorOff && newMode != DisplayMode.MonitorOff)
                {
                    WakeMonitors();
                    overlayManager.ShowAll();
                }
                else if (oldMode != DisplayMode.MonitorOff && newMode == DisplayMode.MonitorOff)
                {
                    overlayManager.HideAll();
                    TurnOffMonitors();
                }
                else if (newMode != DisplayMode.MonitorOff)
                {
                    overlayManager.ShowAll();
                }
                SyncZOrderGuard();
            }

            RefreshUiState();
        }

        internal void ToggleHideCursor()
        {
            SetHideCursor(!config.HideCursor);
        }

        internal void SetHideCursor(bool enable)
        {
            if (config.HideCursor == enable) return;
            config.HideCursor = enable;
            config.Save(configPath);
            if (blanked)
            {
                if (enable) cursorHider.Hide();
                else cursorHider.Show();
            }
            RefreshUiState();
        }

        internal void SetWheelFixEnabled(bool enable)
        {
            if (config.WheelFixEnabled == enable) return;
            config.WheelFixEnabled = enable;
            config.Save(configPath);
            if (wheelEngine != null && !wheelEngine.ApplySettings(config.WheelFixEnabled, config.WheelFixPreset, config.WheelFixOnlyInjected))
            {
                WriteLog("启用远控滚轮防回跳钩子失败");
            }
            WriteLog("远控滚轮防回跳: " + (enable ? "已开启" : "已暂停") + " (" + config.WheelFixPreset + ")");
            RefreshUiState();
        }

        internal void SetWheelFixPreset(WheelFilterPreset preset)
        {
            if (config.WheelFixPreset == preset) return;
            config.WheelFixPreset = preset;
            config.Save(configPath);
            if (wheelEngine != null)
            {
                wheelEngine.ApplySettings(config.WheelFixEnabled, config.WheelFixPreset, config.WheelFixOnlyInjected);
            }
            WriteLog("切换滚轮防回跳强度: " + preset);
            RefreshUiState();
        }

        internal void SetWheelFixOnlyInjected(bool onlyInjected)
        {
            if (config.WheelFixOnlyInjected == onlyInjected) return;
            config.WheelFixOnlyInjected = onlyInjected;
            config.Save(configPath);
            if (wheelEngine != null)
            {
                wheelEngine.ApplySettings(config.WheelFixEnabled, config.WheelFixPreset, config.WheelFixOnlyInjected);
            }
            WriteLog("切换滚轮过滤范围: " + (onlyInjected ? "仅远控注入" : "全部滚轮"));
            RefreshUiState();
        }

        private void ResetWheelStats()
        {
            if (wheelEngine != null)
            {
                wheelEngine.ResetStats();
            }
            RefreshUiState();
        }

        private void ExportWheelTrace()
        {
            if (wheelEngine == null) return;
            try
            {
                string fileName = "wheel_trace_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                string path = Path.Combine(baseDir, fileName);
                string presetLabel = WheelFilterProfile.FromPreset(config.WheelFixPreset).Key;
                string report = wheelEngine.ExportTraceReport(presetLabel);
                File.WriteAllText(path, report, new UTF8Encoding(false));
                WriteLog("已导出滚轮诊断轨迹: " + fileName);
                OpenFileWithNotepad(path);
            }
            catch (Exception ex)
            {
                WriteLog("导出滚轮诊断轨迹失败：" + ex.Message);
                MessageBox.Show("导出失败：" + ex.Message, "ToDesk MOD+",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        internal void SetImageFit(ImageFitMode fit)
        {
            config.ImageFit = fit;
            config.Save(configPath);
            overlayManager.ApplyContent(config);
            if (blanked && config.Display == DisplayMode.Image)
            {
                overlayManager.ShowAll();
            }
            RefreshUiState();
        }

        internal bool PickCustomImage()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "选择伪装图片（防窥遮罩图）";
                dlg.Filter = "图片文件 (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|所有文件 (*.*)|*.*";
                string existing = config.ResolveImagePath(baseDir);
                if (!string.IsNullOrEmpty(existing))
                {
                    string dir = Path.GetDirectoryName(existing);
                    if (Directory.Exists(dir)) dlg.InitialDirectory = dir;
                }
                else
                {
                    dlg.InitialDirectory = baseDir;
                }

                if (dlg.ShowDialog() != DialogResult.OK)
                {
                    return false;
                }

                config.ImagePath = dlg.FileName;
                config.Display = DisplayMode.Image;
                config.Save(configPath);

                string err;
                if (!overlayManager.ReloadResources(config, baseDir, out err))
                {
                    MessageBox.Show(err, "加载图片失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    WriteLog(err);
                    return false;
                }

                if (blanked)
                {
                    WakeMonitors();
                    overlayManager.ShowAll();
                }

                RefreshUiState();
                return true;
            }
        }

        private void SetDetectMode(DetectMode mode)
        {
            config.Mode = mode;
            manualOverride = false;
            config.Save(configPath);
            PollDetection();
            RefreshUiState();
        }

        private void ToggleLearnMode()
        {
            config.LearnMode = !config.LearnMode;
            config.Save(configPath);
            RefreshUiState();
        }

        private void ToggleAutoStart()
        {
            config.AutoStart = !config.AutoStart;
            config.Save(configPath);
            ApplyAutoStart();
            RefreshUiState();
        }

        private void ApplyAutoStart()
        {
            try
            {
                string runKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(runKey, true))
                {
                    if (key == null) return;
                    string exePath = "\"" + Application.ExecutablePath + "\"";
                    if (config.AutoStart)
                    {
                        key.SetValue("ToDesk MOD+", exePath);
                        key.DeleteValue("ToDeskPrivacyScreen", false);
                        key.DeleteValue("ToDeskWheelFix", false);
                    }
                    else
                    {
                        key.DeleteValue("ToDesk MOD+", false);
                        key.DeleteValue("ToDeskPrivacyScreen", false);
                        key.DeleteValue("ToDeskWheelFix", false);
                    }
                }
            }
            catch (Exception ex)
            {
                WriteLog("更新开机自启失败：" + ex.Message);
            }
        }

        private void ShowPanel()
        {
            if (panel == null || panel.IsDisposed) return;
            panel.Show();
            Native.SetWindowPos(panel.Handle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            if (blanked && config.Display != DisplayMode.MonitorOff)
            {
                overlayManager.ForceTopMostAll();
            }
        }

        private void OpenFileWithNotepad(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, string.Empty, new UTF8Encoding(false));
                }
                Process.Start("notepad.exe", "\"" + path + "\"");
            }
            catch
            {
            }
        }

        private void SetBlank(bool enable, string source)
        {
            if (enable == blanked) return;
            blanked = enable;
            SyncUnlockHotkeyRegistration();

            if (enable)
            {
                if (config.Display == DisplayMode.MonitorOff)
                {
                    overlayManager.HideAll();
                    TurnOffMonitors();
                }
                else
                {
                    string err;
                    overlayManager.ReloadResources(config, baseDir, out err);
                    overlayManager.ShowAll();
                }

                if (config.HideCursor)
                {
                    cursorHider.Hide();
                }
                else
                {
                    cursorHider.Show();
                }
            }
            else
            {
                cursorHider.Show();
                overlayManager.HideAll();
                if (config.Display == DisplayMode.MonitorOff)
                {
                    WakeMonitors();
                }
            }

            WriteLog((enable ? "开启防窥" : "恢复显示") + " (" + source + ", 模式=" + config.Display + ", 隐藏鼠标=" + (enable && config.HideCursor) + ")");
            SyncZOrderGuard();
            RefreshUiState();
        }

        private void SyncZOrderGuard()
        {
            bool shouldGuard = blanked && config.Display != DisplayMode.MonitorOff;
            if (shouldGuard)
            {
                if (zOrderTimer != null && !zOrderTimer.Enabled)
                {
                    zOrderTimer.Start();
                }
                if (winEventHookForeground == IntPtr.Zero && winEventCallback != null)
                {
                    winEventHookForeground = Native.SetWinEventHook(
                        Native.EVENT_SYSTEM_FOREGROUND,
                        Native.EVENT_SYSTEM_FOREGROUND,
                        IntPtr.Zero,
                        winEventCallback,
                        0,
                        0,
                        Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
                }
                if (winEventHookShowReorder == IntPtr.Zero && winEventCallback != null)
                {
                    winEventHookShowReorder = Native.SetWinEventHook(
                        Native.EVENT_OBJECT_SHOW,
                        Native.EVENT_OBJECT_REORDER,
                        IntPtr.Zero,
                        winEventCallback,
                        0,
                        0,
                        Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
                }
                if (overlayManager != null)
                {
                    overlayManager.EnsureTopMostAll(false);
                }
            }
            else
            {
                if (zOrderTimer != null && zOrderTimer.Enabled)
                {
                    zOrderTimer.Stop();
                }
                if (winEventHookForeground != IntPtr.Zero)
                {
                    Native.UnhookWinEvent(winEventHookForeground);
                    winEventHookForeground = IntPtr.Zero;
                }
                if (winEventHookShowReorder != IntPtr.Zero)
                {
                    Native.UnhookWinEvent(winEventHookShowReorder);
                    winEventHookShowReorder = IntPtr.Zero;
                }
            }
        }

        private void OnWinEvent(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            if (!blanked || config.Display == DisplayMode.MonitorOff) return;
            if (eventType != Native.EVENT_SYSTEM_FOREGROUND && idObject != Native.OBJID_WINDOW) return;
            int nowTick = Environment.TickCount;
            if (unchecked(nowTick - lastWinEventRetopTick) < 40) return;
            lastWinEventRetopTick = nowTick;
            if (overlayManager != null)
            {
                overlayManager.EnsureTopMostAll(false);
            }
        }

        private static void TurnOffMonitors()
        {
            Native.SendMessage(Native.HWND_BROADCAST, Native.WM_SYSCOMMAND,
                (IntPtr)Native.SC_MONITORPOWER, (IntPtr)Native.MONITOR_OFF);
        }

        private static void WakeMonitors()
        {
            Native.SendMessage(Native.HWND_BROADCAST, Native.WM_SYSCOMMAND,
                (IntPtr)Native.SC_MONITORPOWER, (IntPtr)Native.MONITOR_ON);
        }

        private void KeepAlive()
        {
            if (!blanked) return;
            if (config.HideCursor)
            {
                cursorHider.KeepHidden();
            }
            if (config.Display == DisplayMode.MonitorOff)
            {
                TurnOffMonitors();
            }
            else
            {
                overlayManager.EnsureTopMostAll(false);
            }
        }

        private void PollDetection()
        {
            List<string> learnEntries = config.LearnMode ? new List<string>() : null;
            string reason;
            bool detectedNow = SessionDetector.Evaluate(config, config.LearnMode, out reason, learnEntries);
            lastDetectReason = reason;

            if (config.LearnMode && learnEntries != null && learnEntries.Count > 0)
            {
                LogLearn(learnEntries);
            }

            if (config.Mode == DetectMode.Manual)
            {
                RefreshUiState();
                return;
            }

            DateTime now = DateTime.UtcNow;
            if (detectedNow != rawDetected)
            {
                rawDetected = detectedNow;
                rawChangedAt = now;
            }

            bool prevDebounced = debouncedSessionActive;
            if (rawDetected != debouncedSessionActive)
            {
                double elapsed = (now - rawChangedAt).TotalMilliseconds;
                int threshold = rawDetected ? config.DetectDelayMs : config.RestoreDelayMs;
                if (elapsed >= threshold)
                {
                    debouncedSessionActive = rawDetected;
                }
            }

            if (debouncedSessionActive != prevDebounced)
            {
                if (manualOverride && debouncedSessionActive != overrideAtSessionState)
                {
                    manualOverride = false;
                    WriteLog("远控会话状态变化，自动解除手动接管");
                }
            }

            if (!manualOverride && blanked != debouncedSessionActive)
            {
                SetBlank(debouncedSessionActive, reason);
            }
            else
            {
                RefreshUiState();
            }
        }

        private void LogLearn(List<string> entries)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string s in entries)
            {
                if (loggedLearn.Add(s))
                {
                    sb.AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  [Learn] " + s);
                }
            }
            if (sb.Length > 0)
            {
                try { File.AppendAllText(logPath, sb.ToString(), new UTF8Encoding(false)); }
                catch { }
            }
        }

        private void WriteLog(string message)
        {
            try
            {
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + message + Environment.NewLine;
                File.AppendAllText(logPath, line, new UTF8Encoding(false));
            }
            catch
            {
            }
        }

        private void RefreshUiState()
        {
            if (toggleItem != null)
            {
                string baseTitle = blanked ? "恢复本机显示" : "立即开启防窥";
                toggleItem.Text = config.HotkeyKey != 0
                    ? baseTitle + " (" + config.FormatHotkeyDisplay() + ")"
                    : baseTitle;
                dispBlackItem.Checked = config.Display == DisplayMode.Black;
                dispImageItem.Checked = config.Display == DisplayMode.Image;
                dispLockItem.Checked = config.Display == DisplayMode.LockScreen;
                dispMonitorOffItem.Checked = config.Display == DisplayMode.MonitorOff;
                if (hideCursorItem != null) hideCursorItem.Checked = config.HideCursor;
                if (unlockPhysicalOnlyItem != null) unlockPhysicalOnlyItem.Checked = config.UnlockPhysicalOnly;

                if (wheelFixEnabledItem != null)
                {
                    wheelFixEnabledItem.Checked = config.WheelFixEnabled;
                    if (wheelAutoItem != null) wheelAutoItem.Checked = config.WheelFixPreset == WheelFilterPreset.Auto;
                    wheelStrongItem.Checked = config.WheelFixPreset == WheelFilterPreset.Strong;
                    wheelStandardItem.Checked = config.WheelFixPreset == WheelFilterPreset.Standard;
                    wheelMildItem.Checked = config.WheelFixPreset == WheelFilterPreset.Mild;
                    wheelOnlyInjectedItem.Checked = config.WheelFixOnlyInjected;
                    long blk = wheelEngine != null ? wheelEngine.BlockedCount : 0;
                    long tot = wheelEngine != null ? wheelEngine.TotalInjected : 0;
                    if (config.WheelFixPreset == WheelFilterPreset.Auto && wheelEngine != null)
                    {
                        wheelStatsItem.Text = string.Format("已拦 {0}/{1} · P90窗 {2}ms ({3}样本)",
                            blk, tot, wheelEngine.VerticalAdaptiveWindowMs, wheelEngine.VerticalAdaptiveSamples);
                    }
                    else
                    {
                        wheelStatsItem.Text = string.Format("已拦截回跳: {0} 次 (远控总计 {1})", blk, tot);
                    }
                }

                modeToDeskAutoItem.Checked = config.Mode == DetectMode.ToDeskAuto;
                modeWindowItem.Checked = config.Mode == DetectMode.Window;
                modeProcessItem.Checked = config.Mode == DetectMode.Process;
                modeManualItem.Checked = config.Mode == DetectMode.Manual;

                learnModeItem.Checked = config.LearnMode;
                autoStartItem.Checked = config.AutoStart;
            }

            if (tray != null)
            {
                tray.Icon = blanked ? activeIcon : idleIcon;
                string tip = string.Format("ToDesk MOD+: 防窥{0} · 防回跳{1}",
                    blanked ? "已开" : "未开",
                    config.WheelFixEnabled ? "开" : "关");
                if (tip.Length > 63) tip = tip.Substring(0, 63);
                tray.Text = tip;
            }

            if (panel != null && !panel.IsDisposed)
            {
                long wheelBlocked = wheelEngine != null ? wheelEngine.BlockedCount : 0;
                panel.UpdateState(blanked, config, lastDetectReason, manualOverride, wheelBlocked);
            }
        }

        protected override void ExitThreadCore()
        {
            SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
            SystemEvents.SessionEnding -= OnSessionEnding;
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            if (pollTimer != null) pollTimer.Stop();
            if (keepAliveTimer != null) keepAliveTimer.Stop();
            if (clockTimer != null) clockTimer.Stop();
            if (zOrderTimer != null) zOrderTimer.Stop();
            if (winEventHookForeground != IntPtr.Zero)
            {
                Native.UnhookWinEvent(winEventHookForeground);
                winEventHookForeground = IntPtr.Zero;
            }
            if (winEventHookShowReorder != IntPtr.Zero)
            {
                Native.UnhookWinEvent(winEventHookShowReorder);
                winEventHookShowReorder = IntPtr.Zero;
            }

            if (blanked)
            {
                overlayManager.HideAll();
                if (config.Display == DisplayMode.MonitorOff) WakeMonitors();
            }

            if (cursorHider != null) cursorHider.Dispose();
            if (wheelEngine != null) wheelEngine.Dispose();
            if (physicalUnlockHook != null) physicalUnlockHook.Dispose();
            UnregisterAllHotkeys();

            if (tray != null)
            {
                tray.Visible = false;
                tray.Dispose();
            }
            if (idleIcon != null) idleIcon.Dispose();
            if (activeIcon != null) activeIcon.Dispose();
            if (overlayManager != null) overlayManager.Dispose();
            if (panel != null && !panel.IsDisposed) panel.Dispose();
            if (messageForm != null && !messageForm.IsDisposed) messageForm.Dispose();

            WriteLog("程序正常退出");
            base.ExitThreadCore();
        }
    }

    internal static class SelfTestRunner
    {
        public static int Run(string outPath)
        {
            StringBuilder sb = new StringBuilder();
            bool allPassed = true;

            sb.AppendLine("=== ToDesk MOD+ Self-Check ===");
            sb.AppendLine("OSVersion: " + Environment.OSVersion.VersionString);
            sb.AppendLine("Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            // 1. 物理显示器枚举（Per-Monitor V2）
            List<Rectangle> monitors = Native.GetPhysicalMonitorRects();
            sb.AppendLine("MonitorsCount: " + monitors.Count);
            for (int i = 0; i < monitors.Count; i++)
            {
                Rectangle r = monitors[i];
                sb.AppendLine(string.Format("  Monitor[{0}]: X={1}, Y={2}, Width={3}, Height={4}",
                    i, r.X, r.Y, r.Width, r.Height));
            }
            if (monitors.Count == 0)
            {
                sb.AppendLine("[FAIL] No monitors enumerated.");
                allPassed = false;
            }

            // 2. WDA_EXCLUDEFROMCAPTURE 抓屏豁免真机实测
            Form probe = null;
            try
            {
                Rectangle testRect = new Rectangle(120, 120, 140, 140);
                probe = new Form();
                probe.AutoScaleMode = AutoScaleMode.None;
                probe.FormBorderStyle = FormBorderStyle.None;
                probe.ShowInTaskbar = false;
                probe.StartPosition = FormStartPosition.Manual;
                probe.TopMost = true;
                probe.BackColor = Color.FromArgb(255, 0, 255);
                probe.Bounds = testRect;
                probe.Show();
                Native.SetWindowPos(probe.Handle, Native.HWND_TOPMOST,
                    testRect.X, testRect.Y, testRect.Width, testRect.Height,
                    Native.SWP_NOACTIVATE);
                probe.Refresh();
                Application.DoEvents();
                Thread.Sleep(200);

                double beforeRatio = MeasureMagentaRatio(testRect);
                bool apiOk = Native.SetWindowDisplayAffinity(probe.Handle, Native.WDA_EXCLUDEFROMCAPTURE);
                Application.DoEvents();
                Thread.Sleep(250);
                double afterRatio = MeasureMagentaRatio(testRect);

                sb.AppendLine(string.Format("CaptureExclusion: SetWindowDisplayAffinity={0}, MagentaBefore={1:P1}, MagentaAfter={2:P1}",
                    apiOk, beforeRatio, afterRatio));

                if (!apiOk || beforeRatio < 0.70 || afterRatio > 0.05)
                {
                    sb.AppendLine("[FAIL] WDA_EXCLUDEFROMCAPTURE did not effectively exclude overlay from GDI capture.");
                    allPassed = false;
                }
                else
                {
                    sb.AppendLine("[PASS] WDA_EXCLUDEFROMCAPTURE verified on real DWM.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] Capture exclusion exception: " + ex.Message);
                allPassed = false;
            }
            finally
            {
                if (probe != null)
                {
                    probe.Close();
                    probe.Dispose();
                }
            }

            // 3. ToDeskAuto 检测验证
            try
            {
                Config cfg = Config.CreateDefault();
                string reason;
                bool active = SessionDetector.Evaluate(cfg, false, out reason, null);
                sb.AppendLine(string.Format("ToDeskAutoDetect: Active={0}, Reason=\"{1}\"", active, reason));
                sb.AppendLine("[PASS] SessionDetector executed cleanly.");
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] SessionDetector exception: " + ex.Message);
                allPassed = false;
            }

            // 4. Config 读写往返 + 非锁文件图片加载验证
            string tempCfg = Path.Combine(Path.GetTempPath(), "tps_test_" + Guid.NewGuid().ToString("N") + ".config");
            string tempImg = Path.Combine(Path.GetTempPath(), "tps_test_" + Guid.NewGuid().ToString("N") + ".png");
            Bitmap loadedBmp = null;
            try
            {
                Config c1 = Config.CreateDefault();
                c1.Display = DisplayMode.Image;
                c1.ImagePath = tempImg;
                c1.ImageFit = ImageFitMode.Fit;
                c1.HotkeyModifiers = Native.MOD_CONTROL | Native.MOD_SHIFT;
                c1.HotkeyKey = (uint)Keys.F8;
                c1.UnlockHotkeyKey = (uint)Keys.Scroll;
                c1.UnlockPhysicalOnly = false;
                c1.LockHotkeyModifiers = Native.MOD_CONTROL | Native.MOD_ALT;
                c1.LockHotkeyKey = (uint)Keys.L;
                c1.HideCursor = false;
                c1.WheelFixEnabled = false;
                c1.WheelFixPreset = WheelFilterPreset.Strong;
                c1.WheelFixOnlyInjected = false;
                c1.Save(tempCfg);

                Config c2 = Config.Load(tempCfg);
                bool cfgMatch = c2.Display == DisplayMode.Image
                    && c2.ImageFit == ImageFitMode.Fit
                    && c2.FormatHotkey() == "Control+Shift+F8"
                    && c2.FormatUnlockHotkey() == "Scroll"
                    && c2.FormatLockHotkey() == "Control+Alt+L"
                    && c2.ImagePath == tempImg
                    && !c2.HideCursor
                    && !c2.UnlockPhysicalOnly
                    && !c2.WheelFixEnabled
                    && c2.WheelFixPreset == WheelFilterPreset.Strong
                    && !c2.WheelFixOnlyInjected;

                // 验证其他单键别名与空配置（禁用热键）读写往返
                uint parsedMods;
                uint parsedKey;
                bool keyAliasesOk = Config.TryParseHotkey("Esc", out parsedMods, out parsedKey) && parsedMods == 0 && parsedKey == (uint)Keys.Escape
                    && Config.TryParseHotkey("5", out parsedMods, out parsedKey) && parsedMods == 0 && parsedKey == (uint)Keys.D5
                    && Config.FormatHotkeyString(0, (uint)Keys.D5) == "5"
                    && Config.FormatHotkeyString(0, (uint)Keys.Escape) == "Escape";

                Config cEmpty = Config.CreateDefault();
                cEmpty.HotkeyModifiers = 0;
                cEmpty.HotkeyKey = 0;
                cEmpty.UnlockHotkeyKey = 0;
                cEmpty.LockHotkeyModifiers = 0;
                cEmpty.LockHotkeyKey = 0;
                cEmpty.Save(tempCfg);
                Config cEmptyLoaded = Config.Load(tempCfg);
                bool emptyRoundTripOk = cEmptyLoaded.HotkeyKey == 0
                    && cEmptyLoaded.UnlockHotkeyKey == 0
                    && cEmptyLoaded.LockHotkeyKey == 0;

                cfgMatch = cfgMatch && keyAliasesOk && emptyRoundTripOk;

                using (Bitmap gen = new Bitmap(64, 48))
                {
                    using (Graphics g = Graphics.FromImage(gen)) { g.Clear(Color.Navy); }
                    gen.Save(tempImg, ImageFormat.Png);
                }
                loadedBmp = ImageLoader.LoadNonLockingBitmap(tempImg);
                bool imgOk = loadedBmp != null && loadedBmp.Width == 64 && loadedBmp.Height == 48;

                // 验证原始文件没有被 GDI+ 锁定，可以立即删除
                File.Delete(tempImg);
                bool nonLocking = !File.Exists(tempImg);

                sb.AppendLine(string.Format("ConfigAndImage: ConfigRoundTrip={0}, ImageLoaded={1}, NonLockingFile={2}",
                    cfgMatch, imgOk, nonLocking));

                if (!cfgMatch || !imgOk || !nonLocking)
                {
                    sb.AppendLine("[FAIL] Config round-trip or non-locking image loader failed.");
                    allPassed = false;
                }
                else
                {
                    sb.AppendLine("[PASS] Config round-trip and non-locking image loader passed.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] Config/Image test exception: " + ex.Message);
                allPassed = false;
            }
            finally
            {
                if (loadedBmp != null) loadedBmp.Dispose();
                try { if (File.Exists(tempCfg)) File.Delete(tempCfg); } catch { }
                try { if (File.Exists(tempImg)) File.Delete(tempImg); } catch { }
            }

            // 5. MagShowSystemCursor 本机光标隐藏与恢复实测
            bool magInit = false;
            try
            {
                magInit = Native.MagInitialize();
                bool magHide = magInit && Native.MagShowSystemCursor(false);
                bool magShow = magInit && Native.MagShowSystemCursor(true);
                bool magUninit = magInit && Native.MagUninitialize();
                magInit = false;

                sb.AppendLine(string.Format("CursorHiding: MagInit=True, Hide={0}, Show={1}, Uninit={2}",
                    magHide, magShow, magUninit));

                if (!magHide || !magShow || !magUninit)
                {
                    sb.AppendLine("[FAIL] MagShowSystemCursor cursor hiding test failed.");
                    allPassed = false;
                }
                else
                {
                    sb.AppendLine("[PASS] MagShowSystemCursor cursor hiding verified.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] MagShowSystemCursor exception: " + ex.Message);
                allPassed = false;
            }
            finally
            {
                if (magInit)
                {
                    try { Native.MagShowSystemCursor(true); } catch { }
                    try { Native.MagUninitialize(); } catch { }
                }
            }

            // 6. 单键解锁 & 组合键锁定热键系统注册验证
            Form hkForm = null;
            bool probeUnlockReg = false;
            bool probeLockReg = false;
            try
            {
                hkForm = new Form();
                hkForm.ShowInTaskbar = false;
                hkForm.WindowState = FormWindowState.Minimized;
                hkForm.FormBorderStyle = FormBorderStyle.None;
                IntPtr hwnd = hkForm.Handle;

                probeUnlockReg = Native.RegisterHotKey(hwnd, 9001, Native.MOD_NOREPEAT, (uint)Keys.F22);
                probeLockReg = Native.RegisterHotKey(hwnd, 9002, Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, (uint)Keys.F23);
                bool unregUnlock = !probeUnlockReg || Native.UnregisterHotKey(hwnd, 9001);
                if (unregUnlock) probeUnlockReg = false;
                bool unregLock = !probeLockReg || Native.UnregisterHotKey(hwnd, 9002);
                if (unregLock) probeLockReg = false;

                bool hkOk = unregUnlock && unregLock && !probeUnlockReg && !probeLockReg;
                // 重新校验一次真实注册成功返回值
                bool reg1 = Native.RegisterHotKey(hwnd, 9003, Native.MOD_NOREPEAT, (uint)Keys.F22);
                bool reg2 = Native.RegisterHotKey(hwnd, 9004, Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, (uint)Keys.F23);
                if (reg1) Native.UnregisterHotKey(hwnd, 9003);
                if (reg2) Native.UnregisterHotKey(hwnd, 9004);
                hkOk = hkOk && reg1 && reg2;

                sb.AppendLine(string.Format("HotkeyRegistration: SingleUnlock(F22)={0}, ComboLock(Ctrl+Alt+F23)={1}",
                    reg1, reg2));

                if (!hkOk)
                {
                    sb.AppendLine("[FAIL] RegisterHotKey probe failed.");
                    allPassed = false;
                }
                else
                {
                    sb.AppendLine("[PASS] RegisterHotKey verified for single unlock key and combo lock key.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] HotkeyRegistration exception: " + ex.Message);
                allPassed = false;
            }
            finally
            {
                if (hkForm != null)
                {
                    if (probeUnlockReg) { try { Native.UnregisterHotKey(hkForm.Handle, 9001); } catch { } }
                    if (probeLockReg) { try { Native.UnregisterHotKey(hkForm.Handle, 9002); } catch { } }
                    hkForm.Dispose();
                }
            }

            // 7. 远控鼠标滚轮低延迟防回跳状态机与独立高优先级钩子线程验证
            try
            {
                bool blk;
                // 7a. 均衡模式 (Standard, 新默认): 先建立 dirStreak>=3，再测试突发/双连毛刺全拦截 + 550ms停顿解锁 + 25ms快滚3格反向 + 物理旁路
                WheelAntiBounceFilter stdFilter = new WheelAntiBounceFilter(WheelFilterProfile.FromPreset(WheelFilterPreset.Standard));
                bool sStreak = stdFilter.ShouldPass(-120, 0x01u, 14600, true, out blk)
                    && stdFilter.ShouldPass(-120, 0x01u, 14650, true, out blk)
                    && stdFilter.ShouldPass(-120, 0x01u, 14725, true, out blk);
                bool sBurstGlitch = !stdFilter.ShouldPass(120, 0x01u, 14728, true, out blk);
                bool sDbl1 = !stdFilter.ShouldPass(120, 0x01u, 14925, true, out blk);
                bool sDbl2 = !stdFilter.ShouldPass(120, 0x01u, 14975, true, out blk);
                bool sResumeDown = stdFilter.ShouldPass(-120, 0x01u, 15251, true, out blk);
                bool sIdleRev = stdFilter.ShouldPass(120, 0x01u, 15801, true, out blk); // 550ms > 520ms -> 1st notch pass

                stdFilter.Reset();
                stdFilter.ShouldPass(-120, 0x01u, 1000, true, out blk);
                stdFilter.ShouldPass(-120, 0x01u, 1020, true, out blk);
                stdFilter.ShouldPass(-120, 0x01u, 1040, true, out blk);
                bool sR1 = !stdFilter.ShouldPass(120, 0x01u, 1120, true, out blk); // >70ms -> pending=1
                bool sCluster = !stdFilter.ShouldPass(120, 0x01u, 1125, true, out blk); // 5ms<15ms cluster -> stays pending=1
                bool sR2 = !stdFilter.ShouldPass(120, 0x01u, 1145, true, out blk); // 20ms>=15ms -> pending=2
                bool sR3 = stdFilter.ShouldPass(120, 0x01u, 1170, true, out blk); // 25ms>=15ms -> pending=3 -> PASS
                bool sPhys = stdFilter.ShouldPass(-120, 0x00u, 1180, true, out blk); // flags=0 bypass

                bool stdOk = sStreak && sBurstGlitch && sDbl1 && sDbl2 && sResumeDown && sIdleRev
                    && sR1 && sCluster && sR2 && sR3 && sPhys;

                // 7b. 极速模式 (Mild/Fast, 2格反向)
                WheelAntiBounceFilter fastFilter = new WheelAntiBounceFilter(WheelFilterProfile.FromPreset(WheelFilterPreset.Mild));
                bool fastOk = fastFilter.ShouldPass(-120, 0x01u, 1000, true, out blk)
                    && fastFilter.ShouldPass(-120, 0x01u, 1020, true, out blk)
                    && fastFilter.ShouldPass(-120, 0x01u, 1040, true, out blk)
                    && !fastFilter.ShouldPass(120, 0x01u, 1090, true, out blk) // <=85ms burst glitch
                    && !fastFilter.ShouldPass(120, 0x01u, 1140, true, out blk) // >85ms pending=1
                    && fastFilter.ShouldPass(120, 0x01u, 1160, true, out blk); // >=15ms pending=2 -> PASS

                // 7c. 强力模式 (Strong)
                WheelAntiBounceFilter strongFilter = new WheelAntiBounceFilter(WheelFilterProfile.FromPreset(WheelFilterPreset.Strong));
                bool strongOk = strongFilter.ShouldPass(-120, 0x01u, 14600, true, out blk)
                    && strongFilter.ShouldPass(-120, 0x01u, 14650, true, out blk)
                    && strongFilter.ShouldPass(-120, 0x01u, 14725, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 14728, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 14925, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 14975, true, out blk)
                    && strongFilter.ShouldPass(-120, 0x01u, 15251, true, out blk)
                    && strongFilter.ShouldPass(120, 0x01u, 16011, true, out blk); // 760ms > 750ms

                bool filterOk = stdOk && fastOk && strongOk;

                // 7d. 回归测试 1：首格零预热保护（突发毛刺与 200ms 延迟毛刺均被拦截，不误翻方向）
                strongFilter.Reset();
                bool reg1 = strongFilter.ShouldPass(120, 0x01u, 1000, true, out blk)
                    && !strongFilter.ShouldPass(-120, 0x01u, 1005, true, out blk)
                    && !strongFilter.ShouldPass(-120, 0x01u, 1200, true, out blk)
                    && strongFilter.ShouldPass(120, 0x01u, 1250, true, out blk);

                // 7e. 回归测试 2：强力模式高频反向不饿死（15ms 间隔连续上滑必须在 1190ms 内翻转放行）
                strongFilter.Reset();
                bool reg2 = strongFilter.ShouldPass(-120, 0x01u, 1000, true, out blk)
                    && strongFilter.ShouldPass(-120, 0x01u, 1020, true, out blk)
                    && strongFilter.ShouldPass(-120, 0x01u, 1040, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 1130, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 1145, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 1160, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 1175, true, out blk)
                    && strongFilter.ShouldPass(120, 0x01u, 1190, true, out blk);

                // 7f. 回归测试 3：反转途中混入单次旧方向毛刺不被死锁陷阱拖住
                strongFilter.Reset();
                bool reg3 = strongFilter.ShouldPass(-120, 0x01u, 0, true, out blk)
                    && strongFilter.ShouldPass(-120, 0x01u, 25, true, out blk)
                    && strongFilter.ShouldPass(-120, 0x01u, 50, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 140, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 175, true, out blk)
                    && !strongFilter.ShouldPass(-120, 0x01u, 200, true, out blk)
                    && strongFilter.ShouldPass(120, 0x01u, 230, true, out blk)
                    && !strongFilter.ShouldPass(-120, 0x01u, 260, true, out blk)
                    && strongFilter.ShouldPass(120, 0x01u, 290, true, out blk);

                // 7g. 回归测试 4：闲置后首格误碰毛刺，60ms 内可顺畅纠正到正确方向
                strongFilter.Reset();
                bool reg4 = strongFilter.ShouldPass(-120, 0x01u, 0, true, out blk)
                    && !strongFilter.ShouldPass(120, 0x01u, 30, true, out blk)
                    && strongFilter.ShouldPass(120, 0x01u, 60, true, out blk);

                // 7h. 回归测试 5：持续同向滚动中夹杂孤立毛刺不会误翻转方向
                strongFilter.Reset();
                long t = 1000;
                bool reg5 = true;
                for (int round = 0; round < 3; round++)
                {
                    reg5 = reg5 && strongFilter.ShouldPass(-120, 0x01u, t, true, out blk); t += 30;
                    reg5 = reg5 && strongFilter.ShouldPass(-120, 0x01u, t, true, out blk); t += 30;
                    reg5 = reg5 && strongFilter.ShouldPass(-120, 0x01u, t, true, out blk); t += 100;
                    reg5 = reg5 && !strongFilter.ShouldPass(120, 0x01u, t, true, out blk); t += 40;
                }

                // 7i. 回归测试 6：自适应 P90 动态学习（确认 160ms 与 180ms 毛刺后自动提升窗口，并拦截后续 150ms 抖动）
                WheelAntiBounceFilter autoFilter = new WheelAntiBounceFilter(WheelFilterProfile.FromPreset(WheelFilterPreset.Auto));
                bool reg6 = autoFilter.ShouldPass(-120, 0x01u, 1000, true, out blk)
                    && autoFilter.ShouldPass(-120, 0x01u, 1030, true, out blk)
                    && autoFilter.ShouldPass(-120, 0x01u, 1060, true, out blk)
                    && !autoFilter.ShouldPass(120, 0x01u, 1220, true, out blk) // 160ms opp -> blocked
                    && autoFilter.ShouldPass(-120, 0x01u, 1280, true, out blk) // confirmed bounce 160ms -> win=185ms
                    && !autoFilter.ShouldPass(120, 0x01u, 1460, true, out blk) // 180ms opp -> blocked
                    && autoFilter.ShouldPass(-120, 0x01u, 1520, true, out blk) // confirmed bounce 180ms -> win=205ms
                    && autoFilter.ShouldPass(-120, 0x01u, 1830, true, out blk)
                    && autoFilter.ShouldPass(-120, 0x01u, 1860, true, out blk)
                    && autoFilter.ShouldPass(-120, 0x01u, 1890, true, out blk)
                    && !autoFilter.ShouldPass(120, 0x01u, 2040, true, out blk) // 150ms <= 205ms burst blocked
                    && autoFilter.AdaptiveSampleCount >= 2
                    && autoFilter.AdaptiveWindowMs >= 180
                    && autoFilter.AdaptiveWindowMs <= 280;

                // 7j. 回归测试 7：速度感知（Smart Momentum 慢速微调时，均衡档由 3 格自动放宽到 2 格反转）
                stdFilter.Reset();
                bool reg7 = stdFilter.ShouldPass(-120, 0x01u, 1000, true, out blk)
                    && stdFilter.ShouldPass(-120, 0x01u, 1220, true, out blk)
                    && stdFilter.ShouldPass(-120, 0x01u, 1440, true, out blk)
                    && !stdFilter.ShouldPass(120, 0x01u, 1540, true, out blk) // 1st opposite blocked
                    && stdFilter.ShouldPass(120, 0x01u, 1580, true, out blk); // 2nd opposite flips & passes

                // 7k. 回归测试 8：水平滚轮独立通道隔离 + 内存级诊断轨迹导出
                bool reg8 = false;
                string traceReport = string.Empty;
                using (WheelAntiBounceEngine traceEng = new WheelAntiBounceEngine())
                {
                    bool v1 = traceEng.ProcessWheelEvent(Native.WM_MOUSEWHEEL, -120, 0x01u, 1000, out blk);
                    bool v2 = traceEng.ProcessWheelEvent(Native.WM_MOUSEWHEEL, -120, 0x01u, 1030, out blk);
                    bool v3 = traceEng.ProcessWheelEvent(Native.WM_MOUSEWHEEL, -120, 0x01u, 1060, out blk);
                    bool h1 = traceEng.ProcessWheelEvent(Native.WM_MOUSEHWHEEL, 120, 0x01u, 1070, out blk);
                    bool h2 = traceEng.ProcessWheelEvent(Native.WM_MOUSEHWHEEL, 120, 0x01u, 1100, out blk);
                    bool h3 = traceEng.ProcessWheelEvent(Native.WM_MOUSEHWHEEL, 120, 0x01u, 1130, out blk);
                    bool vGlitch = !traceEng.ProcessWheelEvent(Native.WM_MOUSEWHEEL, 120, 0x01u, 1140, out blk);
                    bool hPass = traceEng.ProcessWheelEvent(Native.WM_MOUSEHWHEEL, 120, 0x01u, 1150, out blk);
                    bool hGlitch = !traceEng.ProcessWheelEvent(Native.WM_MOUSEHWHEEL, -120, 0x01u, 1160, out blk);
                    bool vPass = traceEng.ProcessWheelEvent(Native.WM_MOUSEWHEEL, -120, 0x01u, 1170, out blk);
                    traceReport = traceEng.ExportTraceReport("Standard");
                    reg8 = v1 && v2 && v3 && h1 && h2 && h3 && vGlitch && hPass && hGlitch && vPass
                        && traceReport.IndexOf(" V  delta=", StringComparison.Ordinal) >= 0
                        && traceReport.IndexOf(" H  delta=", StringComparison.Ordinal) >= 0
                        && traceReport.IndexOf("BLOCK", StringComparison.Ordinal) >= 0
                        && traceReport.IndexOf("PASS", StringComparison.Ordinal) >= 0;
                }

                bool regressionOk = reg1 && reg2 && reg3 && reg4 && reg5 && reg6 && reg7 && reg8;
                filterOk = filterOk && regressionOk;

                bool hookStartOk = false;
                bool hookStopOk = false;
                using (WheelAntiBounceEngine eng = new WheelAntiBounceEngine())
                {
                    hookStartOk = eng.ApplySettings(true, WheelFilterPreset.Standard, true) && eng.IsHookActive;
                    eng.StopHook();
                    hookStopOk = !eng.IsHookActive;
                }

                sb.AppendLine(string.Format("WheelAntiBounce: FilterLogic={0}(Reg={1}), HookStart={2}, HookStop={3}",
                    filterOk, regressionOk, hookStartOk, hookStopOk));

                if (!filterOk || !hookStartOk || !hookStopOk)
                {
                    sb.AppendLine("[FAIL] WheelAntiBounce filter or dedicated WH_MOUSE_LL hook thread verification failed.");
                    allPassed = false;
                }
                else
                {
                    sb.AppendLine("[PASS] WheelAntiBounce low-latency filter and dedicated WH_MOUSE_LL hook thread verified.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] WheelAntiBounce exception: " + ex.Message);
                allPassed = false;
            }

            // 8. 顶层 Z 序抢占压制验证（防 TopMost 悬浮提示条遮挡）
            OverlayForm ovProbe = null;
            Form rivalForm = null;
            IntPtr testHook = IntPtr.Zero;
            try
            {
                Rectangle zRect = new Rectangle(120, 120, 120, 120);
                ovProbe = new OverlayForm(zRect);
                ovProbe.Show();
                ovProbe.ApplyCaptureProtectionAndBounds();
                HashSet<IntPtr> selfSet = new HashSet<IntPtr>();
                selfSet.Add(ovProbe.Handle);
                ovProbe.SetSiblingOverlays(selfSet);

                rivalForm = new Form();
                rivalForm.AutoScaleMode = AutoScaleMode.None;
                rivalForm.FormBorderStyle = FormBorderStyle.None;
                rivalForm.ShowInTaskbar = false;
                rivalForm.StartPosition = FormStartPosition.Manual;
                rivalForm.TopMost = true;
                rivalForm.Bounds = zRect;
                rivalForm.Show();
                Native.SetWindowPos(rivalForm.Handle, Native.HWND_TOPMOST,
                    zRect.X, zRect.Y, zRect.Width, zRect.Height, Native.SWP_NOACTIVATE);

                bool aboveBefore = Native.HasVisibleSameBandWindowAbove(ovProbe.Handle, selfSet);
                ovProbe.ForceTopMost(false, selfSet);
                bool aboveAfter = Native.HasVisibleSameBandWindowAbove(ovProbe.Handle, selfSet);

                Native.WinEventDelegate dummyCb = delegate(IntPtr hHook, uint evt, IntPtr hw, int obj, int ch, uint th, uint tm) { };
                testHook = Native.SetWinEventHook(
                    Native.EVENT_SYSTEM_FOREGROUND,
                    Native.EVENT_SYSTEM_FOREGROUND,
                    IntPtr.Zero,
                    dummyCb,
                    0,
                    0,
                    Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
                bool hookOk = testHook != IntPtr.Zero && Native.UnhookWinEvent(testHook);
                if (hookOk) testHook = IntPtr.Zero;
                GC.KeepAlive(dummyCb);

                sb.AppendLine(string.Format("ZOrderGuard: AboveBefore={0}, AboveAfter={1}, WinEventHook={2}",
                    aboveBefore, aboveAfter, hookOk));

                if (!aboveBefore || aboveAfter || !hookOk)
                {
                    sb.AppendLine("[FAIL] Z-order guard failed to detect/reclaim top position or install WinEventHook.");
                    allPassed = false;
                }
                else
                {
                    sb.AppendLine("[PASS] Z-order guard reclaimed top position over rival TopMost window and verified WinEventHook.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] ZOrderGuard exception: " + ex.Message);
                allPassed = false;
            }
            finally
            {
                if (testHook != IntPtr.Zero) { try { Native.UnhookWinEvent(testHook); } catch { } }
                if (rivalForm != null) { try { rivalForm.Close(); rivalForm.Dispose(); } catch { } }
                if (ovProbe != null) { try { ovProbe.Hide(); ovProbe.Dispose(); } catch { } }
            }

            // 9. 单键解锁物理/远控注入键盘信号隔离与 WH_KEYBOARD_LL 钩子线程验证
            Form kbDummyForm = null;
            try
            {
                uint vk6 = (uint)Keys.D6;
                uint vk7 = (uint)Keys.D7;
                bool ev1 = PhysicalUnlockEvaluator.ShouldTrigger(Native.WM_KEYDOWN, vk6, 0x00u, vk6, true, false); // 本机物理 6 -> true
                bool ev2 = !PhysicalUnlockEvaluator.ShouldTrigger(Native.WM_KEYDOWN, vk6, Native.LLKHF_INJECTED, vk6, true, false); // 远控注入 6 -> false
                bool ev3 = !PhysicalUnlockEvaluator.ShouldTrigger(Native.WM_KEYDOWN, vk6, Native.LLKHF_LOWER_IL_INJECTED, vk6, true, false); // 低权限注入 6 -> false
                bool ev4 = !PhysicalUnlockEvaluator.ShouldTrigger(Native.WM_KEYDOWN, vk6, 0x00u, vk6, true, true); // 本机 Shift+6 -> false
                bool ev5 = !PhysicalUnlockEvaluator.ShouldTrigger(Native.WM_KEYDOWN, vk7, 0x00u, vk6, true, false); // 其他键 7 -> false
                bool ev6 = PhysicalUnlockEvaluator.ShouldTrigger(Native.WM_KEYDOWN, vk6, Native.LLKHF_INJECTED, vk6, false, false); // physicalOnly=false -> true
                bool evalOk = ev1 && ev2 && ev3 && ev4 && ev5 && ev6;

                kbDummyForm = new Form();
                kbDummyForm.ShowInTaskbar = false;
                kbDummyForm.WindowState = FormWindowState.Minimized;
                kbDummyForm.FormBorderStyle = FormBorderStyle.None;
                IntPtr kbHwnd = kbDummyForm.Handle;

                bool kbStartOk = false;
                bool kbStopOk = false;
                using (PhysicalUnlockHookEngine kbEng = new PhysicalUnlockHookEngine())
                {
                    kbStartOk = kbEng.Start(kbHwnd, vk6, true) && kbEng.IsHookActive;
                    kbEng.Stop();
                    kbStopOk = !kbEng.IsHookActive;
                }

                sb.AppendLine(string.Format("PhysicalUnlockGuard: EvalLogic={0}, HookStart={1}, HookStop={2}",
                    evalOk, kbStartOk, kbStopOk));

                if (!evalOk || !kbStartOk || !kbStopOk)
                {
                    sb.AppendLine("[FAIL] PhysicalUnlockGuard evaluator or WH_KEYBOARD_LL hook verification failed.");
                    allPassed = false;
                }
                else
                {
                    sb.AppendLine("[PASS] PhysicalUnlockGuard evaluator and WH_KEYBOARD_LL hook thread verified.");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("[FAIL] PhysicalUnlockGuard exception: " + ex.Message);
                allPassed = false;
            }
            finally
            {
                if (kbDummyForm != null) { try { kbDummyForm.Dispose(); } catch { } }
            }

            sb.AppendLine("OVERALL: " + (allPassed ? "PASS" : "FAIL"));
            File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
            return allPassed ? 0 : 1;
        }

        private static double MeasureMagentaRatio(Rectangle rect)
        {
            int hits = 0;
            int total = 0;
            using (Bitmap cap = new Bitmap(rect.Width, rect.Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(cap))
                {
                    g.CopyFromScreen(rect.Location, Point.Empty, rect.Size);
                }
                for (int y = 4; y < rect.Height - 4; y += 6)
                {
                    for (int x = 4; x < rect.Width - 4; x += 6)
                    {
                        Color p = cap.GetPixel(x, y);
                        total++;
                        if (p.R > 235 && p.G < 20 && p.B > 235)
                        {
                            hits++;
                        }
                    }
                }
            }
            return total > 0 ? (double)hits / total : 0.0;
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Native.InitDpiAwareness();

            if (args != null && args.Length > 0)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (args[i].Equals("--self-test", StringComparison.OrdinalIgnoreCase))
                    {
                        string outPath = Path.Combine(Path.GetTempPath(), "todesk_privacy_selfcheck.txt");
                        if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                        {
                            outPath = args[i + 1];
                        }
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        return SelfTestRunner.Run(outPath);
                    }
                    if (args[i].Equals("--preview-panel", StringComparison.OrdinalIgnoreCase))
                    {
                        string pngPath = Path.Combine(Path.GetTempPath(), "tps_panel_preview.png");
                        if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                        {
                            pngPath = args[i + 1];
                        }
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        using (ControlPanel preview = new ControlPanel(null))
                        {
                            preview.UpdateState(true, Config.CreateDefault(), "ToDesk 窗口:TODESK_CLIENT", false, 12);
                            CaptureFormPreview(preview, pngPath);
                        }
                        return 0;
                    }
                    if (args[i].Equals("--preview-hotkey-dialog", StringComparison.OrdinalIgnoreCase))
                    {
                        string pngPath = Path.Combine(Path.GetTempPath(), "tps_hotkey_preview.png");
                        if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                        {
                            pngPath = args[i + 1];
                        }
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        using (HotkeySettingsDialog preview = new HotkeySettingsDialog(Config.CreateDefault(), null))
                        {
                            CaptureFormPreview(preview, pngPath);
                        }
                        return 0;
                    }
                }
            }

            bool createdNew;
            Mutex mutex = new Mutex(true, "ToDeskModPlus_SingleInstance", out createdNew);
            if (!createdNew)
            {
                MessageBox.Show("ToDesk MOD+ 已经在运行中，请查看系统托盘图标。", "ToDesk MOD+",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AppContext());
            GC.KeepAlive(mutex);
            return 0;
        }

        private static void CaptureFormPreview(Form form, string pngPath)
        {
            form.Show();
            Application.DoEvents();
            Thread.Sleep(120);
            Application.DoEvents();
            using (Bitmap bmp = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                bmp.Save(pngPath, ImageFormat.Png);
            }
            form.Hide();
        }
    }
}
