using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using WinForms = System.Windows.Forms;

namespace VIctoryDevLauncher
{
    public class LauncherConfig
    {
        public string GameExe { get; set; }
        public string EngineExe { get; set; }
        public string RtSkipFile { get; set; }
        public string DataDir { get; set; }
        public string CacheDir { get; set; }
        public string StreamCacheDir { get; set; }

        public int PresetIndex { get; set; }
        public string ConsoleProfile { get; set; }
        public int TextureMax { get; set; }
        public int FpsMax { get; set; }
        public int StreamCacheGb { get; set; }
        public string LogLevel { get; set; }

        public bool ShowPanel { get; set; }
        public bool FrameGen { get; set; }
        public bool AntiStutterExtra { get; set; }
        public bool Rx6600SafeMode { get; set; }
        public bool WatchdogBypass { get; set; }
        public bool SwitchToConsoleOnLaunch { get; set; }
        public int ConfigVersion { get; set; }
        public bool AutoAdaptPc { get; set; }
        public string HardwareSignature { get; set; }
        public bool LevelsOnDemand { get; set; }
        public bool TextureFavorReused { get; set; }
        public int TextureKeepMode { get; set; }
        public int TextureRoomPercent { get; set; }
        public bool PcCleanSharpness { get; set; }
        public int PcAniso { get; set; }
        public int PcWorldQuality { get; set; }
        public int PcIndoorLightMode { get; set; }
        public bool PcAmbientEnhance { get; set; }
        public bool PcDisableHeavyRt { get; set; }
        public bool PcWaterSsr { get; set; }
        public bool PcVrsRdna2 { get; set; }
        public bool PcLowLatency { get; set; }
        public bool MouseLook { get; set; }
        public string MouseSens { get; set; }
        public int CpuThreadProfile { get; set; }
        public bool CpuBufferOffload { get; set; }
        public bool PcKeepSnapshots { get; set; }
        public bool PcRamRelief { get; set; }
        public bool PcAsyncCompute { get; set; }
        public bool PcBorderless { get; set; }
        public bool PcBorderlessDpi { get; set; }
        public string PcDisplayMode { get; set; }
        public bool PcControlsRemap { get; set; }

        public int CardBuffersMb { get; set; }
        public int PressureFreeMb { get; set; }
        public int WideThreads { get; set; }
        public string ExtraTitleArgs { get; set; }
        public string ExtraEnvLines { get; set; }

        public LauncherConfig()
        {
            GameExe = "";
            EngineExe = "";
            RtSkipFile = "";
            DataDir = "";
            CacheDir = "";
            StreamCacheDir = "";
            PresetIndex = 0;
            ConsoleProfile = "series-s";
            TextureMax = 1024;
            FpsMax = 0;
            StreamCacheGb = 6;
            LogLevel = "error";
            ShowPanel = false;
            FrameGen = false;
            AntiStutterExtra = true;
            Rx6600SafeMode = true;
            WatchdogBypass = true;
            SwitchToConsoleOnLaunch = false;
            ConfigVersion = 19;
            AutoAdaptPc = true;
            HardwareSignature = "";
            LevelsOnDemand = false;
            TextureFavorReused = false;
            TextureKeepMode = 2;
            TextureRoomPercent = 90;
            PcCleanSharpness = true;
            PcAniso = 16;
            PcWorldQuality = 0;
            PcIndoorLightMode = 1;
            PcAmbientEnhance = true;
            PcDisableHeavyRt = true;
            PcWaterSsr = false;
            PcVrsRdna2 = false;
            PcLowLatency = true;
            MouseLook = true;
            MouseSens = "1.0";
            CpuThreadProfile = 0;
            CpuBufferOffload = false;
            PcKeepSnapshots = false;
            PcRamRelief = true;
            PcAsyncCompute = true;
            PcBorderless = true;
            PcBorderlessDpi = false;
            PcDisplayMode = "";
            PcControlsRemap = true;
            CardBuffersMb = 1024;
            PressureFreeMb = 256;
            WideThreads = 12;
            ExtraTitleArgs = "";
            ExtraEnvLines = "";
        }

        private static string FirstExistingFile(params string[] candidates)
        {
            for (int i = 0; i < candidates.Length; i++)
            {
                try
                {
                    if (string.IsNullOrEmpty(candidates[i])) continue;
                    string full = Path.GetFullPath(candidates[i]);
                    if (File.Exists(full)) return full;
                }
                catch { }
            }
            return "";
        }

        public static LauncherConfig CreateDefaults(string appDir)
        {
            LauncherConfig c = new LauncherConfig();
            c.EngineExe = FirstExistingFile(
                Path.Combine(appDir, "engine", "victory.exe"),
                Path.Combine(appDir, "victory.exe"),
                @"C:\GTA6-game\engine\victory.exe"
            );
            if (string.IsNullOrEmpty(c.EngineExe))
                c.EngineExe = Path.Combine(appDir, "engine", "victory.exe");

            c.RtSkipFile = FirstExistingFile(
                Path.Combine(appDir, "engine", "speaks-opt-shaders.txt"),
                Path.Combine(appDir, "speaks-opt-shaders.txt"),
                @"C:\GTA6-game\engine\speaks-opt-shaders.txt",
                Path.Combine(appDir, "engine", "blur.txt"),
                Path.Combine(appDir, "blur.txt"),
                @"C:\GTA6-game\engine\blur.txt"
            );
            if (string.IsNullOrEmpty(c.RtSkipFile))
                c.RtSkipFile = Path.Combine(appDir, "engine", "speaks-opt-shaders.txt");

            c.GameExe = FirstExistingFile(
                Path.Combine(appDir, "game_scarlett_master.exe"),
                Path.Combine(appDir, "..", "game_scarlett_master.exe"),
                @"C:\GTA6-game\game_scarlett_master.exe"
            );

            // Preserve existing saves/settings in victory-data (never write caches inside .victory-root)
            bool insideVictoryRoot = HasVictoryRootAncestor(appDir);
            string safeBase = insideVictoryRoot
                ? (Directory.Exists(@"C:\GTA6-game")
                    ? @"C:\GTA6-game"
                    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SpeaksDevs-VIctory", "data"))
                : appDir;

            c.DataDir = Path.Combine(safeBase, "victory-data");
            c.CacheDir = Path.Combine(safeBase, "victory-cache-v13");
            c.StreamCacheDir = Path.Combine(safeBase, "victory-stream-cache");

            ApplyHardwareProfile(c, HardwareProbe.Detect(), true);
            return c;
        }

        public static void ApplyHardwareProfile(LauncherConfig c, HardwareInfo hw, bool preserveCustomPaths)
        {
            if (c == null || hw == null) return;
            c.ConfigVersion = 19;
            c.HardwareSignature = hw.Signature;
            c.PcDisplayMode = hw.NativeMode;
            c.PcCleanSharpness = true;
            c.PcWorldQuality = 0;
            c.PcIndoorLightMode = 1;
            c.PcAmbientEnhance = true;
            c.PcDisableHeavyRt = true;
            c.PcVrsRdna2 = false;
            c.PcLowLatency = true;
            c.PcKeepSnapshots = false;
            c.PcAsyncCompute = (hw.GpuVendor == "AMD" || hw.GpuVendor == "NVIDIA" || hw.VramMb >= 4096);
            c.PcBorderless = true; // VICTORY_FULLSCREEN=1 (DirectFlip + AMD AFMF 2 ready)
            c.PcControlsRemap = true;
            c.MouseLook = true;
            if (string.IsNullOrEmpty(c.MouseSens)) c.MouseSens = "1.0";
            c.AntiStutterExtra = true;
            c.WatchdogBypass = true;
            c.ShowPanel = false;
            // Engine v14 built-in FG (DLSS FG / FSR 3 FG) requires NVIDIA DLSS upscaling; AMD RX 6000/7000 uses Adrenalin AFMF 2
            c.FrameGen = (hw.GpuVendor == "NVIDIA");
            c.CpuBufferOffload = false;
            c.CpuThreadProfile = 0;
            c.TextureFavorReused = false;
            c.FpsMax = 0;
            c.LogLevel = "error";

            // GPU VRAM & throughput adaptation
            int pixels = hw.NativeWidth * hw.NativeHeight;
            if (hw.VramMb >= 10500)
            {
                c.ConsoleProfile = (hw.VramMb >= 15000 && hw.TotalRamGb >= 24.0) ? "series-x" : "series-s";
                c.TextureMax = (hw.VramMb >= 15000) ? 2048 : 1536;
                c.LevelsOnDemand = false;
                c.TextureKeepMode = 1;
                c.TextureRoomPercent = 92;
                c.CardBuffersMb = (hw.VramMb >= 15000) ? 1536 : 1280;
                c.PcAniso = 16;
                c.PcWaterSsr = (hw.VramMb >= 15000);
                c.Rx6600SafeMode = true;
                c.PresetIndex = (hw.VramMb >= 15000 && pixels <= 2073600) ? 4 : 0;
            }
            else if (hw.VramMb >= 5500)
            {
                c.ConsoleProfile = "series-s";
                c.TextureMax = 1024;
                c.LevelsOnDemand = false;
                c.TextureKeepMode = 2;
                c.TextureRoomPercent = 90;
                c.CardBuffersMb = 1024;
                c.PcAniso = 16;
                c.PcWaterSsr = false;
                c.Rx6600SafeMode = true;
                c.PresetIndex = 0;
            }
            else
            {
                c.ConsoleProfile = "series-s";
                c.TextureMax = (hw.VramMb >= 3800) ? 768 : 512;
                c.LevelsOnDemand = false;
                c.TextureKeepMode = 2;
                c.TextureRoomPercent = 86;
                c.CardBuffersMb = 512;
                c.PcAniso = 16;
                c.PcWaterSsr = false;
                c.Rx6600SafeMode = true;
                c.PresetIndex = 2;
            }

            // Engine v16 verified CPU thread scaling (12 WIDE + 8 LAND threads on 8C/16T gave +26% walking FPS)
            c.WideThreads = Math.Max(4, Math.Min(12, Math.Max(hw.PhysicalCores, hw.LogicalThreads - 4)));

            // System RAM adaptation (HELD_LEVELS=1 + INPLACE=0 prevents 0xc0000005 crash on <=16 GB RAM PCs)
            if (hw.TotalRamGb <= 20.5)
            {
                c.PcRamRelief = true;
                c.PressureFreeMb = 256;
            }
            else
            {
                c.PcRamRelief = false;
                c.PressureFreeMb = 512;
            }

            // Stream cache adaptation by free disk space
            int targetCacheGb = (hw.TotalRamGb >= 22.0 && hw.VramMb >= 10500) ? 8 : 6;
            try
            {
                string probe = !string.IsNullOrEmpty(c.StreamCacheDir) ? c.StreamCacheDir : (preserveCustomPaths ? @"C:\" : "");
                if (!string.IsNullOrEmpty(probe))
                {
                    DriveInfo di = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(probe)));
                    double freeGb = di.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                    if (freeGb < 7.0) targetCacheGb = 0;
                    else if (freeGb < 12.0) targetCacheGb = 4;
                    else if (targetCacheGb > (int)Math.Floor(freeGb - 6.0)) targetCacheGb = Math.Max(4, (int)Math.Floor(freeGb - 6.0));
                }
            }
            catch { }
            c.StreamCacheGb = targetCacheGb;
        }

        public static bool HasVictoryRootAncestor(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            try
            {
                DirectoryInfo cur = new DirectoryInfo(Path.GetFullPath(path));
                while (cur != null)
                {
                    if (File.Exists(Path.Combine(cur.FullName, ".victory-root")))
                    {
                        return true;
                    }
                    cur = cur.Parent;
                }
            }
            catch { }
            return false;
        }
    }

    public class PresetInfo
    {
        public string Name;
        public string Description;
        public string DisplayMode;
        public string RenderScale;
        public string Sharpen;
        public string OwnUpscaler;

        public PresetInfo(string name, string desc, string displayMode, string renderScale, string sharpen, string ownUpscaler)
        {
            Name = name;
            Description = desc;
            DisplayMode = displayMode;
            RenderScale = renderScale;
            Sharpen = sharpen;
            OwnUpscaler = ownUpscaler;
        }
    }

    public static class NativeMemory
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        public static bool GetMemoryGb(out double freeGb, out double totalGb)
        {
            freeGb = 0;
            totalGb = 0;
            MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
            mem.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            if (GlobalMemoryStatusEx(ref mem))
            {
                freeGb = mem.ullAvailPhys / (1024.0 * 1024.0 * 1024.0);
                totalGb = mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0);
                return true;
            }
            return false;
        }
    }

    public sealed class HardwareInfo
    {
        public string GpuName = "GPU D3D12 Padrão";
        public string GpuVendor = "Outro";
        public uint GpuVendorId;
        public uint GpuDeviceId;
        public int VramMb = 8192;
        public string CpuName = "CPU Multi-Core";
        public int PhysicalCores = 4;
        public int LogicalThreads = 8;
        public double TotalRamGb = 16.0;
        public double FreeRamGb = 8.0;
        public int NativeWidth = 1440;
        public int NativeHeight = 900;
        public int RefreshHz = 60;

        public string NativeMode { get { return NativeWidth + "x" + NativeHeight; } }
        public string ShortGpu
        {
            get
            {
                string g = GpuName.Replace("AMD Radeon ", "").Replace("NVIDIA GeForce ", "").Replace("Intel(R) ", "").Replace("(TM)", "").Trim();
                if (g.Length > 26) g = g.Substring(0, 26).Trim();
                return g;
            }
        }
        public string ShortCpu
        {
            get
            {
                string p = CpuName.Replace("AMD ", "").Replace("Intel(R) Core(TM) ", "").Replace(" Processor", "").Replace(" 8-Core", "").Replace(" 6-Core", "").Replace(" 12-Core", "").Replace(" 16-Core", "").Trim();
                if (p.Length > 22) p = p.Substring(0, 22).Trim();
                return p;
            }
        }
        public string ShortLabel { get { return string.Format(CultureInfo.InvariantCulture, "{0} {1:F0} GB + {2} ({3}C/{4}T)", ShortGpu, VramMb / 1024.0, ShortCpu, PhysicalCores, LogicalThreads); } }
        public string FullSummary { get { return string.Format(CultureInfo.InvariantCulture, "{0} ({1} MB VRAM) • {2} ({3}C/{4}T) • {5:F0} GB RAM • {6}×{7}@{8}Hz", GpuName, VramMb, CpuName, PhysicalCores, LogicalThreads, TotalRamGb, NativeWidth, NativeHeight, RefreshHz); } }
        public string Signature { get { return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}|{5}x{6}", GpuName, VramMb, PhysicalCores, LogicalThreads, (int)Math.Round(TotalRamGb), NativeWidth, NativeHeight); } }
    }

    public static class HardwareProbe
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DXGI_ADAPTER_DESC1
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string Description;
            public uint VendorId;
            public uint DeviceId;
            public uint SubSysId;
            public uint Revision;
            public UIntPtr DedicatedVideoMemory;
            public UIntPtr DedicatedSystemMemory;
            public UIntPtr SharedSystemMemory;
            public long AdapterLuid;
            public uint Flags;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DEVMODEW
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public ushort dmSpecVersion;
            public ushort dmDriverVersion;
            public ushort dmSize;
            public ushort dmDriverExtra;
            public uint dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public uint dmDisplayOrientation;
            public uint dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;
            public ushort dmLogPixels;
            public uint dmBitsPerPel;
            public uint dmPelsWidth;
            public uint dmPelsHeight;
            public uint dmDisplayFlags;
            public uint dmDisplayFrequency;
        }

        [DllImport("dxgi.dll")]
        private static extern int CreateDXGIFactory1(ref Guid riid, out IntPtr ppFactory);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool EnumDisplaySettingsW(string lpszDeviceName, int iModeNum, ref DEVMODEW lpDevMode);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetLogicalProcessorInformationEx(int RelationshipType, IntPtr Buffer, ref int ReturnedLength);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate uint ReleaseFn(IntPtr self);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int EnumAdapters1Fn(IntPtr factory, uint adapter, out IntPtr ppAdapter);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetDesc1Fn(IntPtr adapter, out DXGI_ADAPTER_DESC1 desc);

        private static HardwareInfo _cached;

        public static HardwareInfo Detect(bool forceRefresh = false)
        {
            if (_cached != null && !forceRefresh) return _cached;
            HardwareInfo info = new HardwareInfo();

            info.LogicalThreads = Math.Max(2, Environment.ProcessorCount);
            info.PhysicalCores = DetectPhysicalCores(info.LogicalThreads);
            try
            {
                string rawCpu = Microsoft.Win32.Registry.GetValue(
                    @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0",
                    "ProcessorNameString", "") as string;
                if (!string.IsNullOrWhiteSpace(rawCpu))
                {
                    info.CpuName = Regex.Replace(rawCpu.Trim(), @"\s+", " ");
                }
            }
            catch { }

            double freeGb, totalGb;
            if (NativeMemory.GetMemoryGb(out freeGb, out totalGb) && totalGb > 0.5)
            {
                info.FreeRamGb = freeGb;
                info.TotalRamGb = totalGb;
            }

            try
            {
                DEVMODEW dm = new DEVMODEW();
                dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODEW));
                if (EnumDisplaySettingsW(null, -1, ref dm) && dm.dmPelsWidth >= 640 && dm.dmPelsHeight >= 480)
                {
                    info.NativeWidth = (int)dm.dmPelsWidth;
                    info.NativeHeight = (int)dm.dmPelsHeight;
                    info.RefreshHz = dm.dmDisplayFrequency > 0 ? (int)dm.dmDisplayFrequency : 60;
                }
            }
            catch { }

            DetectBestDxgiGpu(info);
            _cached = info;
            return info;
        }

        private static int DetectPhysicalCores(int logicalFallback)
        {
            try
            {
                int len = 0;
                GetLogicalProcessorInformationEx(0, IntPtr.Zero, ref len);
                if (len > 0)
                {
                    IntPtr buf = Marshal.AllocHGlobal(len);
                    try
                    {
                        if (GetLogicalProcessorInformationEx(0, buf, ref len))
                        {
                            int cores = 0;
                            int offset = 0;
                            while (offset + 8 <= len)
                            {
                                int rel = Marshal.ReadInt32(buf, offset);
                                int size = Marshal.ReadInt32(buf, offset + 4);
                                if (rel == 0) cores++;
                                if (size <= 0) break;
                                offset += size;
                            }
                            if (cores > 0) return cores;
                        }
                    }
                    finally { Marshal.FreeHGlobal(buf); }
                }
            }
            catch { }
            return Math.Max(2, logicalFallback / 2);
        }

        private static void DetectBestDxgiGpu(HardwareInfo info)
        {
            try
            {
                Guid iidFactory1 = new Guid("770aae78-f26f-4dba-a829-253c83d1b387");
                IntPtr factory;
                if (CreateDXGIFactory1(ref iidFactory1, out factory) != 0 || factory == IntPtr.Zero) return;
                try
                {
                    IntPtr vtable = Marshal.ReadIntPtr(factory);
                    EnumAdapters1Fn enumAdapters1 = (EnumAdapters1Fn)Marshal.GetDelegateForFunctionPointer(
                        Marshal.ReadIntPtr(vtable, 12 * IntPtr.Size), typeof(EnumAdapters1Fn));

                    ulong bestVram = 0;
                    bool foundAny = false;
                    for (uint i = 0; i < 8; i++)
                    {
                        IntPtr adp;
                        if (enumAdapters1(factory, i, out adp) != 0 || adp == IntPtr.Zero) break;
                        try
                        {
                            IntPtr avt = Marshal.ReadIntPtr(adp);
                            GetDesc1Fn getDesc1 = (GetDesc1Fn)Marshal.GetDelegateForFunctionPointer(
                                Marshal.ReadIntPtr(avt, 10 * IntPtr.Size), typeof(GetDesc1Fn));
                            DXGI_ADAPTER_DESC1 d;
                            if (getDesc1(adp, out d) == 0)
                            {
                                if ((d.Flags & 2u) != 0) continue; // skip software/WARP
                                ulong ded = (ulong)d.DedicatedVideoMemory;
                                if (!foundAny || ded > bestVram)
                                {
                                    foundAny = true;
                                    bestVram = ded;
                                    info.GpuName = Regex.Replace((d.Description ?? "").Trim(), @"\s+", " ");
                                    info.GpuVendorId = d.VendorId;
                                    info.GpuDeviceId = d.DeviceId;
                                    info.VramMb = Math.Max(512, (int)(ded / (1024UL * 1024UL)));
                                    if (d.VendorId == 0x1002u) info.GpuVendor = "AMD";
                                    else if (d.VendorId == 0x10DEu) info.GpuVendor = "NVIDIA";
                                    else if (d.VendorId == 0x8086u) info.GpuVendor = "Intel";
                                    else info.GpuVendor = "Outro";
                                }
                            }
                        }
                        finally
                        {
                            IntPtr avt = Marshal.ReadIntPtr(adp);
                            ((ReleaseFn)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(avt, 2 * IntPtr.Size), typeof(ReleaseFn)))(adp);
                        }
                    }
                }
                finally
                {
                    IntPtr vtable = Marshal.ReadIntPtr(factory);
                    ((ReleaseFn)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(vtable, 2 * IntPtr.Size), typeof(ReleaseFn)))(factory);
                }
            }
            catch { }
        }
    }

    public sealed class PcKeyMapper
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X, Y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx, dy;
            public uint mouseData, dwFlags, time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk, wScan;
            public uint dwFlags, time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL, wParamH;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct INPUTUNION
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public INPUTUNION U;
        }

        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private static readonly IntPtr SynthTag = new IntPtr(0x56494354);

        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] private static extern uint MapVirtualKeyW(uint uCode, uint uMapType);
        [DllImport("user32.dll")] private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
        [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT lpPoint);
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")] private static extern int GetSystemMetrics(int nIndex);
        [DllImport("user32.dll")] private static extern bool ScreenToClient(IntPtr hWnd, ref POINT lpPoint);
        [DllImport("winmm.dll")] private static extern uint timeBeginPeriod(uint uPeriod);
        [DllImport("winmm.dll")] private static extern uint timeEndPeriod(uint uPeriod);

        private struct KeyBind
        {
            public int SrcVk;
            public ushort DstVk;
            public bool RequireClientMouse;
            public bool Extended;
            public KeyBind(int s, ushort d, bool mouse, bool ext)
            {
                SrcVk = s;
                DstVk = d;
                RequireClientMouse = mouse;
                Extended = ext;
            }
        }

        private static readonly KeyBind[] Binds = new KeyBind[]
        {
            new KeyBind(0xA0, 0x0D, false, false), // Left Shift -> Enter (Xbox A / Sprint / Confirmar)
            new KeyBind(0x20, 0x58, false, false), // Space      -> X     (Xbox X / Pular / Freio de mao)
            new KeyBind(0xA2, 0x46, false, false), // Left Ctrl  -> F     (Xbox L3 / Agachar / Buzina)
            new KeyBind(0x52, 0x08, false, false), // R          -> Back  (Xbox B / Recarregar / Golpe / Voltar)
            new KeyBind(0x47, 0x59, false, false), // G          -> Y     (Xbox Y / Entrar ou sair de veiculo)
            new KeyBind(0x56, 0x09, false, false), // V          -> Tab   (Xbox View / Camera / Mapa)
            new KeyBind(0x4D, 0x1B, false, false), // M          -> Esc   (Xbox Menu / Pausa)
            new KeyBind(0xA4, 0x28, false, true),  // Left Alt   -> Down  (D-Pad Baixo / Trocar personagem / Zoom)
            new KeyBind(0x42, 0x48, false, false), // B          -> H     (Xbox R3 / Olhar atras / Apontar)
            new KeyBind(0x54, 0x26, false, true),  // T          -> Up    (D-Pad Cima / Celular / Menu rapido)
            new KeyBind(0x31, 0x26, false, true),  // 1          -> Up    (D-Pad Cima / Celular)
            new KeyBind(0x32, 0x28, false, true),  // 2          -> Down  (D-Pad Baixo / Zoom / Personagem)
            new KeyBind(0x33, 0x25, false, true),  // 3          -> Left  (D-Pad Esq. / Radio / Arma)
            new KeyBind(0x34, 0x27, false, true),  // 4          -> Right (D-Pad Dir. / Farol / Acao)
            new KeyBind(0x02, 0x5A, true,  false), // Mouse Dir. -> Z     (Xbox LT / Mirar / Freio)
            new KeyBind(0x01, 0x43, true,  false), // Mouse Esq. -> C     (Xbox RT / Atirar / Acelerar)
            new KeyBind(0x04, 0x48, true,  false), // Mouse Meio -> H     (Xbox R3 / Olhar atras / Zoom)
            new KeyBind(0x05, 0x51, true,  false), // Mouse4     -> Q     (Xbox LB / Roda de armas)
            new KeyBind(0x06, 0x45, true,  false)  // Mouse5     -> E     (Xbox RB / Cobertura / Acao)
        };

        public static int BindCount { get { return Binds.Length; } }

        public static bool VerifyBindings()
        {
            HashSet<int> seenSrc = new HashSet<int>();
            HashSet<int> seenDst = new HashSet<int>();
            for (int i = 0; i < Binds.Length; i++)
            {
                if (Binds[i].SrcVk <= 0 || Binds[i].DstVk == 0) return false;
                if (!seenSrc.Add(Binds[i].SrcVk)) return false;
                seenDst.Add(Binds[i].DstVk);
            }
            // Guarantee non-cyclic mappings (no destination VK may also be a source VK)
            foreach (int dst in seenDst)
            {
                if (seenSrc.Contains(dst)) return false;
            }
            return Binds.Length == 19;
        }

        private volatile bool _running;
        private System.Threading.Thread _thread;
        private readonly bool[] _held = new bool[Binds.Length];
        private readonly bool[] _waitReleaseOnFocus = new bool[Binds.Length];
        private readonly Dictionary<ushort, int> _dstRefCount = new Dictionary<ushort, int>();
        private readonly INPUT[] _sendBuf = new INPUT[1];
        public Action<string> OnStatusMessage;

        public void Start(int targetPid)
        {
            Stop();
            _running = true;
            _thread = new System.Threading.Thread(delegate() { Loop(targetPid); });
            _thread.IsBackground = true;
            _thread.Priority = System.Threading.ThreadPriority.AboveNormal;
            _thread.Name = "VIctoryPcKeyMapper";
            _thread.Start();
        }

        public void Stop()
        {
            _running = false;
            System.Threading.Thread t = _thread;
            _thread = null;
            if (t != null && t.IsAlive)
            {
                try { t.Join(200); } catch { }
            }
            ReleaseAll();
        }

        private void SendKey(ushort vk, bool down, bool extended)
        {
            _sendBuf[0].type = INPUT_KEYBOARD;
            _sendBuf[0].U.ki.wVk = vk;
            _sendBuf[0].U.ki.wScan = (ushort)MapVirtualKeyW(vk, 0);
            uint flags = down ? 0u : KEYEVENTF_KEYUP;
            if (extended) flags |= KEYEVENTF_EXTENDEDKEY;
            _sendBuf[0].U.ki.dwFlags = flags;
            _sendBuf[0].U.ki.time = 0;
            _sendBuf[0].U.ki.dwExtraInfo = SynthTag;
            SendInput(1, _sendBuf, Marshal.SizeOf(typeof(INPUT)));
        }

        private void SetBindState(int idx, bool down)
        {
            if (_held[idx] == down) return;
            _held[idx] = down;
            ushort dst = Binds[idx].DstVk;
            int cur;
            _dstRefCount.TryGetValue(dst, out cur);
            if (down)
            {
                _dstRefCount[dst] = cur + 1;
                if (cur == 0) SendKey(dst, true, Binds[idx].Extended);
            }
            else
            {
                int next = Math.Max(0, cur - 1);
                _dstRefCount[dst] = next;
                if (cur > 0 && next == 0) SendKey(dst, false, Binds[idx].Extended);
            }
        }

        private void ReleaseAll()
        {
            for (int i = 0; i < Binds.Length; i++)
            {
                if (_held[i])
                {
                    SetBindState(i, false);
                }
                _waitReleaseOnFocus[i] = false;
            }
            _dstRefCount.Clear();
        }

        private static bool IsCursorInsideClientOrFullscreen(IntPtr hwnd)
        {
            RECT wr;
            if (GetWindowRect(hwnd, out wr))
            {
                int sw = GetSystemMetrics(0);
                int sh = GetSystemMetrics(1);
                if (sw > 0 && sh > 0 && (wr.Right - wr.Left) >= (sw - 4) && (wr.Bottom - wr.Top) >= (sh - 4))
                {
                    return true;
                }
            }
            POINT pt;
            RECT rc;
            if (!GetCursorPos(out pt) || !GetClientRect(hwnd, out rc)) return false;
            if (!ScreenToClient(hwnd, ref pt)) return false;
            return pt.X >= 0 && pt.Y >= 0 && pt.X <= rc.Right && pt.Y <= rc.Bottom;
        }

        private void Loop(int targetPid)
        {
            bool paused = false;
            bool f8WasDown = false;
            bool wasFocused = false;
            bool timerBoosted = false;
            try
            {
                timerBoosted = (timeBeginPeriod(1) == 0);
                while (_running)
                {
                    try
                    {
                        IntPtr fg = GetForegroundWindow();
                        uint fgPid = 0;
                        if (fg != IntPtr.Zero) GetWindowThreadProcessId(fg, out fgPid);

                        if ((int)fgPid != targetPid)
                        {
                            if (wasFocused)
                            {
                                ReleaseAll();
                                wasFocused = false;
                            }
                            f8WasDown = false;
                            System.Threading.Thread.Sleep(20);
                            continue;
                        }

                        if (!wasFocused)
                        {
                            wasFocused = true;
                            for (int i = 0; i < Binds.Length; i++)
                            {
                                if (Binds[i].RequireClientMouse && (GetAsyncKeyState(Binds[i].SrcVk) & 0x8000) != 0)
                                {
                                    _waitReleaseOnFocus[i] = true;
                                }
                            }
                        }

                        bool f8Down = (GetAsyncKeyState(0x77) & 0x8000) != 0; // F8 pause toggle
                        if (f8Down && !f8WasDown)
                        {
                            paused = !paused;
                            if (paused) ReleaseAll();
                            Action<string> cb = OnStatusMessage;
                            if (cb != null)
                            {
                                cb(paused
                                    ? "[Controles PC] Remapeamento PAUSADO (pressione F8 na janela do jogo para reativar)."
                                    : "[Controles PC] Remapeamento REATIVADO (modo GTA PC ativo).");
                            }
                        }
                        f8WasDown = f8Down;

                        if (paused)
                        {
                            System.Threading.Thread.Sleep(15);
                            continue;
                        }

                        // Suppress remaps during Windows/Alt-Tab/Alt-F4/Alt-Enter system combos
                        bool winHeld = ((GetAsyncKeyState(0x5B) & 0x8000) != 0) || ((GetAsyncKeyState(0x5C) & 0x8000) != 0);
                        if (winHeld)
                        {
                            ReleaseAll();
                            System.Threading.Thread.Sleep(10);
                            continue;
                        }
                        bool altSysCombo = ((GetAsyncKeyState(0x09) & 0x8000) != 0) // Tab
                            || ((GetAsyncKeyState(0x73) & 0x8000) != 0)             // F4
                            || ((GetAsyncKeyState(0x0D) & 0x8000) != 0);            // Enter

                        bool inClient = IsCursorInsideClientOrFullscreen(fg);
                        for (int i = 0; i < Binds.Length; i++)
                        {
                            bool rawDown = (GetAsyncKeyState(Binds[i].SrcVk) & 0x8000) != 0;
                            if (Binds[i].SrcVk == 0xA4 && altSysCombo) rawDown = false;
                            if (_waitReleaseOnFocus[i])
                            {
                                if (!rawDown) _waitReleaseOnFocus[i] = false;
                                rawDown = false;
                            }
                            bool srcDown = rawDown;
                            if (Binds[i].RequireClientMouse && !inClient) srcDown = false;
                            if (srcDown != _held[i])
                            {
                                SetBindState(i, srcDown);
                            }
                        }
                        System.Threading.Thread.Sleep(1);
                    }
                    catch
                    {
                        ReleaseAll();
                        System.Threading.Thread.Sleep(40);
                    }
                }
            }
            finally
            {
                ReleaseAll();
                if (timerBoosted)
                {
                    try { timeEndPeriod(1); } catch { }
                }
            }
        }
    }

    public class MainWindow : Window
    {
        private static readonly Regex AnsiRegex = new Regex(@"\x1B\[[0-9;]*[A-Za-z]", RegexOptions.Compiled);

        private static readonly PresetInfo[] Presets = new PresetInfo[]
        {
            new PresetInfo(
                "PC Mundo Aberto v19  |  POOL_SMALL (-700 MB VRAM) + 0 MB Snapshots CPU + Pipeline 2x + Preload PSOs (Recomendado)",
                "Motor v19 PT-BR (0% perda visual): empacotamento 4 KiB (POOL_SMALL=1, -700 MB VRAM), 0 MB snapshots na CPU (CARD_BUFFERS 1024 MB), teto WDDM 5.75 GB + trim 20s, pipeline CPU/GPU 2 quadros (SUBMIT_FRAMES=2 + FRESH_OPEN=0 + D3D12_BG=0), PSOs pré-compilados, anti-fantasma FSR4, 84 shaders seguros e 53 write-sites.",
                "1440x900", "720", "off", "1"),
            new PresetInfo(
                "PC +FPS Estável v19  |  Series S 720p (NVIDIA: DLSS Equilibrado 626p)",
                "Em AMD/Intel usa Series S 720p FSR 4 anti-fantasma + motor v19 + AFMF 2; em placas NVIDIA RTX com Streamline ativa DLSS Balanced (1113×626 → 1080p).",
                "1440x900", "626", "balanced", "1"),
            new PresetInfo(
                "PC Ultra Leve v19  |  Series S (NVIDIA: DLSS Desempenho 540p — GPUs 4–6 GB)",
                "Alívio máximo de VRAM/RAM (teto 4.5 GB, POOL_SMALL=1, BAR 1024 MB, Buffers 512 MB). Em NVIDIA RTX ativa DLSS Performance (960×540 → 1080p).",
                "1440x900", "540", "performance", "1"),
            new PresetInfo(
                "PC Qualidade v19  |  Series S (NVIDIA: DLSS Qualidade 720p)",
                "Em AMD/Intel usa Series S 720p FSR 4 anti-fantasma com nitidez PC e motor v19; em NVIDIA RTX ativa DLSS Quality (720p → 1080p).",
                "1440x900", "720", "quality", "1"),
            new PresetInfo(
                "PC Alta Definição v19  |  Series X 1080p → 1440p (GPUs >=12 GB VRAM)",
                "Perfil Series X 1080p→1440p com teto VRAM 9 GB, BAR 3072 MB e Buffers 1280 MB. Recomendado para GPUs de 12–16 GB+.",
                "1920x1080", "1080to1440", "quality", "1"),
            new PresetInfo(
                "PC Nativo 1440p v19  |  Series X 1440p (NVIDIA: DLAA — GPUs High-End >=16 GB)",
                "Renderização Series X 2560×1440 nativa (ou DLAA em NVIDIA RTX). Exige >=16 GB VRAM e >=24 GB RAM.",
                "2560x1440", "1440", "dlaa", "1")
        };

        private HardwareInfo _hw = HardwareProbe.Detect();

        private readonly string _appDir;
        private readonly string _configPath;
        private readonly string _logsDir;
        private LauncherConfig _cfg;
        private readonly PcKeyMapper _keyMapper = new PcKeyMapper();

        // Running process & logging state
        private Process _gameProc;
        private DateTime _launchTime;
        private StreamWriter _logWriter;
        private string _currentLogFile;
        private readonly object _logLock = new object();
        private readonly List<string> _allLogLines = new List<string>();
        private readonly Queue<string> _pendingLogLines = new Queue<string>();
        private DispatcherTimer _uiTimer;

        // UI Controls
        private TabControl _tabs;
        private Border _badgeEngine, _badgeGame, _badgeGpu, _badgeRam, _badgeDisk;
        private TextBlock _txtBadgeEngine, _txtBadgeGame, _txtBadgeGpu, _txtBadgeRam, _txtBadgeDisk;
        private TextBlock _txtHeaderSub;

        private TextBox _txtGameExe;
        private ComboBox _cmbPreset;
        private TextBlock _txtPresetDesc;
        private ComboBox _cmbConsole;
        private ComboBox _cmbTexMax;
        private ComboBox _cmbFpsMax;
        private ComboBox _cmbStreamGb;
        private ComboBox _cmbLogLevel;
        private CheckBox _chkPanel;
        private CheckBox _chkFrameGen;
        private CheckBox _chkAntiStutter;
        private CheckBox _chkRxSafe;
        private CheckBox _chkNoWatchdog;
        private CheckBox _chkAutoConsole;
        private CheckBox _chkAutoAdaptPc;
        private CheckBox _chkPcCleanSharp;
        private ComboBox _cmbPcAniso;
        private ComboBox _cmbPcWorld;
        private ComboBox _cmbPcIndoorLight;
        private CheckBox _chkPcDisableRt;
        private CheckBox _chkPcWaterSsr;
        private CheckBox _chkPcVrs;
        private CheckBox _chkPcLowLatency;
        private CheckBox _chkMouseLook;
        private TextBox _txtMouseSens;
        private ComboBox _cmbCpuProfile;
        private CheckBox _chkCpuBufOffload;
        private CheckBox _chkPcKeepSnapshots;
        private CheckBox _chkPcRamRelief;
        private CheckBox _chkPcAsyncCompute;
        private CheckBox _chkPcBorderless;
        private CheckBox _chkPcBorderlessDpi;
        private ComboBox _cmbPcDisplayMode;
        private CheckBox _chkPcControlsRemap;
        private CheckBox _chkLevelsOnDemand;
        private CheckBox _chkTexFavorReused;
        private ComboBox _cmbTexKeep;
        private TextBlock _txtPcHwSummary;
        private TextBlock _txtSettingsXmlStatus;

        private Button _btnLaunch;
        private TextBlock _txtStatus;

        // Advanced tab controls
        private TextBox _txtEngineExe;
        private TextBox _txtRtSkip;
        private TextBox _txtDataDir;
        private TextBox _txtCacheDir;
        private TextBox _txtStreamDir;
        private TextBox _txtCardBufMb;
        private TextBox _txtPressFreeMb;
        private TextBox _txtWideThreads;
        private TextBox _txtExtraArgs;
        private TextBox _txtExtraEnv;

        // Console tab controls
        private ComboBox _cmbLogFilter;
        private CheckBox _chkAutoScroll;
        private TextBox _txtConsole;
        private TextBlock _txtLogCount;

        // F1 Menu (PT-BR) tab controls — bidirectional sync with engine\victory-settings.txt
        private ComboBox _f1CmbFps, _f1CmbConsole, _f1CmbSRes, _f1CmbXRes, _f1CmbAmbient, _f1CmbFog, _f1CmbRelay, _f1CmbCardSteps, _f1CmbIndirectBatch, _f1CmbJoinParts, _f1CmbSubmitFrames, _f1CmbVramBudget;
        private CheckBox _f1ChkFullscreen, _f1ChkFpsLine, _f1ChkPanel, _f1ChkMouseCapture, _f1ChkImeEnglish;
        private CheckBox _f1ChkUpscaleReset, _f1ChkComposeNan;
        private CheckBox _f1ChkSpecular, _f1ChkWaterLight, _f1ChkLeaveOut, _f1ChkEarlyDepth, _f1ChkWcNoBack, _f1ChkSoftViews, _f1ChkTexNoWait, _f1ChkAsyncSubmit, _f1ChkThin;
        private TextBlock _f1TxtStatus;

        private bool _suppressEvents;

        public MainWindow()
        {
            _appDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            _configPath = Path.Combine(_appDir, "launcher-config.json");
            _logsDir = Path.Combine(_appDir, "logs");

            _hw = HardwareProbe.Detect();
            _cfg = LoadConfig();

            Title = "Speaks Devs  •  GTA VI PC (" + _hw.ShortLabel + ")";
            Width = 980;
            Height = 800;
            MinWidth = 860;
            MinHeight = 680;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = BrushHex("#0E1117");
            Foreground = BrushHex("#E6EDF3");
            FontFamily = new FontFamily("Segoe UI");

            TryApplyWindowIcon();
            ApplyDarkThemeResources();
            BuildLayout();
            PopulateControlsFromConfig();
            LoadF1ControlsFromFile();
            RefreshHealthBadges();

            _uiTimer = new DispatcherTimer();
            _uiTimer.Interval = TimeSpan.FromMilliseconds(150);
            _uiTimer.Tick += OnUiTick;
            _uiTimer.Start();

            _keyMapper.OnStatusMessage = delegate(string msg)
            {
                AppendLogLine(msg);
                Dispatcher.BeginInvoke(new Action(delegate { _txtStatus.Text = msg; }));
            };

            Closing += OnWindowClosing;
        }

        private void TryApplyWindowIcon()
        {
            try
            {
                string exePath = Assembly.GetExecutingAssembly().Location;
                using (System.Drawing.Icon ico = System.Drawing.Icon.ExtractAssociatedIcon(exePath))
                {
                    if (ico != null)
                    {
                        Icon = Imaging.CreateBitmapSourceFromHIcon(
                            ico.Handle,
                            Int32Rect.Empty,
                            BitmapSizeOptions.FromEmptyOptions());
                    }
                }
            }
            catch { }
        }

        private void ApplyDarkThemeResources()
        {
            string xaml =
@"<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                      xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
  <SolidColorBrush x:Key='{x:Static SystemColors.WindowBrushKey}' Color='#161B22'/>
  <SolidColorBrush x:Key='{x:Static SystemColors.HighlightBrushKey}' Color='#2D3748'/>
  <SolidColorBrush x:Key='{x:Static SystemColors.HighlightTextBrushKey}' Color='#FFFFFF'/>

  <Style TargetType='TextBox'>
    <Setter Property='Background' Value='#0D1117'/>
    <Setter Property='Foreground' Value='#E6EDF3'/>
    <Setter Property='BorderBrush' Value='#30363D'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='8,6'/>
    <Setter Property='CaretBrush' Value='#FF4F9A'/>
    <Setter Property='SelectionBrush' Value='#FF2E88'/>
    <Setter Property='FontSize' Value='13'/>
  </Style>

  <Style TargetType='CheckBox'>
    <Setter Property='Foreground' Value='#E6EDF3'/>
    <Setter Property='FontSize' Value='13'/>
    <Setter Property='VerticalContentAlignment' Value='Center'/>
    <Setter Property='Margin' Value='0,4'/>
  </Style>

  <Style TargetType='ComboBoxItem'>
    <Setter Property='Background' Value='#161B22'/>
    <Setter Property='Foreground' Value='#E6EDF3'/>
    <Setter Property='Padding' Value='10,6'/>
    <Style.Triggers>
      <Trigger Property='IsHighlighted' Value='True'>
        <Setter Property='Background' Value='#263042'/>
        <Setter Property='Foreground' Value='#FFFFFF'/>
      </Trigger>
    </Style.Triggers>
  </Style>

  <Style TargetType='ComboBox'>
    <Setter Property='Foreground' Value='#E6EDF3'/>
    <Setter Property='Background' Value='#0D1117'/>
    <Setter Property='BorderBrush' Value='#30363D'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='8,6'/>
    <Setter Property='FontSize' Value='13'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ComboBox'>
          <Grid>
            <ToggleButton Name='ToggleButton' Focusable='False'
                          IsChecked='{Binding Path=IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'
                          ClickMode='Press'>
              <ToggleButton.Template>
                <ControlTemplate TargetType='ToggleButton'>
                  <Border x:Name='Border' Background='#0D1117' BorderBrush='#30363D' BorderThickness='1' CornerRadius='5'>
                    <Grid>
                      <Grid.ColumnDefinitions>
                        <ColumnDefinition/>
                        <ColumnDefinition Width='28'/>
                      </Grid.ColumnDefinitions>
                      <Path Grid.Column='1' HorizontalAlignment='Center' VerticalAlignment='Center'
                            Fill='#8B949E' Data='M 0 0 L 4 5 L 8 0 Z'/>
                    </Grid>
                  </Border>
                  <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'>
                      <Setter TargetName='Border' Property='BorderBrush' Value='#58A6FF'/>
                    </Trigger>
                  </ControlTemplate.Triggers>
                </ControlTemplate>
              </ToggleButton.Template>
            </ToggleButton>
            <ContentPresenter Name='ContentSite' IsHitTestVisible='False'
                              Content='{TemplateBinding SelectionBoxItem}'
                              ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'
                              Margin='10,6,28,6' VerticalAlignment='Center' HorizontalAlignment='Left'/>
            <Popup Name='Popup' Placement='Bottom' IsOpen='{TemplateBinding IsDropDownOpen}'
                   AllowsTransparency='True' Focusable='False' PopupAnimation='Slide'>
              <Grid Name='DropDown' SnapsToDevicePixels='True'
                    MinWidth='{TemplateBinding ActualWidth}' MaxHeight='{TemplateBinding MaxDropDownHeight}'>
                <Border x:Name='DropDownBorder' Background='#161B22' BorderThickness='1' BorderBrush='#30363D' CornerRadius='5' Margin='0,2,0,0'/>
                <ScrollViewer Margin='2,4,2,2' SnapsToDevicePixels='True'>
                  <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Contained'/>
                </ScrollViewer>
              </Grid>
            </Popup>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='ScrollBar'>
    <Setter Property='Background' Value='#0E1117'/>
    <Setter Property='Width' Value='10'/>
    <Setter Property='MinWidth' Value='10'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ScrollBar'>
          <Grid Background='#0E1117'>
            <Track x:Name='PART_Track' IsDirectionReversed='True'>
              <Track.Thumb>
                <Thumb>
                  <Thumb.Template>
                    <ControlTemplate TargetType='Thumb'>
                      <Border Background='#30363D' CornerRadius='4' Margin='2'/>
                    </ControlTemplate>
                  </Thumb.Template>
                </Thumb>
              </Track.Thumb>
            </Track>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
    <Style.Triggers>
      <Trigger Property='Orientation' Value='Horizontal'>
        <Setter Property='Width' Value='Auto'/>
        <Setter Property='MinWidth' Value='0'/>
        <Setter Property='Height' Value='10'/>
        <Setter Property='MinHeight' Value='10'/>
        <Setter Property='Template'>
          <Setter.Value>
            <ControlTemplate TargetType='ScrollBar'>
              <Grid Background='#0E1117'>
                <Track x:Name='PART_Track' IsDirectionReversed='False'>
                  <Track.Thumb>
                    <Thumb>
                      <Thumb.Template>
                        <ControlTemplate TargetType='Thumb'>
                          <Border Background='#30363D' CornerRadius='4' Margin='2'/>
                        </ControlTemplate>
                      </Thumb.Template>
                    </Thumb>
                  </Track.Thumb>
                </Track>
              </Grid>
            </ControlTemplate>
          </Setter.Value>
        </Setter>
      </Trigger>
    </Style.Triggers>
  </Style>

  <Style TargetType='TabItem'>
    <Setter Property='Foreground' Value='#8B949E'/>
    <Setter Property='FontSize' Value='13'/>
    <Setter Property='FontWeight' Value='SemiBold'/>
    <Setter Property='Padding' Value='16,9'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='TabItem'>
          <Border x:Name='Bd' Background='Transparent' BorderThickness='0,0,0,2' BorderBrush='Transparent' Padding='{TemplateBinding Padding}' Margin='0,0,6,0'>
            <ContentPresenter ContentSource='Header' HorizontalAlignment='Center' VerticalAlignment='Center'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsSelected' Value='True'>
              <Setter TargetName='Bd' Property='BorderBrush' Value='#FF4F9A'/>
              <Setter Property='Foreground' Value='#FFFFFF'/>
            </Trigger>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter Property='Foreground' Value='#E6EDF3'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
</ResourceDictionary>";
            ResourceDictionary dict = (ResourceDictionary)XamlReader.Parse(xaml);
            Resources.MergedDictionaries.Add(dict);
        }

        private void BuildLayout()
        {
            DockPanel root = new DockPanel();
            root.LastChildFill = true;

            // TOP HEADER
            Border header = new Border();
            header.Background = BrushHex("#161B22");
            header.BorderBrush = BrushHex("#262D3A");
            header.BorderThickness = new Thickness(0, 0, 0, 1);
            header.Padding = new Thickness(20, 14, 20, 12);
            DockPanel.SetDock(header, Dock.Top);

            Grid headerGrid = new Grid();
            headerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            headerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid titleRow = new Grid();
            titleRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            titleRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            titleRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Grid leftTitle = new Grid { VerticalAlignment = VerticalAlignment.Center };
            leftTitle.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            leftTitle.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border logoBox = new Border();
            logoBox.Width = 36;
            logoBox.Height = 36;
            logoBox.CornerRadius = new CornerRadius(8);
            logoBox.Margin = new Thickness(0, 0, 12, 0);
            logoBox.Background = MakeAccentBrush();
            logoBox.Child = new TextBlock
            {
                Text = "SD",
                FontWeight = FontWeights.ExtraBold,
                FontSize = 16,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(logoBox, 0);
            leftTitle.Children.Add(logoBox);

            StackPanel titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            titleStack.Children.Add(new TextBlock
            {
                Text = "Speaks Devs",
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });
            _txtHeaderSub = new TextBlock
            {
                Text = "Build v19  •  POOL_SMALL + 0 MB CPU Snap + Pipeline 2x + Preload PSOs  •  " + _hw.FullSummary,
                FontSize = 11.5,
                Foreground = BrushHex("#8B949E"),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            titleStack.Children.Add(_txtHeaderSub);
            Grid.SetColumn(titleStack, 1);
            leftTitle.Children.Add(titleStack);
            Grid.SetColumn(leftTitle, 0);
            titleRow.Children.Add(leftTitle);

            StackPanel headerBtns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Button btnAutoDetect = CreateSecondaryButton("Auto-Detectar PC");
            btnAutoDetect.Margin = new Thickness(0, 0, 8, 0);
            btnAutoDetect.Click += delegate { RunAutoAdaptForCurrentPc(); };
            Button btnRefresh = CreateSecondaryButton("Atualizar Status");
            btnRefresh.Click += delegate { PullConfigFromControls(); RefreshHealthBadges(); };
            headerBtns.Children.Add(btnAutoDetect);
            headerBtns.Children.Add(btnRefresh);
            Grid.SetColumn(headerBtns, 2);
            titleRow.Children.Add(headerBtns);

            Grid.SetRow(titleRow, 0);
            headerGrid.Children.Add(titleRow);

            // Health badges bar
            WrapPanel badgeBar = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
            _badgeEngine = CreateBadge("Engine v19: ...", out _txtBadgeEngine);
            _badgeGame = CreateBadge("Jogo: ...", out _txtBadgeGame);
            _badgeGpu = CreateBadge("GPU: ...", out _txtBadgeGpu);
            _badgeRam = CreateBadge("RAM: ...", out _txtBadgeRam);
            _badgeDisk = CreateBadge("Disco Cache: ...", out _txtBadgeDisk);
            badgeBar.Children.Add(_badgeEngine);
            badgeBar.Children.Add(_badgeGame);
            badgeBar.Children.Add(_badgeGpu);
            badgeBar.Children.Add(_badgeRam);
            badgeBar.Children.Add(_badgeDisk);

            Grid.SetRow(badgeBar, 1);
            headerGrid.Children.Add(badgeBar);
            header.Child = headerGrid;
            root.Children.Add(header);

            // BOTTOM ACTION BAR
            Border footer = new Border();
            footer.Background = BrushHex("#161B22");
            footer.BorderBrush = BrushHex("#262D3A");
            footer.BorderThickness = new Thickness(0, 1, 0, 0);
            footer.Padding = new Thickness(20, 12, 20, 12);
            DockPanel.SetDock(footer, Dock.Bottom);

            DockPanel footerDock = new DockPanel();

            StackPanel quickLinks = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button bSaves = CreateGhostButton("Saves");
            bSaves.ToolTip = "Abrir pasta de Saves e Configurações do GTA 6";
            bSaves.Click += delegate { OpenFolder(_cfg.DataDir); };
            Button bBackupSaves = CreateGhostButton("Backup");
            bBackupSaves.ToolTip = "Criar backup datado da pasta de Saves do GTA 6";
            bBackupSaves.Click += delegate { BackupSavesNow(); };
            Button bPreload = CreateGhostButton("⚡ Preload");
            bPreload.ToolTip = "Pré-compilar shaders e pipelines antes de abrir o jogo (victory.exe preload — reduz engasgos)";
            bPreload.Click += OnPreloadShadersClick;
            Button bLogs = CreateGhostButton("Logs");
            bLogs.Click += delegate { OpenFolder(_logsDir); };
            Button bCache = CreateGhostButton("Cache");
            bCache.ToolTip = "Abrir pasta do cache de shaders v13";
            bCache.Click += delegate { OpenFolder(string.IsNullOrEmpty(_cfg.CacheDir) ? _cfg.StreamCacheDir : _cfg.CacheDir); };
            Button bCopyCmd = CreateGhostButton("Copiar .cmd");
            bCopyCmd.Click += OnCopyCmdClick;
            Button bGitHub = CreateGhostButton("GitHub");
            bGitHub.ToolTip = "Abrir repositório oficial Speaks Devs no GitHub";
            bGitHub.Click += delegate
            {
                try { Process.Start(new ProcessStartInfo("https://github.com/pedro04026566-alt/Speaks-Devs-GTA-VI") { UseShellExecute = true }); } catch { }
            };
            quickLinks.Children.Add(bSaves);
            quickLinks.Children.Add(bBackupSaves);
            quickLinks.Children.Add(bPreload);
            quickLinks.Children.Add(bLogs);
            quickLinks.Children.Add(bCache);
            quickLinks.Children.Add(bCopyCmd);
            quickLinks.Children.Add(bGitHub);
            DockPanel.SetDock(quickLinks, Dock.Left);
            footerDock.Children.Add(quickLinks);

            StackPanel rightFooter = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            _txtStatus = new TextBlock
            {
                Text = "Pronto para iniciar",
                Foreground = BrushHex("#8B949E"),
                FontSize = 12,
                MaxWidth = 260,
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            rightFooter.Children.Add(_txtStatus);

            _btnLaunch = CreatePrimaryButton("▶   INICIAR GTA 6");
            _btnLaunch.MinWidth = 210;
            _btnLaunch.Height = 42;
            _btnLaunch.Click += OnLaunchButtonClick;
            rightFooter.Children.Add(_btnLaunch);

            footerDock.Children.Add(rightFooter);
            footer.Child = footerDock;
            root.Children.Add(footer);

            // MAIN TAB CONTROL
            _tabs = new TabControl();
            _tabs.Background = Brushes.Transparent;
            _tabs.BorderThickness = new Thickness(0);
            _tabs.Margin = new Thickness(16, 10, 16, 10);

            _tabs.Items.Add(BuildPlayTab());
            _tabs.Items.Add(BuildPcPortTab());
            _tabs.Items.Add(BuildF1MenuTab());
            _tabs.Items.Add(BuildAdvancedTab());
            _tabs.Items.Add(BuildConsoleTab());

            root.Children.Add(_tabs);
            Content = root;
        }

        private void OnLaunchButtonClick(object sender, RoutedEventArgs e)
        {
            if (_gameProc == null || _gameProc.HasExited)
            {
                PullConfigFromControls();
                SaveConfig();
                ApplyPcSettingsToXml(true);
            }
            OnLaunchOrStopClick(sender, e);
        }

        private TabItem BuildPcPortTab()
        {
            TabItem tab = new TabItem { Header = "🖥  Adaptação PC" };
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 8, 4, 8) };
            StackPanel stack = new StackPanel();

            // CARD 1: VISUAL & SHARPNESS (settings.xml + shaders)
            StackPanel visPanel = new StackPanel();
            _chkPcCleanSharp = MakeCheckBox("Renderização Limpa v16 (82 shaders seguros + Anti-Fantasma FSR4 + Nitidez RCAS 0.20 / Sharpen 0.35 — Recomendado)");
            _chkPcCleanSharp.ToolTip = "Pula MotionBlur, RT Shadows inativos, Lens Flares, DoF e Aberração Cromática via speaks-opt-shaders.txt mantendo VBD intacto, e elimina o rastro/sombra fantasma ao mover o personagem (VICTORY_UPSCALE_RESET=1 + COMPOSE_NAN=1).";
            visPanel.Children.Add(_chkPcCleanSharp);

            Grid visGrid = new Grid { Margin = new Thickness(0, 8, 0, 4) };
            visGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            visGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            visGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel colAniso = new StackPanel();
            colAniso.Children.Add(MakeLabel("Filtragem Anisotrópica (Texturas nítidas em ângulo)"));
            _cmbPcAniso = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            _cmbPcAniso.Items.Add("16x  (Máxima nitidez PC — Recomendado)");
            _cmbPcAniso.Items.Add("8x  (Equilibrado)");
            _cmbPcAniso.Items.Add("4x  (Leve)");
            _cmbPcAniso.Items.Add("Desligado  (Xbox 0x — borrado)");
            colAniso.Children.Add(_cmbPcAniso);
            Grid.SetColumn(colAniso, 0);
            visGrid.Children.Add(colAniso);

            StackPanel colWorld = new StackPanel();
            colWorld.Children.Add(MakeLabel("Interiores, Objetos & Cenário (LOD / Culling)"));
            _cmbPcWorld = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            _cmbPcWorld.Items.Add("Qualidade + FPS PC v16  (LOD 0.48 / Cull 4.00 / Grama 0.12 / Dec 1 — Recomendado)");
            _cmbPcWorld.Items.Add("Desempenho Leve  (LOD 0.42 / Cull 4.80 / Grama 0.08 / Dec 2)");
            _cmbPcWorld.Items.Add("Máximo Detalhe Distante  (LOD 0.75 / Cull 1.60 / Grama 0.30 / Dec 1)");
            colWorld.Children.Add(_cmbPcWorld);
            Grid.SetColumn(colWorld, 2);
            visGrid.Children.Add(colWorld);
            visPanel.Children.Add(visGrid);

            StackPanel lightRow = new StackPanel { Margin = new Thickness(0, 4, 0, 6) };
            lightRow.Children.Add(MakeLabel("Iluminação, Água Turquesa & Reflexos v16 (Substitui o GI de Ray Tracing desligado)"));
            _cmbPcIndoorLight = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            _cmbPcIndoorLight.Items.Add("GI Dinâmica Clara  (AMBIENT 1.00 / AIR 1.50 + Specular + Water Light)");
            _cmbPcIndoorLight.Items.Add("GI Dinâmica Equilibrada PC v16  (AMBIENT 0.95 / AIR 1.25 + Specular + Water Light — Recomendado)");
            _cmbPcIndoorLight.Items.Add("GI Cinematográfica Mais Escura  (AMBIENT 0.65 / AIR 1.00 + Specular + Water Light)");
            lightRow.Children.Add(_cmbPcIndoorLight);
            visPanel.Children.Add(lightRow);

            _chkPcAsyncCompute = MakeCheckBox("Async Compute + Filas Paralelas no settings.xml (Acelera GPU moderna AMD / NVIDIA)");
            _chkPcDisableRt = MakeCheckBox("Desativar Ray Tracing & Sombras Pesadas de Console (Raster limpo e máximo FPS no PC)");
            _chkPcVrs = MakeCheckBox("VRS RDNA2 — Sombreamento 2×2 (Deixe DESMARCADO para máxima nitidez sem borrão)");
            _chkPcWaterSsr = MakeCheckBox("Reflexos SSR na Água (desmarcado = +FPS em GPUs 4–8 GB)");
            visPanel.Children.Add(_chkPcAsyncCompute);
            visPanel.Children.Add(_chkPcDisableRt);
            visPanel.Children.Add(_chkPcVrs);
            visPanel.Children.Add(_chkPcWaterSsr);

            Grid texOptGrid = new Grid { Margin = new Thickness(0, 6, 0, 2) };
            texOptGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            texOptGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            texOptGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) });

            StackPanel colTexKeep = new StackPanel();
            colTexKeep.Children.Add(MakeLabel("Política de Retenção de Texturas na VRAM"));
            _cmbTexKeep = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            _cmbTexKeep.Items.Add("Agressiva <VRAM (KEEP=0 — Evita paginação extrema <=6 GB)");
            _cmbTexKeep.Items.Add("Dinâmico 88% (vram_keep — GPUs >=12 GB VRAM)");
            _cmbTexKeep.Items.Add("Estável 30s (KEEP=1 — Recomendado 6–8 GB sem recarga constante)");
            colTexKeep.Children.Add(_cmbTexKeep);
            Grid.SetColumn(colTexKeep, 0);
            texOptGrid.Children.Add(colTexKeep);

            StackPanel colTexFlags = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom };
            _chkTexFavorReused = MakeCheckBox("Priorizar Texturas Reutilizadas (VICTORY_TEXTURE_FAVOR_REUSED=1 — reduz re-uploads)");
            _chkLevelsOnDemand = MakeCheckBox("Mip Levels Sob Demanda (VICTORY_LEVELS_ON_DEMAND=1 — Recomendado apenas >=12 GB VRAM)");
            colTexFlags.Children.Add(_chkTexFavorReused);
            colTexFlags.Children.Add(_chkLevelsOnDemand);
            Grid.SetColumn(colTexFlags, 2);
            texOptGrid.Children.Add(colTexFlags);
            visPanel.Children.Add(texOptGrid);

            Grid dispGrid = new Grid { Margin = new Thickness(0, 6, 0, 2) };
            dispGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            dispGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            dispGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });

            StackPanel colDisp = new StackPanel();
            colDisp.Children.Add(MakeLabel("Resolução de Saída PC (Display + UI)"));
            _cmbPcDisplayMode = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            PopulateDisplayModeChoices();
            colDisp.Children.Add(_cmbPcDisplayMode);
            Grid.SetColumn(colDisp, 0);
            dispGrid.Children.Add(colDisp);

            StackPanel colBorder = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom };
            _chkPcBorderless = MakeCheckBox("Tela Cheia Sem Bordas (VICTORY_FULLSCREEN=1 — DirectFlip + pronto para AMD AFMF 2)");
            _chkPcBorderlessDpi = MakeCheckBox("Ajuste de DPI em Tela Cheia (opcional)");
            colBorder.Children.Add(_chkPcBorderless);
            colBorder.Children.Add(_chkPcBorderlessDpi);
            Grid.SetColumn(colBorder, 2);
            dispGrid.Children.Add(colBorder);
            visPanel.Children.Add(dispGrid);

            stack.Children.Add(WrapCard("1. Renderização PC Nítida, Streaming de Texturas & Exposição Equilibrada", visPanel));

            // CARD 2: LOW LATENCY, RAM RELIEF, SNAPSHOT CACHE & CPU+GPU
            StackPanel cpuPanel = new StackPanel();
            _chkPcLowLatency = MakeCheckBox("Modo Baixo Delay PC (VSync 0 + TripleBuffer Off + Alvo 60/Monitor + GPU Alto Desempenho + Polling 1 ms)");
            _chkPcKeepSnapshots = MakeCheckBox("Cache Fixo de Snapshots (VICTORY_KEEP_SNAPSHOTS=1 — desativa RELAY=2; deixe DESMARCADO para +FPS)");
            _chkPcRamRelief = MakeCheckBox("Modo Alívio de RAM <=16 GB (HELD_LEVELS=1 + INPLACE=0 + SLOT_EVICT + ALLOCATOR_TRIM — evita crash 0xc0000005)");
            _chkMouseLook = MakeCheckBox("Captura de Mouse + Teclado EN-US / ABNT2 (VICTORY_MOUSE_CAPTURE + VICTORY_IME_ENGLISH)");
            cpuPanel.Children.Add(_chkPcLowLatency);
            cpuPanel.Children.Add(_chkPcKeepSnapshots);
            cpuPanel.Children.Add(_chkPcRamRelief);
            cpuPanel.Children.Add(_chkMouseLook);

            Grid inputCpuGrid = new Grid { Margin = new Thickness(0, 8, 0, 6) };
            inputCpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inputCpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            inputCpuGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.6, GridUnitType.Star) });

            StackPanel colSens = new StackPanel();
            colSens.Children.Add(MakeLabel("Sensibilidade do Mouse (0.2 a 3.0)"));
            _txtMouseSens = new TextBox { Margin = new Thickness(0, 4, 0, 0) };
            colSens.Children.Add(_txtMouseSens);
            Grid.SetColumn(colSens, 0);
            inputCpuGrid.Children.Add(colSens);

            StackPanel colCpuProf = new StackPanel();
            colCpuProf.Children.Add(MakeLabel(string.Format(CultureInfo.InvariantCulture, "Distribuição de Threads CPU ({0} — {1}C/{2}T)", _hw.ShortCpu, _hw.PhysicalCores, _hw.LogicalThreads)));
            _cmbCpuProfile = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            int autoWide, autoLand, autoPipe;
            ComputeThreadCounts(0, out autoWide, out autoLand, out autoPipe);
            int consWide, consLand, consPipe;
            ComputeThreadCounts(1, out consWide, out consLand, out consPipe);
            int maxWide, maxLand, maxPipe;
            ComputeThreadCounts(2, out maxWide, out maxLand, out maxPipe);
            _cmbCpuProfile.Items.Add(string.Format(CultureInfo.InvariantCulture, "Auto Hardware ({0}C/{1}T — WIDE {2} / LAND {3} / PIPE {4} — Recomendado)", _hw.PhysicalCores, _hw.LogicalThreads, autoWide, autoLand, autoPipe));
            _cmbCpuProfile.Items.Add(string.Format(CultureInfo.InvariantCulture, "Conservador Menor Contenção (WIDE {0} / LAND {1} / PIPE {2})", consWide, consLand, consPipe));
            _cmbCpuProfile.Items.Add(string.Format(CultureInfo.InvariantCulture, "Agressivo Multi-Thread (WIDE {0} / LAND {1} / PIPE {2})", maxWide, maxLand, maxPipe));
            _cmbCpuProfile.SelectionChanged += delegate
            {
                if (_suppressEvents || _txtWideThreads == null) return;
                int w, l, p;
                ComputeThreadCounts(_cmbCpuProfile.SelectedIndex, out w, out l, out p);
                _txtWideThreads.Text = w.ToString(CultureInfo.InvariantCulture);
            };
            colCpuProf.Children.Add(_cmbCpuProfile);
            Grid.SetColumn(colCpuProf, 2);
            inputCpuGrid.Children.Add(colCpuProf);
            cpuPanel.Children.Add(inputCpuGrid);

            _txtPcHwSummary = new TextBlock
            {
                Text = "Hardware detectado: " + _hw.FullSummary,
                Foreground = BrushHex("#8B949E"),
                FontSize = 11.5,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 8)
            };
            cpuPanel.Children.Add(_txtPcHwSummary);

            DockPanel xmlRow = new DockPanel();
            StackPanel xmlBtns = new StackPanel { Orientation = Orientation.Horizontal };
            Button btnApplyXml = CreateSecondaryButton("Salvar & Aplicar no settings.xml");
            btnApplyXml.Click += delegate
            {
                PullConfigFromControls();
                SaveConfig();
                ApplyPcSettingsToXml(false);
            };
            Button btnAutoOptPc = CreateSecondaryButton("🔍 Auto-Detectar & Otimizar PC");
            btnAutoOptPc.Margin = new Thickness(8, 0, 0, 0);
            btnAutoOptPc.Click += delegate { RunAutoAdaptForCurrentPc(); };
            xmlBtns.Children.Add(btnApplyXml);
            xmlBtns.Children.Add(btnAutoOptPc);
            DockPanel.SetDock(xmlBtns, Dock.Left);
            xmlRow.Children.Add(xmlBtns);
            _txtSettingsXmlStatus = new TextBlock
            {
                Text = "O settings.xml será ajustado automaticamente ao clicar em INICIAR GTA 6.",
                Foreground = BrushHex("#93C5FD"),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 0, 0),
                TextWrapping = TextWrapping.Wrap
            };
            xmlRow.Children.Add(_txtSettingsXmlStatus);
            cpuPanel.Children.Add(xmlRow);

            stack.Children.Add(WrapCard("2. Otimização CPU + GPU, RAM 16 GB & Baixo Delay", cpuPanel));

            // CARD 3: CONTROLS TRANSLATED FROM XBOX TO PC
            StackPanel ctrlPanel = new StackPanel();
            _chkPcControlsRemap = MakeCheckBox("Ativar Tradução Completa GTA PC — 1 ms (Mouse Esq/Dir/Meio/Laterais, Shift, Espaço, Ctrl, Alt, R, G, B, T, V, M, 1–4 — F8 pausa)");
            ctrlPanel.Children.Add(_chkPcControlsRemap);
            ctrlPanel.Children.Add(new TextBlock
            {
                Text = "Ativo apenas na janela do GTA 6 com timer de 1 ms (sem disparo acidental ao clicar na janela; aceita também controle Xbox USB e teclas nativas):",
                Foreground = BrushHex("#8B949E"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 8)
            });

            Grid keyGrid = new Grid();
            keyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            keyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
            keyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel colL = new StackPanel();
            AddControlMappingRow(colL, "W / A / S / D", "Mover / Dirigir (Analógico Esq.)");
            AddControlMappingRow(colL, "Mouse (Mover)", "Câmera (Mouse Look)  •  ou I/J/K/L");
            AddControlMappingRow(colL, "Botão Dir. / Esq.", "Mirar / Freio (Z)  •  Atirar / Acelerar (C)");
            AddControlMappingRow(colL, "Mouse Meio / Lat.", "Olhar atrás R3 (H)  •  M4/M5 = LB/RB (Q/E)");
            AddControlMappingRow(colL, "Shift Esq. / Espaço", "Sprint / Confirmar (Enter)  •  Pular / Freio mão (X)");
            AddControlMappingRow(colL, "Ctrl Esq. / R / G", "Agachar (F)  •  Recarregar/Voltar (Back)  •  Veículo (Y)");
            Grid.SetColumn(colL, 0);
            keyGrid.Children.Add(colL);

            StackPanel colR = new StackPanel();
            AddControlMappingRow(colR, "Q / E", "LB / RB (Roda de armas / Cobertura)");
            AddControlMappingRow(colR, "Alt Esq. / T / B", "Personagem/Zoom (↓)  •  Celular (↑)  •  Olhar atrás (H)");
            AddControlMappingRow(colR, "F / H", "Pressionar L3 / R3 (Agachar / Olhar atrás)");
            AddControlMappingRow(colR, "V  ou  Tab", "View (Trocar câmera / Mapa)");
            AddControlMappingRow(colR, "M  ou  Esc", "Menu (Pausa)  •  F8 pausa/reativa tradução");
            AddControlMappingRow(colR, "1–4  ou  Setas", "D-Pad ↑ ↓ ← → (Celular / Zoom / Rádio / Farol)");
            Grid.SetColumn(colR, 2);
            keyGrid.Children.Add(colR);

            ctrlPanel.Children.Add(keyGrid);
            stack.Children.Add(WrapCard("3. Controles Traduzidos (Xbox Console → Teclado & Mouse GTA PC — 19 Atalhos)", ctrlPanel));

            sv.Content = stack;
            tab.Content = sv;
            return tab;
        }

        private string GetVictorySettingsPath()
        {
            string engDir = string.IsNullOrEmpty(_cfg.EngineExe) ? Path.Combine(_appDir, "engine") : Path.GetDirectoryName(_cfg.EngineExe);
            return Path.Combine(engDir, "victory-settings.txt");
        }

        private Dictionary<string, string> ReadVictorySettingsFile()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                string path = GetVictorySettingsPath();
                if (!File.Exists(path)) return map;
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string l = lines[i].Trim();
                    if (l.Length == 0 || l.StartsWith("#") || l.StartsWith(";")) continue;
                    int eq = l.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = l.Substring(0, eq).Trim();
                    string v = l.Substring(eq + 1).Trim();
                    if (k.StartsWith("VICTORY_", StringComparison.OrdinalIgnoreCase))
                    {
                        map[k] = v;
                    }
                }
            }
            catch { }
            return map;
        }

        private static int FindComboIndexByTag(ComboBox cb, string val, int fallback)
        {
            if (cb == null || string.IsNullOrEmpty(val)) return fallback;
            for (int i = 0; i < cb.Items.Count; i++)
            {
                ComboBoxItem item = cb.Items[i] as ComboBoxItem;
                if (item != null && item.Tag != null && string.Equals(item.Tag.ToString(), val, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return fallback;
        }

        private static string GetSelectedTag(ComboBox cb, string fallback)
        {
            if (cb == null) return fallback;
            ComboBoxItem item = cb.SelectedItem as ComboBoxItem;
            return (item != null && item.Tag != null) ? item.Tag.ToString() : fallback;
        }

        private static ComboBox MakeTagCombo(params string[] tagLabelPairs)
        {
            ComboBox cb = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            for (int i = 0; i + 1 < tagLabelPairs.Length; i += 2)
            {
                cb.Items.Add(new ComboBoxItem { Tag = tagLabelPairs[i], Content = tagLabelPairs[i + 1] });
            }
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
            return cb;
        }

        private void OpenAmdAdrenalinOrGuide()
        {
            string[] candidates = new string[]
            {
                @"C:\Program Files\AMD\CNext\CNext\Radeonsoftware.exe",
                @"C:\Program Files\AMD\CNext\CNext\RadeonSoftware.exe"
            };
            for (int i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(candidates[i]))
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(candidates[i]) { UseShellExecute = true });
                        if (_f1TxtStatus != null) _f1TxtStatus.Text = "AMD Adrenalin aberto! Adicione engine\\victory.exe em Jogos e ative AFMF 2 + Anti-Lag.";
                        return;
                    }
                    catch { }
                }
            }
            MessageBox.Show(
                "Como ativar AMD Fluid Motion Frames 2 (AFMF 2 — dobra FPS para ~24–36 FPS limpos):\n\n" +
                "1. Abra o AMD Software: Adrenalin Edition.\n" +
                "2. Vá em Jogos → Adicionar um jogo → selecione:\n   " + _cfg.EngineExe + "\n" +
                "3. No perfil do victory.exe ative:\n" +
                "   • AMD Fluid Motion Frames 2: ATIVADO (Modo de Pesquisa: Alto)\n" +
                "   • Radeon Anti-Lag: ATIVADO\n" +
                "   • Aguardar Atualização Vertical (VSync): SEMPRE DESLIGADO\n" +
                "4. Mantenha Tela Cheia Sem Bordas (VICTORY_FULLSCREEN=1) marcada aqui no launcher.",
                "AMD AFMF 2 — Speaks Devs GTA VI", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private TabItem BuildF1MenuTab()
        {
            TabItem tab = new TabItem { Header = "🎛  Menu F1 (PT-BR)" };
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 8, 4, 8) };
            StackPanel stack = new StackPanel();

            // CARD 0: STATUS + AMD AFMF 2 30 FPS GUIDE
            StackPanel afmfPanel = new StackPanel();
            afmfPanel.Children.Add(new TextBlock
            {
                Text = "O Menu F1 e o Painel de Estatísticas F3 dentro do jogo (engine\\victory.exe) foram 100% traduzidos para Português (116 textos; backup original em victory-en-backup.exe) e sincronizam nos dois sentidos com engine\\victory-settings.txt — inclusive 'SALVAR E REINICIAR' reinicia direto pelo Speaks Devs!",
                Foreground = BrushHex("#C9D1D9"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 8)
            });
            afmfPanel.Children.Add(new TextBlock
            {
                Text = "⚡ Caminho Limpo para 24–36 FPS em GPU AMD (RX 6600 LE / RX 6000 / RX 7000): o motor traduz DX12X no CPU (~11–13 FPS reais limpos). Com Tela Cheia Sem Bordas (VICTORY_FULLSCREEN=1) + VSync Off já ativos abaixo, adicione engine\\victory.exe no AMD Software: Adrenalin Edition e ligue AMD Fluid Motion Frames 2 (AFMF 2) + Anti-Lag para dobrar os quadros direto na placa de vídeo com zero custo extra no CPU.",
                Foreground = BrushHex("#93C5FD"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 8)
            });
            StackPanel topBtns = new StackPanel { Orientation = Orientation.Horizontal };
            Button btnAmd = CreatePrimaryButton("⚡ Abrir AMD Adrenalin (Ativar AFMF 2)");
            btnAmd.FontSize = 12.5;
            btnAmd.Padding = new Thickness(14, 6, 14, 6);
            btnAmd.Click += delegate { OpenAmdAdrenalinOrGuide(); };
            Button btnReloadF1 = CreateSecondaryButton("🔄 Recarregar do F1");
            btnReloadF1.Margin = new Thickness(8, 0, 0, 0);
            btnReloadF1.Click += delegate { LoadF1ControlsFromFile(); };
            Button btnOpenF1File = CreateSecondaryButton("📂 Abrir victory-settings.txt");
            btnOpenF1File.Margin = new Thickness(8, 0, 0, 0);
            btnOpenF1File.Click += delegate
            {
                string p = GetVictorySettingsPath();
                if (!File.Exists(p)) SaveF1ControlsToFile(true);
                try { Process.Start(new ProcessStartInfo("notepad.exe", "\"" + p + "\"") { UseShellExecute = true }); } catch { }
            };
            topBtns.Children.Add(btnAmd);
            topBtns.Children.Add(btnReloadF1);
            topBtns.Children.Add(btnOpenF1File);
            afmfPanel.Children.Add(topBtns);
            stack.Children.Add(WrapCard("1. Menu F1 Traduzido (PT-BR) & Guia AMD AFMF 2 (30 FPS Limpo)", afmfPanel));

            // CARD 1: DISPLAY, FPS & INPUT
            StackPanel dispPanel = new StackPanel();
            Grid g1 = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            g1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            g1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel cFps = new StackPanel();
            cFps.Children.Add(MakeLabel("Limite de FPS no F1 (VICTORY_MENU_FPS)"));
            _f1CmbFps = MakeTagCombo("1000", "Sem limite (1000 — Recomendado)", "120", "120 FPS", "60", "60 FPS", "30", "30 FPS (Padrão console)");
            cFps.Children.Add(_f1CmbFps);
            Grid.SetColumn(cFps, 0); g1.Children.Add(cFps);

            StackPanel cCons = new StackPanel();
            cCons.Children.Add(MakeLabel("Console Emulado (VICTORY_MENU_CONSOLE)"));
            _f1CmbConsole = MakeTagCombo("series-s", "Xbox Series S (Mais Rápido — Recomendado)", "series-x", "Xbox Series X (1440p — GPUs >=12 GB)");
            cCons.Children.Add(_f1CmbConsole);
            Grid.SetColumn(cCons, 2); g1.Children.Add(cCons);
            dispPanel.Children.Add(g1);

            Grid g2 = new Grid { Margin = new Thickness(0, 2, 0, 8) };
            g2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            g2.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel cSRes = new StackPanel();
            cSRes.Children.Add(MakeLabel("Imagem Series S (VICTORY_MENU_S_RES — AMD mantenha 720p)"));
            _f1CmbSRes = MakeTagCombo("720", "1280×720 (Do jogo — Obrigatório em AMD FSR 4)", "626", "1113×626 (Exige NVIDIA DLSS)", "540", "960×540 (Mais rápido — Exige NVIDIA DLSS)", "1080", "1920×1080 (Exige NVIDIA DLAA)");
            cSRes.Children.Add(_f1CmbSRes);
            Grid.SetColumn(cSRes, 0); g2.Children.Add(cSRes);

            StackPanel cXRes = new StackPanel();
            cXRes.Children.Add(MakeLabel("Imagem Series X (VICTORY_MENU_RES)"));
            _f1CmbXRes = MakeTagCombo("1080to1440", "1080p para 1440p (Mais leve no Series X)", "1440", "2560×1440 Nativo", "4k", "3840×2160 (4K)");
            cXRes.Children.Add(_f1CmbXRes);
            Grid.SetColumn(cXRes, 2); g2.Children.Add(cXRes);
            dispPanel.Children.Add(g2);

            _f1ChkFullscreen = MakeCheckBox("Tela Cheia Sem Bordas (VICTORY_FULLSCREEN=1 — Recomendado para DirectFlip e AMD AFMF 2)");
            _f1ChkFpsLine = MakeCheckBox("Mostrar FPS no Topo da Tela (VICTORY_FPS_LINE — muda ao vivo no F1)");
            _f1ChkPanel = MakeCheckBox("Painel Completo de Estatísticas F3 (VICTORY_PANEL — muda ao vivo no F1)");
            _f1ChkMouseCapture = MakeCheckBox("Captura de Mouse na Janela (VICTORY_MOUSE_CAPTURE=1)");
            _f1ChkImeEnglish = MakeCheckBox("Layout Teclado EN-US no Jogo (VICTORY_IME_ENGLISH=1 — evita bugs de acento)");
            dispPanel.Children.Add(_f1ChkFullscreen);
            dispPanel.Children.Add(_f1ChkFpsLine);
            dispPanel.Children.Add(_f1ChkPanel);
            dispPanel.Children.Add(_f1ChkMouseCapture);
            dispPanel.Children.Add(_f1ChkImeEnglish);
            stack.Children.Add(WrapCard("2. Tela, FPS, Resolução e Controles do F1", dispPanel));

            // CARD 2: LIGHTING & VISUALS
            StackPanel lightPanel = new StackPanel();
            Grid g3 = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            g3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            g3.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel cAmb = new StackPanel();
            cAmb.Children.Add(MakeLabel("Estimativa de Luz Ambiente (VICTORY_AMBIENT)"));
            _f1CmbAmbient = MakeTagCombo("0.95", "0.95 (Equilibrado v16 — Recomendado)", "0.85", "0.85 (Suave PC)", "1.0", "1.0 (Mais Clara em Interiores)", "0.65", "0.65 (Cinematográfica)", "0.5", "0.5 (Escura)");
            cAmb.Children.Add(_f1CmbAmbient);
            Grid.SetColumn(cAmb, 0); g3.Children.Add(cAmb);

            StackPanel cFog = new StackPanel();
            cFog.Children.Add(MakeLabel("Limite de Neblina / Atmosfera (VICTORY_AMBIENT_AIR)"));
            _f1CmbFog = MakeTagCombo("1.25", "1.25 (Padrão v16 Nítido — Recomendado)", "1.2", "1.2 (Suave)", "1.5", "1.5 (Mais Neblina)", "1.0", "1.0 (Reduzida)");
            cFog.Children.Add(_f1CmbFog);
            Grid.SetColumn(cFog, 2); g3.Children.Add(cFog);
            lightPanel.Children.Add(g3);

            _f1ChkUpscaleReset = MakeCheckBox("Anti-Fantasma FSR4 (VICTORY_UPSCALE_RESET=1 — elimina 100% da sombra/rastro ao mover personagem e borda quadriculada na AMD)");
            _f1ChkComposeNan = MakeCheckBox("Clamping Anti-NaN na Composição (VICTORY_COMPOSE_NAN=1 — evita pixels pretos/estourados na composição)");
            _f1ChkSpecular = MakeCheckBox("Estimativa de Reflexos (VICTORY_AMBIENT_SPECULAR=1 — corrige materiais sem RT)");
            _f1ChkWaterLight = MakeCheckBox("Luz na Água Turquesa (VICTORY_WATER_LIGHT=1 — mantém visual lindo no mar)");
            _f1ChkLeaveOut = MakeCheckBox("Deixar Calor & Defrag de Decals de Fora (VICTORY_LEAVE_OUT — ganha 20–35 ms na RX 6600 LE e tira borrão)");
            lightPanel.Children.Add(_f1ChkUpscaleReset);
            lightPanel.Children.Add(_f1ChkComposeNan);
            lightPanel.Children.Add(_f1ChkSpecular);
            lightPanel.Children.Add(_f1ChkWaterLight);
            lightPanel.Children.Add(_f1ChkLeaveOut);
            stack.Children.Add(WrapCard("3. Anti-Fantasma, Iluminação, Água e Shaders do F1", lightPanel));

            // CARD 3: ENGINE TUNING (TRANSLATED F1 ADVANCED OPTIONS)
            StackPanel engPanel = new StackPanel();
            Grid g4 = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            g4.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel cRel = new StackPanel();
            cRel.Children.Add(MakeLabel("Relay (VICTORY_RELAY)"));
            _f1CmbRelay = MakeTagCombo("2", "2 (Máx. Velocidade)", "1", "1 (Padrão)", "0", "0 (Desligado)");
            cRel.Children.Add(_f1CmbRelay); Grid.SetColumn(cRel, 0); g4.Children.Add(cRel);

            StackPanel cSteps = new StackPanel();
            cSteps.Children.Add(MakeLabel("Passos GPU (CARD_STEPS)"));
            _f1CmbCardSteps = MakeTagCombo("1", "1 (Seguro — sem bug)", "2", "2 (Cópias na GPU)", "0", "0 (Desligado)");
            cSteps.Children.Add(_f1CmbCardSteps); Grid.SetColumn(cSteps, 2); g4.Children.Add(cSteps);

            StackPanel cInd = new StackPanel();
            cInd.Children.Add(MakeLabel("Lote Indireto (BATCH)"));
            _f1CmbIndirectBatch = MakeTagCombo("2", "2 (Recomendado)", "4", "4", "1", "1");
            cInd.Children.Add(_f1CmbIndirectBatch); Grid.SetColumn(cInd, 4); g4.Children.Add(cInd);

            StackPanel cJoin = new StackPanel();
            cJoin.Children.Add(MakeLabel("Unir Partes (JOIN_PARTS)"));
            _f1CmbJoinParts = MakeTagCombo("24", "24 (Ótimo — Padrão v16)", "16", "16 (Estável)", "8", "8 (Padrão F1)", "1", "1 (Desligado)");
            cJoin.Children.Add(_f1CmbJoinParts); Grid.SetColumn(cJoin, 6); g4.Children.Add(cJoin);

            StackPanel cSub = new StackPanel();
            cSub.Children.Add(MakeLabel("Fila Pipeline (SUBMIT_FRAMES)"));
            _f1CmbSubmitFrames = MakeTagCombo("2", "2 (Máx. FPS — Padrão v19)", "1", "1 (Delay Mínimo)", "3", "3 (Estabilidade p99)");
            cSub.Children.Add(_f1CmbSubmitFrames); Grid.SetColumn(cSub, 8); g4.Children.Add(cSub);
            engPanel.Children.Add(g4);

            StackPanel cVramCap = new StackPanel { Margin = new Thickness(0, 4, 0, 6) };
            cVramCap.Children.Add(MakeLabel("Teto de VRAM Seguro WDDM (VICTORY_VRAM_BUDGET_MB — Evita estouro de VRAM/RAM e quedas para 1–2 FPS, sem perda visual)"));
            _f1CmbVramBudget = MakeTagCombo(
                "auto", "Automático por GPU (v19: 5888 MB em 8 GB / 4608 MB em 6 GB / 9216 MB em 12 GB — Recomendado)",
                "5888", "5888 MB (8 GB Seguro — Folga para Windows/OBS)",
                "6144", "6144 MB (8 GB Máximo)",
                "4608", "4608 MB (GPUs 6 GB VRAM)",
                "9216", "9216 MB (GPUs 10–12 GB VRAM)",
                "off", "Sem teto (apenas GPUs >=16 GB VRAM)");
            cVramCap.Children.Add(_f1CmbVramBudget);
            engPanel.Children.Add(cVramCap);

            _f1ChkEarlyDepth = MakeCheckBox("Teste de Profundidade Cedo (VICTORY_EARLY_DEPTH=1 — economiza GPU)");
            _f1ChkWcNoBack = MakeCheckBox("Pular Copy-Backs Grandes (VICTORY_WC_NO_BACK=1 — corta CopyBack pela metade)");
            _f1ChkSoftViews = MakeCheckBox("Views Leves sem Travadas (VICTORY_SOFT_VIEWS=copies — evita congelamentos)");
            _f1ChkTexNoWait = MakeCheckBox("Texturas Sem Espera (VICTORY_TEXTURE_NO_WAIT=1 — remove travas de streaming)");
            _f1ChkAsyncSubmit = MakeCheckBox("Envio Assíncrono (VICTORY_ASYNC_SUBMIT=1 — essencial para máximo FPS)");
            _f1ChkThin = MakeCheckBox("Listas Thin (VICTORY_THIN=1 — experimental: pode aumentar picos de latência em 8C ou ocultar cabeças)");
            engPanel.Children.Add(_f1ChkEarlyDepth);
            engPanel.Children.Add(_f1ChkWcNoBack);
            engPanel.Children.Add(_f1ChkSoftViews);
            engPanel.Children.Add(_f1ChkTexNoWait);
            engPanel.Children.Add(_f1ChkAsyncSubmit);
            engPanel.Children.Add(_f1ChkThin);

            DockPanel f1SaveBar = new DockPanel { Margin = new Thickness(0, 10, 0, 2) };
            StackPanel f1Btns = new StackPanel { Orientation = Orientation.Horizontal };
            Button btnSaveF1 = CreatePrimaryButton("💾 Salvar Menu F1 (victory-settings.txt)");
            btnSaveF1.FontSize = 12.5;
            btnSaveF1.Padding = new Thickness(14, 6, 14, 6);
            btnSaveF1.Click += delegate { SaveF1ControlsToFile(false); };
            Button btnResetF1 = CreateSecondaryButton("↩ Restaurar Padrões Speaks Devs v19");
            btnResetF1.Margin = new Thickness(8, 0, 0, 0);
            btnResetF1.Click += delegate
            {
                try
                {
                    string p = GetVictorySettingsPath();
                    if (File.Exists(p)) File.Delete(p);
                }
                catch { }
                LoadF1ControlsFromFile();
                if (_f1TxtStatus != null) _f1TxtStatus.Text = "Menu F1 restaurado para os padrões otimizados Speaks Devs v19.";
            };
            f1Btns.Children.Add(btnSaveF1);
            f1Btns.Children.Add(btnResetF1);
            DockPanel.SetDock(f1Btns, Dock.Left);
            f1SaveBar.Children.Add(f1Btns);

            _f1TxtStatus = new TextBlock
            {
                Text = "Sincronizado com engine\\victory-settings.txt.",
                Foreground = BrushHex("#93C5FD"),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 0, 0),
                TextWrapping = TextWrapping.Wrap
            };
            f1SaveBar.Children.Add(_f1TxtStatus);
            engPanel.Children.Add(f1SaveBar);
            stack.Children.Add(WrapCard("4. Ajustes Avançados do Motor (F1 Traduzido — Ray Tracing e Port Constants bloqueados por segurança)", engPanel));

            sv.Content = stack;
            tab.Content = sv;
            return tab;
        }

        private void LoadF1ControlsFromFile()
        {
            if (_f1CmbFps == null) return;
            Dictionary<string, string> f1 = ReadVictorySettingsFile();
            Func<string, string, string> g = delegate(string k, string defVal)
            {
                string v;
                return (f1.TryGetValue(k, out v) && !string.IsNullOrEmpty(v)) ? v : defVal;
            };
            Func<string, bool, bool> gb = delegate(string k, bool defVal)
            {
                string v;
                if (!f1.TryGetValue(k, out v) || string.IsNullOrEmpty(v)) return defVal;
                return v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(v, "copies", StringComparison.OrdinalIgnoreCase);
            };

            _f1CmbFps.SelectedIndex = FindComboIndexByTag(_f1CmbFps, g("VICTORY_MENU_FPS", _cfg.FpsMax > 0 ? _cfg.FpsMax.ToString(CultureInfo.InvariantCulture) : "1000"), 0);
            _f1CmbConsole.SelectedIndex = FindComboIndexByTag(_f1CmbConsole, g("VICTORY_MENU_CONSOLE", _cfg.ConsoleProfile), 0);
            _f1CmbSRes.SelectedIndex = FindComboIndexByTag(_f1CmbSRes, g("VICTORY_MENU_S_RES", "720"), 0);
            _f1CmbXRes.SelectedIndex = FindComboIndexByTag(_f1CmbXRes, g("VICTORY_MENU_RES", "1080to1440"), 0);
            _f1CmbAmbient.SelectedIndex = FindComboIndexByTag(_f1CmbAmbient, g("VICTORY_AMBIENT", _cfg.PcIndoorLightMode == 0 ? "1.0" : (_cfg.PcIndoorLightMode == 2 ? "0.65" : "0.95")), 0);
            _f1CmbFog.SelectedIndex = FindComboIndexByTag(_f1CmbFog, g("VICTORY_AMBIENT_AIR", _cfg.PcIndoorLightMode == 0 ? "1.5" : (_cfg.PcIndoorLightMode == 2 ? "1.0" : "1.25")), 0);
            _f1CmbRelay.SelectedIndex = FindComboIndexByTag(_f1CmbRelay, g("VICTORY_RELAY", "2"), 0);
            _f1CmbCardSteps.SelectedIndex = FindComboIndexByTag(_f1CmbCardSteps, g("VICTORY_CARD_STEPS", "1"), 0);
            _f1CmbIndirectBatch.SelectedIndex = FindComboIndexByTag(_f1CmbIndirectBatch, g("VICTORY_INDIRECT_BATCH", "2"), 0);
            _f1CmbJoinParts.SelectedIndex = FindComboIndexByTag(_f1CmbJoinParts, g("VICTORY_JOIN_PARTS", "24"), 0);
            if (_f1CmbSubmitFrames != null)
                _f1CmbSubmitFrames.SelectedIndex = FindComboIndexByTag(_f1CmbSubmitFrames, g("VICTORY_SUBMIT_FRAMES", _cfg.PcLowLatency ? "2" : "3"), 0);
            if (_f1CmbVramBudget != null)
            {
                string vb;
                if (!f1.TryGetValue("VICTORY_VRAM_BUDGET_MB", out vb))
                    _f1CmbVramBudget.SelectedIndex = FindComboIndexByTag(_f1CmbVramBudget, "auto", 0);
                else if (string.IsNullOrEmpty(vb))
                    _f1CmbVramBudget.SelectedIndex = FindComboIndexByTag(_f1CmbVramBudget, "off", 0);
                else
                    _f1CmbVramBudget.SelectedIndex = FindComboIndexByTag(_f1CmbVramBudget, vb, 0);
            }

            _f1ChkFullscreen.IsChecked = gb("VICTORY_FULLSCREEN", _cfg.PcBorderless);
            _f1ChkFpsLine.IsChecked = gb("VICTORY_FPS_LINE", _cfg.ShowPanel);
            _f1ChkPanel.IsChecked = gb("VICTORY_PANEL", _cfg.ShowPanel);
            _f1ChkMouseCapture.IsChecked = gb("VICTORY_MOUSE_CAPTURE", _cfg.MouseLook);
            _f1ChkImeEnglish.IsChecked = gb("VICTORY_IME_ENGLISH", true);
            if (_f1ChkUpscaleReset != null) _f1ChkUpscaleReset.IsChecked = gb("VICTORY_UPSCALE_RESET", _hw.GpuVendor != "NVIDIA");
            if (_f1ChkComposeNan != null) _f1ChkComposeNan.IsChecked = gb("VICTORY_COMPOSE_NAN", true);
            _f1ChkSpecular.IsChecked = gb("VICTORY_AMBIENT_SPECULAR", true);
            _f1ChkWaterLight.IsChecked = gb("VICTORY_WATER_LIGHT", true);
            string leaveOut;
            bool leaveOutOn = !f1.TryGetValue("VICTORY_LEAVE_OUT", out leaveOut) ? _cfg.WatchdogBypass : !string.IsNullOrEmpty(leaveOut);
            _f1ChkLeaveOut.IsChecked = leaveOutOn;
            _f1ChkEarlyDepth.IsChecked = gb("VICTORY_EARLY_DEPTH", true);
            _f1ChkWcNoBack.IsChecked = gb("VICTORY_WC_NO_BACK", true);
            _f1ChkSoftViews.IsChecked = gb("VICTORY_SOFT_VIEWS", true);
            _f1ChkTexNoWait.IsChecked = gb("VICTORY_TEXTURE_NO_WAIT", true);
            _f1ChkAsyncSubmit.IsChecked = gb("VICTORY_ASYNC_SUBMIT", true);
            _f1ChkThin.IsChecked = gb("VICTORY_THIN", false);

            if (_f1TxtStatus != null)
            {
                _f1TxtStatus.Text = File.Exists(GetVictorySettingsPath())
                    ? "Carregado de engine\\victory-settings.txt (" + f1.Count + " chaves)."
                    : "Usando padrões Speaks Devs v19 (POOL_SMALL + 0 MB CPU Snap + Pipeline 2x + VRAM Cap).";
            }
        }

        private void SaveF1ControlsToFile(bool silent)
        {
            if (_f1CmbFps == null) return;
            try
            {
                string path = GetVictorySettingsPath();
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                List<string> lines = new List<string>();
                lines.Add("# Salvo pelo Speaks Devs Launcher v19 / Menu F1 PT-BR; aplicado em todo inicio.");
                lines.Add("VICTORY_MENU_FPS=" + GetSelectedTag(_f1CmbFps, "1000"));
                lines.Add("VICTORY_MENU_CONSOLE=" + GetSelectedTag(_f1CmbConsole, "series-s"));
                lines.Add("VICTORY_MENU_S_RES=" + GetSelectedTag(_f1CmbSRes, "720"));
                lines.Add("VICTORY_MENU_RES=" + GetSelectedTag(_f1CmbXRes, "1080to1440"));
                lines.Add("VICTORY_FULLSCREEN=" + ((_f1ChkFullscreen.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_FPS_LINE=" + ((_f1ChkFpsLine.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_PANEL=" + ((_f1ChkPanel.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_MOUSE_CAPTURE=" + ((_f1ChkMouseCapture.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_IME_ENGLISH=" + ((_f1ChkImeEnglish.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_UPSCALE_RESET=" + ((_f1ChkUpscaleReset != null && _f1ChkUpscaleReset.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_COMPOSE_NAN=" + ((_f1ChkComposeNan != null && _f1ChkComposeNan.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_AMBIENT=" + GetSelectedTag(_f1CmbAmbient, "0.95"));
                lines.Add("VICTORY_AMBIENT_AIR=" + GetSelectedTag(_f1CmbFog, "1.25"));
                lines.Add("VICTORY_AMBIENT_SPECULAR=" + ((_f1ChkSpecular.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_WATER_LIGHT=" + ((_f1ChkWaterLight.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_LEAVE_OUT=" + ((_f1ChkLeaveOut.IsChecked == true) ? "02384a60fda6f2d0,731a39171b568298" : ""));
                lines.Add("VICTORY_EARLY_DEPTH=" + ((_f1ChkEarlyDepth.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_WC_NO_BACK=" + ((_f1ChkWcNoBack.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_SOFT_VIEWS=" + ((_f1ChkSoftViews.IsChecked == true) ? "copies" : "0"));
                lines.Add("VICTORY_TEXTURE_NO_WAIT=" + ((_f1ChkTexNoWait.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_RELAY=" + GetSelectedTag(_f1CmbRelay, "2"));
                lines.Add("VICTORY_CARD_STEPS=" + GetSelectedTag(_f1CmbCardSteps, "1"));
                lines.Add("VICTORY_INDIRECT_BATCH=" + GetSelectedTag(_f1CmbIndirectBatch, "2"));
                lines.Add("VICTORY_JOIN_PARTS=" + GetSelectedTag(_f1CmbJoinParts, "24"));
                lines.Add("VICTORY_SUBMIT_FRAMES=" + (_f1CmbSubmitFrames != null ? GetSelectedTag(_f1CmbSubmitFrames, "2") : "2"));
                lines.Add("VICTORY_ASYNC_SUBMIT=" + ((_f1ChkAsyncSubmit.IsChecked == true) ? "1" : "0"));
                lines.Add("VICTORY_THIN=" + ((_f1ChkThin.IsChecked == true) ? "1" : "0"));
                if (_f1CmbVramBudget != null)
                {
                    string vbTag = GetSelectedTag(_f1CmbVramBudget, "auto");
                    if (string.Equals(vbTag, "off", StringComparison.OrdinalIgnoreCase))
                        lines.Add("VICTORY_VRAM_BUDGET_MB=");
                    else if (!string.Equals(vbTag, "auto", StringComparison.OrdinalIgnoreCase))
                        lines.Add("VICTORY_VRAM_BUDGET_MB=" + vbTag);
                }

                File.WriteAllLines(path, lines.ToArray(), new UTF8Encoding(false));

                // Keep main launcher fullscreen & console synced smoothly
                _cfg.PcBorderless = (_f1ChkFullscreen.IsChecked == true);
                if (_chkPcBorderless != null) _chkPcBorderless.IsChecked = _cfg.PcBorderless;
                SaveConfig();

                if (_f1TxtStatus != null) _f1TxtStatus.Text = "Salvo em engine\\victory-settings.txt (" + DateTime.Now.ToString("HH:mm:ss") + "). Aplicado no próximo início!";
                if (!silent) _txtStatus.Text = "Menu F1 salvo em engine\\victory-settings.txt.";
            }
            catch (Exception ex)
            {
                if (_f1TxtStatus != null) _f1TxtStatus.Text = "Erro ao salvar victory-settings.txt: " + ex.Message;
            }
        }

        private string EnsureF1RestartScript(string engDir)
        {
            string scriptPath = Path.Combine(engDir, "f1-restart.ps1");
            try
            {
                string selfExe = Assembly.GetExecutingAssembly().Location;
                string content =
                    "# Speaks Devs v19 — Reinicio automatico acionado pelo Menu F1 (SALVAR E REINICIAR)\r\n" +
                    "param()\r\n" +
                    "$exe = '" + selfExe.Replace("'", "''") + "'\r\n" +
                    "if ($env:VICTORY_PRELOAD -eq '1') {\r\n" +
                    "    Start-Process -FilePath $exe -ArgumentList '--autopreload' -WorkingDirectory (Split-Path $exe -Parent)\r\n" +
                    "} else {\r\n" +
                    "    Start-Process -FilePath $exe -ArgumentList '--autolaunch' -WorkingDirectory (Split-Path $exe -Parent)\r\n" +
                    "}\r\n";
                File.WriteAllText(scriptPath, content, new UTF8Encoding(false));
            }
            catch { }
            return scriptPath;
        }

        private static void AddControlMappingRow(StackPanel parent, string keys, string desc)
        {
            DockPanel row = new DockPanel { Margin = new Thickness(0, 2, 0, 4) };
            Border badge = new Border
            {
                Background = BrushHex("#1F2937"),
                BorderBrush = BrushHex("#374151"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(7, 2, 7, 2),
                Margin = new Thickness(0, 0, 8, 0),
                MinWidth = 128
            };
            badge.Child = new TextBlock
            {
                Text = keys,
                Foreground = BrushHex("#F9FAFB"),
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            DockPanel.SetDock(badge, Dock.Left);
            row.Children.Add(badge);
            row.Children.Add(new TextBlock
            {
                Text = desc,
                Foreground = BrushHex("#C9D1D9"),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            });
            parent.Children.Add(row);
        }

        private string GetSettingsXmlPath()
        {
            if (string.IsNullOrEmpty(_cfg.DataDir)) return "";
            return Path.Combine(_cfg.DataDir, "7952987A", "storage", "settings", "settings.xml");
        }

        private static void SetXmlScalar(ref string xml, string tag, string val)
        {
            xml = Regex.Replace(
                xml,
                @"(<" + Regex.Escape(tag) + @"\s+value="")[^""]*(""\s*/>)",
                "${1}" + val + "${2}");
        }

        private static void SetXmlResolution(ref string xml, string tag, int width, int height)
        {
            xml = Regex.Replace(
                xml,
                @"(<" + Regex.Escape(tag) + @">\s*<width\s+value="")[^""]*(""\s*/>\s*<height\s+value="")[^""]*(""\s*/>\s*</" + Regex.Escape(tag) + @">)",
                "${1}" + width.ToString(CultureInfo.InvariantCulture) + "${2}" + height.ToString(CultureInfo.InvariantCulture) + "${3}",
                RegexOptions.Singleline);
        }

        private readonly List<string> _displayModeChoices = new List<string>();

        private void ComputeThreadCounts(int profile, out int wideThreads, out int subThreads, out int pipeWorkers)
        {
            int cores = Math.Max(2, _hw.PhysicalCores);
            int threads = Math.Max(4, _hw.LogicalThreads);
            if (profile == 1)
            {
                wideThreads = Math.Max(4, Math.Min(6, cores - 2));
                subThreads = Math.Max(2, Math.Min(4, cores / 2));
                pipeWorkers = Math.Max(4, Math.Min(6, cores - 2));
            }
            else if (profile == 2)
            {
                wideThreads = Math.Max(4, Math.Min(10, cores + 2));
                subThreads = Math.Max(4, Math.Min(8, cores));
                pipeWorkers = Math.Max(6, Math.Min(12, threads - 2));
            }
            else
            {
                // Engine v13 verified sweet spot: WIDE_THREADS=8, DSTORAGE_WORKERS=6 on 8C/16T
                wideThreads = Math.Max(4, Math.Min(8, cores));
                subThreads = Math.Max(2, Math.Min(6, cores - 2));
                pipeWorkers = Math.Max(4, Math.Min(10, cores));
            }
        }

        private void PopulateDisplayModeChoices()
        {
            _cmbPcDisplayMode.Items.Clear();
            _displayModeChoices.Clear();
            string native = _hw.NativeMode;
            _displayModeChoices.Add(native);
            _cmbPcDisplayMode.Items.Add(string.Format(CultureInfo.InvariantCulture, "{0}  (Nativo Monitor @{1}Hz — Auto)", native.Replace("x", "×"), _hw.RefreshHz));

            string[] std = new string[] { "1920x1080", "1600x900", "1440x900", "1366x768", "1280x720", "2560x1440", "3840x2160" };
            string[] labels = new string[] { "Full HD", "HD+", "WXGA+", "HD Laptop", "HD Alívio", "Quad HD", "4K UHD" };
            for (int i = 0; i < std.Length; i++)
            {
                if (string.Equals(std[i], native, StringComparison.OrdinalIgnoreCase)) continue;
                _displayModeChoices.Add(std[i]);
                _cmbPcDisplayMode.Items.Add(std[i].Replace("x", "×") + "  (" + labels[i] + ")");
            }
        }

        private void RunAutoAdaptForCurrentPc()
        {
            _hw = HardwareProbe.Detect(true);
            string keepGame = _cfg.GameExe;
            string keepEngine = _cfg.EngineExe;
            string keepData = _cfg.DataDir;
            string keepCache = _cfg.CacheDir;
            string keepStream = _cfg.StreamCacheDir;
            LauncherConfig.ApplyHardwareProfile(_cfg, _hw, true);
            if (!string.IsNullOrEmpty(keepGame) && File.Exists(keepGame)) _cfg.GameExe = keepGame;
            if (!string.IsNullOrEmpty(keepEngine) && File.Exists(keepEngine)) _cfg.EngineExe = keepEngine;
            if (!string.IsNullOrEmpty(keepData)) _cfg.DataDir = keepData;
            if (!string.IsNullOrEmpty(keepCache)) _cfg.CacheDir = keepCache;
            if (!string.IsNullOrEmpty(keepStream)) _cfg.StreamCacheDir = keepStream;
            PopulateControlsFromConfig();
            SaveConfig();
            ApplyPcSettingsToXml(true);
            RefreshHealthBadges();
            _txtStatus.Text = "Auto-otimizado para: " + _hw.ShortLabel + " (" + _hw.NativeMode + ")";
        }

        private static void ParseDisplayMode(string mode, out int w, out int h)
        {
            w = 1440;
            h = 900;
            if (string.IsNullOrEmpty(mode)) return;
            string[] parts = mode.ToLowerInvariant().Replace("×", "x").Split('x');
            if (parts.Length == 2)
            {
                int pw, ph;
                if (int.TryParse(parts[0].Trim(), out pw) && int.TryParse(parts[1].Trim(), out ph) && pw >= 640 && ph >= 360)
                {
                    w = pw;
                    h = ph;
                }
            }
        }

        private const string DefaultSettingsXmlTemplate =
@"<?xml version=""1.0"" encoding=""UTF-8""?>

<rage__fwSystemSettingsCollection>
  <versionMajor value=""6"" />
  <versionMinor value=""0"" />
  <graphics>
    <versionMajor value=""6"" />
    <versionMinor value=""0"" />
    <hdr value=""false"" />
    <hdrIntensity value=""50"" />
    <hdrPeakBrightnessUIDefaultNits value=""600"" />
    <hdrPeakBrightnessGameDefaultNits value=""1000"" />
    <hdrPeakBrightnessManuallyChanged value=""false"" />
    <hdrPeakBrightness value=""1000"" />
    <hdrBlackLevels value=""50"" />
    <hdrFilmicMode value=""true"" />
    <gamma value=""20"" />
    <anisotropicFiltering value=""16"" />
    <desiredFPS value=""60"" />
    <fsrQuality value=""0"" />
    <graphicsQualityPreset value=""0.000000"" />
  </graphics>
  <advancedGraphics>
    <versionMajor value=""6"" />
    <versionMinor value=""0"" />
    <asyncComputeEnabled value=""true"" />
    <damageModelsEnabled value=""false"" />
    <decorationResolutionShift value=""2"" />
    <directionalScreenSpaceShadowQuality value=""0.000000"" />
    <fsrSharpen value=""0.000000"" />
    <grassLod value=""0.120000"" />
    <lodScale value=""0.580000"" />
    <texLodScale_Global value=""1.000000"" />
    <texLodScale_Mat_High value=""0.250000"" />
    <texLodScale_Mat_Med value=""0.500000"" />
    <texLodScale_Mat_Low value=""1.000000"" />
    <texLodScale_Buildings value=""1.000000"" />
    <texLodScale_Objects value=""1.000000"" />
    <texLodScale_HD value=""1.000000"" />
    <texLodScale_OrphanHD value=""1.000000"" />
    <texLodScale_LOD value=""2.000000"" />
    <texLodScale_SLOD1 value=""4.000000"" />
    <texLodScale_SLOD2 value=""8.000000"" />
    <texLodScale_SLOD3 value=""16.000000"" />
    <texLodScale_SLOD4 value=""32.000000"" />
    <smallCullThreshold value=""3.500000"" />
    <maxTexUpgradesPerFrame value=""96"" />
    <lensFlaresScreenResDivExponent value=""3"" />
    <motionBlur value=""true"" />
    <motionBlurLimit value=""16.000000"" />
    <motionBlurScale value=""1.000000"" />
    <rtLODLightShadows value=""false"" />
    <rtDynamicShadows value=""false"" />
    <shadowAlphaTintedShadows value=""false"" />
    <shadowLongShadows value=""false"" />
    <shadowParticleShadows value=""false"" />
    <sharpenEnabled value=""false"" />
    <sharpenIntensity value=""0.000000"" />
    <ssroSampleCount value=""1"" />
    <transferQueuesEnabled value=""true"" />
    <treeTessellationEnabled value=""false"" />
    <vehicleLodBias value=""0.550000"" />
    <vehicleHDCount value=""0"" />
    <volumetricsRaymarchResolutionUnclamped value=""false"" />
    <waterReflectionResX value=""128"" />
    <waterReflectionResY value=""64"" />
    <waterReflectionSSR value=""false"" />
    <worldHeightShadowQuality value=""0.000000"" />
    <mapMSAA value=""false"" />
    <vrsEnabled value=""false"" />
    <manualMipBias value=""-0.550000"" />
  </advancedGraphics>
  <video>
    <versionMajor value=""6"" />
    <versionMinor value=""0"" />
    <uiOverlay value=""false"" />
    <uiResolution>
      <width value=""1440"" />
      <height value=""900"" />
    </uiResolution>
    <adapterIndex value=""0"" />
    <outputIndex value=""0"" />
    <refreshRate>
      <numerator value=""60"" />
      <denominator value=""1"" />
    </refreshRate>
    <resolutionFullscreen>
      <width value=""1440"" />
      <height value=""900"" />
    </resolutionFullscreen>
    <tripleBuffered value=""false"" />
    <frameRateLimit value=""60"" />
    <vSync value=""0"" />
  </video>
  <videoCardDescription>Xbox Series S</videoCardDescription>
  <ai>
    <versionMajor value=""6"" />
    <versionMinor value=""0"" />
  </ai>
  <audio>
    <versionMajor value=""6"" />
    <versionMinor value=""0"" />
    <lowFrequencySoundUpdate value=""false"" />
  </audio>
  <population>
    <versionMajor value=""6"" />
    <versionMinor value=""0"" />
  </population>
  <physics>
    <versionMajor value=""6"" />
    <versionMinor value=""0"" />
  </physics>
</rage__fwSystemSettingsCollection>";

        private bool EnsureSettingsXmlExists(string xmlPath)
        {
            if (string.IsNullOrEmpty(xmlPath)) return false;
            if (File.Exists(xmlPath)) return true;
            if (LauncherConfig.HasVictoryRootAncestor(xmlPath)) return false;
            try
            {
                string dir = Path.GetDirectoryName(xmlPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(xmlPath, DefaultSettingsXmlTemplate, new UTF8Encoding(false));
                return File.Exists(xmlPath);
            }
            catch
            {
                return false;
            }
        }

        private static bool EnsureWindowsHighPerfGpu(string engineExe)
        {
            if (string.IsNullOrEmpty(engineExe)) return false;
            try
            {
                string full = Path.GetFullPath(engineExe);
                if (!File.Exists(full)) return false;
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (key == null) return false;
                    object cur = key.GetValue(full);
                    if (cur == null || !string.Equals(cur.ToString(), "GpuPreference=2;", StringComparison.OrdinalIgnoreCase))
                    {
                        key.SetValue(full, "GpuPreference=2;", Microsoft.Win32.RegistryValueKind.String);
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static int CopyDirectoryRecursive(string srcDir, string dstDir)
        {
            Directory.CreateDirectory(dstDir);
            int copied = 0;
            string[] files = Directory.GetFiles(srcDir);
            for (int i = 0; i < files.Length; i++)
            {
                File.Copy(files[i], Path.Combine(dstDir, Path.GetFileName(files[i])), true);
                copied++;
            }
            string[] dirs = Directory.GetDirectories(srcDir);
            for (int i = 0; i < dirs.Length; i++)
            {
                copied += CopyDirectoryRecursive(dirs[i], Path.Combine(dstDir, Path.GetFileName(dirs[i])));
            }
            return copied;
        }

        private void BackupSavesNow()
        {
            try
            {
                if (string.IsNullOrEmpty(_cfg.DataDir))
                {
                    _txtStatus.Text = "Pasta de Saves não configurada.";
                    return;
                }
                string savesDir = Path.Combine(_cfg.DataDir, "7952987A", "saves");
                if (!Directory.Exists(savesDir) || Directory.GetFiles(savesDir, "*", SearchOption.AllDirectories).Length == 0)
                {
                    _txtStatus.Text = "Nenhum save encontrado para backup.";
                    MessageBox.Show("Ainda não há arquivos de save em:\n" + savesDir, "Backup de Saves", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                string parentBase = Path.GetDirectoryName(Path.GetFullPath(_cfg.DataDir));
                if (string.IsNullOrEmpty(parentBase)) parentBase = _appDir;
                string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
                string dstDir = Path.Combine(parentBase, "saves-backup-" + stamp);
                int count = CopyDirectoryRecursive(savesDir, dstDir);
                _txtStatus.Text = string.Format("Backup salvo ({0} arquivos): saves-backup-{1}", count, stamp);
                AppendLogLine("[Speaks Devs] Backup de saves criado em: " + dstDir + " (" + count + " arquivos)");
                MessageBoxResult open = MessageBox.Show(
                    string.Format("Backup criado com sucesso ({0} arquivos)!\n\nLocal:\n{1}\n\nDeseja abrir a pasta do backup agora?", count, dstDir),
                    "Backup de Saves — Speaks Devs",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);
                if (open == MessageBoxResult.Yes)
                {
                    OpenFolder(dstDir);
                }
            }
            catch (Exception ex)
            {
                _txtStatus.Text = "Falha no backup de saves.";
                MessageBox.Show("Erro ao criar backup dos saves:\n" + ex.Message, "Backup de Saves", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private bool ApplyPcSettingsToXml(bool silent)
        {
            string xmlPath = GetSettingsXmlPath();
            bool createdFresh = false;
            if (!string.IsNullOrEmpty(xmlPath) && !File.Exists(xmlPath))
            {
                createdFresh = EnsureSettingsXmlExists(xmlPath);
            }
            if (string.IsNullOrEmpty(xmlPath) || !File.Exists(xmlPath))
            {
                if (_txtSettingsXmlStatus != null)
                {
                    _txtSettingsXmlStatus.Text = "Não foi possível preparar settings.xml na pasta de Saves.";
                    _txtSettingsXmlStatus.Foreground = BrushHex("#F59E0B");
                }
                return false;
            }
            try
            {
                string xml = File.ReadAllText(xmlPath, Encoding.UTF8);

                SetXmlScalar(ref xml, "anisotropicFiltering", _cfg.PcAniso.ToString(CultureInfo.InvariantCulture));
                string gammaVal = (_cfg.PcIndoorLightMode == 1) ? "20" : ((_cfg.PcIndoorLightMode == 2) ? "22" : "25");
                SetXmlScalar(ref xml, "gamma", gammaVal);
                bool hasBlurLeaveOut = !string.IsNullOrEmpty(_cfg.RtSkipFile) && File.Exists(_cfg.RtSkipFile);
                if (_cfg.PcCleanSharpness)
                {
                    // Engine v16: crisp RCAS/Sharpen + MipBias -0.55 paired with VICTORY_UPSCALE_RESET=1 (zero ghosting)
                    SetXmlScalar(ref xml, "fsrSharpen", "0.200000");
                    SetXmlScalar(ref xml, "sharpenEnabled", "true");
                    SetXmlScalar(ref xml, "sharpenIntensity", "0.350000");
                    // Keep motionBlur=true when speaks-opt-shaders.txt/blur.txt skips MotionBlur:* passes so VBD vectors stay intact
                    SetXmlScalar(ref xml, "motionBlur", hasBlurLeaveOut ? "true" : "false");
                    SetXmlScalar(ref xml, "manualMipBias", "-0.550000");
                }
                else
                {
                    SetXmlScalar(ref xml, "fsrSharpen", "0.250000");
                    SetXmlScalar(ref xml, "sharpenEnabled", "true");
                    SetXmlScalar(ref xml, "sharpenIntensity", "0.500000");
                    SetXmlScalar(ref xml, "motionBlur", "true");
                    SetXmlScalar(ref xml, "manualMipBias", "-0.750000");
                }

                if (_cfg.PcWorldQuality == 2)
                {
                    SetXmlScalar(ref xml, "lodScale", "0.750000");
                    SetXmlScalar(ref xml, "grassLod", "0.300000");
                    SetXmlScalar(ref xml, "decorationResolutionShift", "1");
                    SetXmlScalar(ref xml, "smallCullThreshold", "1.600000");
                    SetXmlScalar(ref xml, "vehicleLodBias", "0.200000");
                    SetXmlScalar(ref xml, "damageModelsEnabled", "false");
                    SetXmlScalar(ref xml, "ssroSampleCount", "1");
                }
                else if (_cfg.PcWorldQuality == 1)
                {
                    SetXmlScalar(ref xml, "lodScale", "0.420000");
                    SetXmlScalar(ref xml, "grassLod", "0.080000");
                    SetXmlScalar(ref xml, "decorationResolutionShift", "2");
                    SetXmlScalar(ref xml, "smallCullThreshold", "4.800000");
                    SetXmlScalar(ref xml, "vehicleLodBias", "0.550000");
                    SetXmlScalar(ref xml, "damageModelsEnabled", "false");
                    SetXmlScalar(ref xml, "ssroSampleCount", "1");
                }
                else
                {
                    // Verified v16 sweet spot (RENDER6): crisp textures/lighting + 7,940 avg draws (+26% walking FPS)
                    SetXmlScalar(ref xml, "lodScale", "0.480000");
                    SetXmlScalar(ref xml, "grassLod", "0.120000");
                    SetXmlScalar(ref xml, "decorationResolutionShift", "1");
                    SetXmlScalar(ref xml, "smallCullThreshold", "4.000000");
                    SetXmlScalar(ref xml, "vehicleLodBias", "0.480000");
                    SetXmlScalar(ref xml, "damageModelsEnabled", "false");
                    SetXmlScalar(ref xml, "ssroSampleCount", "1");
                }
                SetXmlScalar(ref xml, "maxTexUpgradesPerFrame", "96");
                SetXmlScalar(ref xml, "lensFlaresScreenResDivExponent", "3");
                SetXmlScalar(ref xml, "lowFrequencySoundUpdate", "true");

                SetXmlScalar(ref xml, "vrsEnabled", _cfg.PcVrsRdna2 ? "true" : "false");
                SetXmlScalar(ref xml, "asyncComputeEnabled", _cfg.PcAsyncCompute ? "true" : "false");
                SetXmlScalar(ref xml, "transferQueuesEnabled", _cfg.PcAsyncCompute ? "true" : "false");
                SetXmlScalar(ref xml, "rtDynamicShadows", _cfg.PcDisableHeavyRt ? "false" : "true");
                SetXmlScalar(ref xml, "rtLODLightShadows", "false");
                SetXmlScalar(ref xml, "shadowParticleShadows", _cfg.PcDisableHeavyRt ? "false" : "true");
                SetXmlScalar(ref xml, "shadowLongShadows", _cfg.PcDisableHeavyRt ? "false" : "true");
                SetXmlScalar(ref xml, "shadowAlphaTintedShadows", _cfg.PcDisableHeavyRt ? "false" : "true");
                SetXmlScalar(ref xml, "directionalScreenSpaceShadowQuality", _cfg.PcDisableHeavyRt ? "0.000000" : "1.000000");
                SetXmlScalar(ref xml, "worldHeightShadowQuality", _cfg.PcDisableHeavyRt ? "0.000000" : "1.000000");
                SetXmlScalar(ref xml, "treeTessellationEnabled", "false");
                SetXmlScalar(ref xml, "volumetricsRaymarchResolutionUnclamped", "false");
                SetXmlScalar(ref xml, "mapMSAA", "false");

                SetXmlScalar(ref xml, "waterReflectionSSR", _cfg.PcWaterSsr ? "true" : "false");
                SetXmlScalar(ref xml, "waterReflectionResX", _cfg.PcWaterSsr ? "512" : "128");
                SetXmlScalar(ref xml, "waterReflectionResY", _cfg.PcWaterSsr ? "256" : "64");

                int dw, dh;
                ParseDisplayMode(_cfg.PcDisplayMode, out dw, out dh);
                SetXmlResolution(ref xml, "uiResolution", dw, dh);
                SetXmlResolution(ref xml, "resolutionFullscreen", dw, dh);

                if (_cfg.PcLowLatency)
                {
                    SetXmlScalar(ref xml, "vSync", "0");
                    SetXmlScalar(ref xml, "tripleBuffered", "false");
                    SetXmlScalar(ref xml, "desiredFPS", "60");
                    SetXmlScalar(ref xml, "frameRateLimit", "60");
                    SetXmlScalar(ref xml, "uiOverlay", "false");
                }
                else
                {
                    SetXmlScalar(ref xml, "vSync", "2");
                    SetXmlScalar(ref xml, "desiredFPS", "30");
                    SetXmlScalar(ref xml, "frameRateLimit", "30");
                }

                File.WriteAllText(xmlPath, xml, new UTF8Encoding(false));
                if (_txtSettingsXmlStatus != null)
                {
                    _txtSettingsXmlStatus.Text = string.Format("✓ settings.xml PC {0} ({1:HH:mm:ss}): {2}×{3}, AF {4}x, VRS={5}, VSync {6}, Async={7}",
                        createdFresh ? "criado" : "atualizado", DateTime.Now, dw, dh, _cfg.PcAniso, _cfg.PcVrsRdna2 ? "On" : "Off", _cfg.PcLowLatency ? 0 : 2, _cfg.PcAsyncCompute ? "On" : "Off");
                    _txtSettingsXmlStatus.Foreground = BrushHex("#22C55E");
                }
                return true;
            }
            catch (Exception ex)
            {
                if (_txtSettingsXmlStatus != null)
                {
                    _txtSettingsXmlStatus.Text = "Falha ao atualizar settings.xml: " + ex.Message;
                    _txtSettingsXmlStatus.Foreground = BrushHex("#EF4444");
                }
                if (!silent)
                {
                    MessageBox.Show("Erro ao gravar settings.xml:\n" + ex.Message, "Adaptação PC", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                return false;
            }
        }

        private static string ParseSensOr(string s)
        {
            double v;
            if (!double.TryParse((s ?? "").Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                return "1.0";
            if (v < 0.2) v = 0.2;
            if (v > 3.0) v = 3.0;
            return v.ToString("0.0#", CultureInfo.InvariantCulture);
        }

        private TabItem BuildPlayTab()
        {
            TabItem tab = new TabItem { Header = "▶  Jogar" };
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 8, 4, 8) };
            StackPanel stack = new StackPanel();

            // CARD 1: GAME EXE
            StackPanel gameCardBody = new StackPanel();
            gameCardBody.Children.Add(MakeLabel("Executável do GTA 6 (game_scarlett_master.exe)"));
            DockPanel gameRow = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
            Button btnBrowseGame = CreateSecondaryButton("Procurar...");
            btnBrowseGame.Margin = new Thickness(8, 0, 0, 0);
            btnBrowseGame.Click += OnBrowseGameExe;
            DockPanel.SetDock(btnBrowseGame, Dock.Right);
            gameRow.Children.Add(btnBrowseGame);

            _txtGameExe = new TextBox();
            _txtGameExe.TextChanged += delegate { if (!_suppressEvents) { _cfg.GameExe = _txtGameExe.Text.Trim(); RefreshHealthBadges(); } };
            gameRow.Children.Add(_txtGameExe);
            gameCardBody.Children.Add(gameRow);
            stack.Children.Add(WrapCard("1. Localização do Jogo", gameCardBody));

            // CARD 2: PRESET
            StackPanel presetBody = new StackPanel();
            _cmbPreset = new ComboBox();
            for (int i = 0; i < Presets.Length; i++)
            {
                _cmbPreset.Items.Add(Presets[i].Name);
            }
            _cmbPreset.SelectionChanged += OnPresetChanged;
            presetBody.Children.Add(_cmbPreset);

            _txtPresetDesc = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Foreground = BrushHex("#8B949E"),
                FontSize = 12.5,
                Margin = new Thickness(2, 8, 2, 0)
            };
            presetBody.Children.Add(_txtPresetDesc);
            stack.Children.Add(WrapCard("2. Preset de Resolução & Qualidade", presetBody));

            // CARD 3: QUICK SETTINGS GRID
            Grid grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel colLeft = new StackPanel();
            colLeft.Children.Add(MakeLabel("Perfil do Console"));
            _cmbConsole = new ComboBox { Margin = new Thickness(0, 4, 0, 10) };
            _cmbConsole.Items.Add("Xbox Series S (Recomendado — menos VRAM/RAM)");
            _cmbConsole.Items.Add("Xbox Series X (Mais detalhes / exige mais VRAM)");
            colLeft.Children.Add(_cmbConsole);

            colLeft.Children.Add(MakeLabel("Limite Máximo de Textura (VRAM)"));
            _cmbTexMax = new ComboBox { Margin = new Thickness(0, 4, 0, 10) };
            _cmbTexMax.Items.Add("2048 px  (GPUs >=16 GB — Máxima qualidade)");
            _cmbTexMax.Items.Add("1536 px  (GPUs 12 GB — Alta definição)");
            _cmbTexMax.Items.Add("1024 px  (GPUs 6–8 GB — Recomendado estável)");
            _cmbTexMax.Items.Add("768 px   (GPUs 4 GB — Economia VRAM)");
            _cmbTexMax.Items.Add("512 px   (Ultra leve — <=4 GB VRAM)");
            colLeft.Children.Add(_cmbTexMax);

            colLeft.Children.Add(MakeLabel("Limite de FPS"));
            _cmbFpsMax = new ComboBox { Margin = new Thickness(0, 4, 0, 4) };
            _cmbFpsMax.Items.Add("60 FPS");
            _cmbFpsMax.Items.Add("30 FPS (Estável)");
            _cmbFpsMax.Items.Add("Sem limite");
            colLeft.Children.Add(_cmbFpsMax);

            Grid.SetColumn(colLeft, 0);
            grid.Children.Add(colLeft);

            StackPanel colRight = new StackPanel();
            colRight.Children.Add(MakeLabel("Cache de Streaming NVMe (estilo Warzone)"));
            _cmbStreamGb = new ComboBox { Margin = new Thickness(0, 4, 0, 10) };
            _cmbStreamGb.Items.Add("6 GiB  (Padrão v9)");
            _cmbStreamGb.Items.Add("4 GiB  (Compacto)");
            _cmbStreamGb.Items.Add("8 GiB  (Recomendado NVMe)");
            _cmbStreamGb.Items.Add("12 GiB (Mapa amplo)");
            _cmbStreamGb.Items.Add("16 GiB (Máximo)");
            _cmbStreamGb.Items.Add("Desligado");
            colRight.Children.Add(_cmbStreamGb);

            colRight.Children.Add(MakeLabel("Nível de Log no Console"));
            _cmbLogLevel = new ComboBox { Margin = new Thickness(0, 4, 0, 10) };
            _cmbLogLevel.Items.Add("warn  (Padrão — avisos e erros)");
            _cmbLogLevel.Items.Add("info  (Diagnóstico completo / telemetria)");
            _cmbLogLevel.Items.Add("error (Apenas erros críticos)");
            colRight.Children.Add(_cmbLogLevel);

            _chkPanel = MakeCheckBox("Mostrar contador de FPS / HUD na tela (F3 alterna no jogo • F1 abre menu interno)");
            _chkFrameGen = MakeCheckBox("FrameGen no emulador (NVIDIA RTX DLSS/FSR 3 — em AMD RX use AFMF 2 no Adrenalin)");
            _chkAntiStutter = MakeCheckBox("Anti-Stutter v16 (STAGING_OUTSIDE + REFRESH_LOCKLESS + LAND_THREADS=8 + SKIP_BINK)");
            _chkRxSafe = MakeCheckBox("Motor Turbo Seguro v16 (Anti-Fantasma FSR4 + 82 Shaders + SUBMIT_FRAMES=1 + WC_NO_BACK + HELD_LEVELS)");
            _chkNoWatchdog = MakeCheckBox("Pular Heat Haze / Decal Defrag pesados (economiza até 30 ms de GPU na RX 6600)");
            _chkAutoConsole = MakeCheckBox("Abrir aba de Console ao iniciar");
            _chkAutoAdaptPc = MakeCheckBox("Auto-adaptar ao PC automaticamente se o hardware/monitor mudar");

            colRight.Children.Add(_chkPanel);
            colRight.Children.Add(_chkFrameGen);
            colRight.Children.Add(_chkAntiStutter);
            colRight.Children.Add(_chkRxSafe);
            colRight.Children.Add(_chkNoWatchdog);
            colRight.Children.Add(_chkAutoConsole);
            colRight.Children.Add(_chkAutoAdaptPc);

            Grid.SetColumn(colRight, 2);
            grid.Children.Add(colRight);

            stack.Children.Add(WrapCard("3. Ajustes Rápidos", grid));

            sv.Content = stack;
            tab.Content = sv;
            return tab;
        }


        private TabItem BuildAdvancedTab()
        {
            TabItem tab = new TabItem { Header = "⚙  Pastas & Avançado" };
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 8, 4, 8) };
            StackPanel stack = new StackPanel();

            StackPanel pathsBody = new StackPanel();
            _txtEngineExe = AddPathPickerRow(pathsBody, "Emulador (engine\\victory.exe — Motor v19 100% PT-BR)", true, "Executável (*.exe)|*.exe");
            _txtRtSkip = AddPathPickerRow(pathsBody, "Lista de Exclusão de Shaders (engine\\speaks-opt-shaders.txt — 82 shaders seguros mantendo VBD)", true, "Texto (*.txt)|*.txt");
            _txtDataDir = AddPathPickerRow(pathsBody, "Pasta do Perfil / Saves (VICTORY_DATA_DIR)", false, null);
            _txtCacheDir = AddPathPickerRow(pathsBody, "Pasta do Cache de Shaders v13 (VICTORY_CACHE_DIR)", false, null);
            _txtStreamDir = AddPathPickerRow(pathsBody, "Pasta Auxiliar de Cache (opcional)", false, null);
            stack.Children.Add(WrapCard("Pastas & Binários (100% Portável)", pathsBody));

            // Tuning numbers
            Grid tuneGrid = new Grid();
            tuneGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tuneGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            tuneGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tuneGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            tuneGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel s1 = new StackPanel();
            s1.Children.Add(MakeLabel("Buffers GPU (MiB)"));
            _txtCardBufMb = new TextBox { Margin = new Thickness(0, 4, 0, 0) };
            s1.Children.Add(_txtCardBufMb);
            Grid.SetColumn(s1, 0);
            tuneGrid.Children.Add(s1);

            StackPanel s2 = new StackPanel();
            s2.Children.Add(MakeLabel("Margem Livre RAM (MiB)"));
            _txtPressFreeMb = new TextBox { Margin = new Thickness(0, 4, 0, 0) };
            s2.Children.Add(_txtPressFreeMb);
            Grid.SetColumn(s2, 2);
            tuneGrid.Children.Add(s2);

            StackPanel s3 = new StackPanel();
            s3.Children.Add(MakeLabel("Threads Wide (CPU)"));
            _txtWideThreads = new TextBox { Margin = new Thickness(0, 4, 0, 0) };
            s3.Children.Add(_txtWideThreads);
            Grid.SetColumn(s3, 4);
            tuneGrid.Children.Add(s3);

            StackPanel devBody = new StackPanel();
            devBody.Children.Add(tuneGrid);

            _chkCpuBufOffload = MakeCheckBox("[Debug] Forçar comparação de buffers na CPU (VICTORY_CARD_BUFFERS=0 — NÃO recomendado: cai para 2–4 FPS)");
            _chkCpuBufOffload.Margin = new Thickness(0, 8, 0, 2);
            devBody.Children.Add(_chkCpuBufOffload);

            devBody.Children.Add(MakeLabel("Argumentos extras passados ao jogo (após --)", 10));
            _txtExtraArgs = new TextBox { Margin = new Thickness(0, 4, 0, 0) };
            devBody.Children.Add(_txtExtraArgs);

            devBody.Children.Add(MakeLabel("Variáveis de ambiente extras (uma por linha: CHAVE=VALOR — sobrescrevem os padrões)", 12));
            _txtExtraEnv = new TextBox
            {
                Margin = new Thickness(0, 4, 0, 0),
                AcceptsReturn = true,
                Height = 96,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12
            };
            devBody.Children.Add(_txtExtraEnv);

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
            Button bSave = CreateSecondaryButton("Salvar Configuração");
            bSave.Click += delegate
            {
                PullConfigFromControls();
                SaveConfig();
                RefreshHealthBadges();
                _txtStatus.Text = "Configuração salva em launcher-config.json";
            };
            Button bReset = CreateSecondaryButton("Auto-Detectar & Restaurar Padrões PC");
            bReset.Margin = new Thickness(10, 0, 0, 0);
            bReset.Click += delegate
            {
                RunAutoAdaptForCurrentPc();
                _txtStatus.Text = "Configurações auto-adaptadas para este PC!";
            };
            btnRow.Children.Add(bSave);
            btnRow.Children.Add(bReset);
            devBody.Children.Add(btnRow);

            stack.Children.Add(WrapCard("Ajustes de Memória & Overrides para Devs", devBody));

            sv.Content = stack;
            tab.Content = sv;
            return tab;
        }


        private TabItem BuildConsoleTab()
        {
            TabItem tab = new TabItem { Header = "▤  Console & Logs" };
            DockPanel dock = new DockPanel { Margin = new Thickness(0, 8, 0, 0) };

            DockPanel bar = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            StackPanel leftBar = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            _cmbLogFilter = new ComboBox { Width = 190 };
            _cmbLogFilter.Items.Add("Mostrar Tudo");
            _cmbLogFilter.Items.Add("Apenas WARN / ERROR");
            _cmbLogFilter.SelectedIndex = 0;
            _cmbLogFilter.SelectionChanged += delegate { RebuildConsoleView(); };
            leftBar.Children.Add(_cmbLogFilter);

            _chkAutoScroll = new CheckBox { Content = "Auto-scroll", IsChecked = true, Margin = new Thickness(14, 0, 0, 0) };
            leftBar.Children.Add(_chkAutoScroll);

            _txtLogCount = new TextBlock
            {
                Text = "0 linhas",
                Foreground = BrushHex("#8B949E"),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(14, 0, 0, 0)
            };
            leftBar.Children.Add(_txtLogCount);

            DockPanel.SetDock(leftBar, Dock.Left);
            bar.Children.Add(leftBar);

            StackPanel rightBar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button bClear = CreateSecondaryButton("Limpar");
            bClear.Click += delegate
            {
                lock (_logLock) { _allLogLines.Clear(); _pendingLogLines.Clear(); }
                _txtConsole.Clear();
                _txtLogCount.Text = "0 linhas";
            };
            Button bCopy = CreateSecondaryButton("Copiar Log");
            bCopy.Margin = new Thickness(8, 0, 0, 0);
            bCopy.Click += delegate
            {
                try { Clipboard.SetText(_txtConsole.Text); _txtStatus.Text = "Log copiado para a area de transferencia"; } catch { }
            };
            Button bOpenFile = CreateSecondaryButton("Abrir Arquivo");
            bOpenFile.Margin = new Thickness(8, 0, 0, 0);
            bOpenFile.Click += delegate
            {
                if (!string.IsNullOrEmpty(_currentLogFile) && File.Exists(_currentLogFile))
                {
                    try { Process.Start("notepad.exe", "\"" + _currentLogFile + "\""); } catch { }
                }
                else
                {
                    OpenFolder(_logsDir);
                }
            };
            rightBar.Children.Add(bClear);
            rightBar.Children.Add(bCopy);
            rightBar.Children.Add(bOpenFile);
            bar.Children.Add(rightBar);

            DockPanel.SetDock(bar, Dock.Top);
            dock.Children.Add(bar);

            _txtConsole = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.NoWrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11.5,
                Background = BrushHex("#090C10"),
                Foreground = BrushHex("#D2DAE2"),
                BorderBrush = BrushHex("#262D3A"),
                Padding = new Thickness(10)
            };
            dock.Children.Add(_txtConsole);

            tab.Content = dock;
            return tab;
        }

        private TextBox AddPathPickerRow(StackPanel parent, string label, bool isFile, string filter)
        {
            parent.Children.Add(MakeLabel(label, parent.Children.Count > 0 ? 10 : 0));
            DockPanel row = new DockPanel { Margin = new Thickness(0, 4, 0, 0) };
            TextBox tb = new TextBox();
            Button btn = CreateSecondaryButton("Procurar...");
            btn.Margin = new Thickness(8, 0, 0, 0);
            btn.Click += delegate
            {
                if (isFile)
                {
                    WinForms.OpenFileDialog dlg = new WinForms.OpenFileDialog();
                    dlg.Filter = filter;
                    if (!string.IsNullOrEmpty(tb.Text) && Directory.Exists(Path.GetDirectoryName(tb.Text)))
                    {
                        dlg.InitialDirectory = Path.GetDirectoryName(tb.Text);
                    }
                    if (dlg.ShowDialog() == WinForms.DialogResult.OK)
                    {
                        tb.Text = dlg.FileName;
                        PullConfigFromControls();
                        RefreshHealthBadges();
                    }
                }
                else
                {
                    WinForms.FolderBrowserDialog dlg = new WinForms.FolderBrowserDialog();
                    if (!string.IsNullOrEmpty(tb.Text) && Directory.Exists(tb.Text))
                    {
                        dlg.SelectedPath = tb.Text;
                    }
                    if (dlg.ShowDialog() == WinForms.DialogResult.OK)
                    {
                        tb.Text = dlg.SelectedPath;
                        PullConfigFromControls();
                        RefreshHealthBadges();
                    }
                }
            };
            DockPanel.SetDock(btn, Dock.Right);
            row.Children.Add(btn);
            row.Children.Add(tb);
            parent.Children.Add(row);
            return tb;
        }

        private void OnBrowseGameExe(object sender, RoutedEventArgs e)
        {
            WinForms.OpenFileDialog dlg = new WinForms.OpenFileDialog();
            dlg.Title = "Selecione game_scarlett_master.exe (GTA 6)";
            dlg.Filter = "GTA 6 Executavel (game_scarlett_master.exe)|game_scarlett_master.exe|Executaveis (*.exe)|*.exe";
            if (!string.IsNullOrEmpty(_txtGameExe.Text))
            {
                try
                {
                    string dir = Path.GetDirectoryName(_txtGameExe.Text);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) dlg.InitialDirectory = dir;
                }
                catch { }
            }
            if (dlg.ShowDialog() == WinForms.DialogResult.OK)
            {
                _txtGameExe.Text = dlg.FileName;
                PullConfigFromControls();
                SaveConfig();
                RefreshHealthBadges();
            }
        }

        private void OnPresetChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = _cmbPreset.SelectedIndex;
            if (idx < 0 || idx >= Presets.Length) idx = 0;
            _txtPresetDesc.Text = Presets[idx].Description;
        }

        private void PopulateControlsFromConfig()
        {
            _suppressEvents = true;
            _txtGameExe.Text = _cfg.GameExe ?? "";
            _cmbPreset.SelectedIndex = (_cfg.PresetIndex >= 0 && _cfg.PresetIndex < Presets.Length) ? _cfg.PresetIndex : 0;
            _txtPresetDesc.Text = Presets[_cmbPreset.SelectedIndex].Description;

            _cmbConsole.SelectedIndex = string.Equals(_cfg.ConsoleProfile, "series-x", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

            if (_cfg.TextureMax <= 512) _cmbTexMax.SelectedIndex = 4;
            else if (_cfg.TextureMax <= 768) _cmbTexMax.SelectedIndex = 3;
            else if (_cfg.TextureMax <= 1024) _cmbTexMax.SelectedIndex = 2;
            else if (_cfg.TextureMax <= 1536) _cmbTexMax.SelectedIndex = 1;
            else _cmbTexMax.SelectedIndex = 0;

            if (_cfg.FpsMax == 30) _cmbFpsMax.SelectedIndex = 1;
            else if (_cfg.FpsMax <= 0) _cmbFpsMax.SelectedIndex = 2;
            else _cmbFpsMax.SelectedIndex = 0;

            switch (_cfg.StreamCacheGb)
            {
                case 4: _cmbStreamGb.SelectedIndex = 1; break;
                case 8: _cmbStreamGb.SelectedIndex = 2; break;
                case 12: _cmbStreamGb.SelectedIndex = 3; break;
                case 16: _cmbStreamGb.SelectedIndex = 4; break;
                case 0: _cmbStreamGb.SelectedIndex = 5; break;
                default: _cmbStreamGb.SelectedIndex = 0; break;
            }

            if (string.Equals(_cfg.LogLevel, "info", StringComparison.OrdinalIgnoreCase)) _cmbLogLevel.SelectedIndex = 1;
            else if (string.Equals(_cfg.LogLevel, "error", StringComparison.OrdinalIgnoreCase)) _cmbLogLevel.SelectedIndex = 2;
            else _cmbLogLevel.SelectedIndex = 0;

            _chkPanel.IsChecked = _cfg.ShowPanel;
            _chkFrameGen.IsChecked = _cfg.FrameGen;
            _chkAntiStutter.IsChecked = _cfg.AntiStutterExtra;
            _chkRxSafe.IsChecked = _cfg.Rx6600SafeMode;
            _chkNoWatchdog.IsChecked = _cfg.WatchdogBypass;
            _chkAutoConsole.IsChecked = _cfg.SwitchToConsoleOnLaunch;
            _chkAutoAdaptPc.IsChecked = _cfg.AutoAdaptPc;

            _chkPcCleanSharp.IsChecked = _cfg.PcCleanSharpness;
            if (_cfg.PcAniso <= 0) _cmbPcAniso.SelectedIndex = 3;
            else if (_cfg.PcAniso <= 4) _cmbPcAniso.SelectedIndex = 2;
            else if (_cfg.PcAniso <= 8) _cmbPcAniso.SelectedIndex = 1;
            else _cmbPcAniso.SelectedIndex = 0;
            _cmbPcWorld.SelectedIndex = Math.Max(0, Math.Min(2, _cfg.PcWorldQuality));
            _cmbPcIndoorLight.SelectedIndex = Math.Max(0, Math.Min(2, _cfg.PcIndoorLightMode));
            _chkPcAsyncCompute.IsChecked = _cfg.PcAsyncCompute;
            _chkPcDisableRt.IsChecked = _cfg.PcDisableHeavyRt;
            _chkPcWaterSsr.IsChecked = _cfg.PcWaterSsr;
            _chkPcVrs.IsChecked = _cfg.PcVrsRdna2;
            _chkPcBorderless.IsChecked = _cfg.PcBorderless;
            _chkPcBorderlessDpi.IsChecked = _cfg.PcBorderlessDpi;
            _cmbTexKeep.SelectedIndex = Math.Max(0, Math.Min(2, _cfg.TextureKeepMode));
            _chkTexFavorReused.IsChecked = _cfg.TextureFavorReused;
            _chkLevelsOnDemand.IsChecked = _cfg.LevelsOnDemand;

            int dispIdx = 0;
            string wantedDisp = string.IsNullOrEmpty(_cfg.PcDisplayMode) ? _hw.NativeMode : _cfg.PcDisplayMode;
            for (int di = 0; di < _displayModeChoices.Count; di++)
            {
                if (string.Equals(_displayModeChoices[di], wantedDisp, StringComparison.OrdinalIgnoreCase))
                {
                    dispIdx = di;
                    break;
                }
            }
            _cmbPcDisplayMode.SelectedIndex = dispIdx;

            _chkPcLowLatency.IsChecked = _cfg.PcLowLatency;
            _chkPcKeepSnapshots.IsChecked = _cfg.PcKeepSnapshots;
            _chkPcRamRelief.IsChecked = _cfg.PcRamRelief;
            _chkMouseLook.IsChecked = _cfg.MouseLook;
            _txtMouseSens.Text = string.IsNullOrEmpty(_cfg.MouseSens) ? "1.0" : _cfg.MouseSens;
            _cmbCpuProfile.SelectedIndex = Math.Max(0, Math.Min(2, _cfg.CpuThreadProfile));
            _chkCpuBufOffload.IsChecked = _cfg.CpuBufferOffload;
            _chkPcControlsRemap.IsChecked = _cfg.PcControlsRemap;

            _txtEngineExe.Text = _cfg.EngineExe ?? "";
            _txtRtSkip.Text = _cfg.RtSkipFile ?? "";
            _txtDataDir.Text = _cfg.DataDir ?? "";
            _txtCacheDir.Text = _cfg.CacheDir ?? "";
            _txtStreamDir.Text = _cfg.StreamCacheDir ?? "";
            _txtCardBufMb.Text = _cfg.CardBuffersMb.ToString(CultureInfo.InvariantCulture);
            _txtPressFreeMb.Text = _cfg.PressureFreeMb.ToString(CultureInfo.InvariantCulture);
            _txtWideThreads.Text = _cfg.WideThreads.ToString(CultureInfo.InvariantCulture);
            _txtExtraArgs.Text = _cfg.ExtraTitleArgs ?? "";
            _txtExtraEnv.Text = _cfg.ExtraEnvLines ?? "";
            _suppressEvents = false;
        }

        private void PullConfigFromControls()
        {
            _cfg.GameExe = _txtGameExe.Text.Trim();
            _cfg.PresetIndex = Math.Max(0, _cmbPreset.SelectedIndex);
            _cfg.ConsoleProfile = (_cmbConsole.SelectedIndex == 1) ? "series-x" : "series-s";

            int[] texValues = new int[] { 2048, 1536, 1024, 768, 512 };
            _cfg.TextureMax = texValues[Math.Max(0, Math.Min(4, _cmbTexMax.SelectedIndex))];

            int[] fpsValues = new int[] { 60, 30, 0 };
            _cfg.FpsMax = fpsValues[Math.Max(0, Math.Min(2, _cmbFpsMax.SelectedIndex))];

            int[] streamValues = new int[] { 6, 4, 8, 12, 16, 0 };
            _cfg.StreamCacheGb = streamValues[Math.Max(0, Math.Min(5, _cmbStreamGb.SelectedIndex))];

            string[] logValues = new string[] { "warn", "info", "error" };
            _cfg.LogLevel = logValues[Math.Max(0, Math.Min(2, _cmbLogLevel.SelectedIndex))];

            _cfg.ShowPanel = _chkPanel.IsChecked == true;
            _cfg.FrameGen = _chkFrameGen.IsChecked == true;
            _cfg.AntiStutterExtra = _chkAntiStutter.IsChecked == true;
            _cfg.Rx6600SafeMode = _chkRxSafe.IsChecked == true;
            _cfg.WatchdogBypass = _chkNoWatchdog.IsChecked == true;
            _cfg.SwitchToConsoleOnLaunch = _chkAutoConsole.IsChecked == true;
            _cfg.AutoAdaptPc = _chkAutoAdaptPc.IsChecked == true;

            _cfg.PcCleanSharpness = _chkPcCleanSharp.IsChecked == true;
            int[] anisoValues = new int[] { 16, 8, 4, 0 };
            _cfg.PcAniso = anisoValues[Math.Max(0, Math.Min(3, _cmbPcAniso.SelectedIndex))];
            _cfg.PcWorldQuality = Math.Max(0, Math.Min(2, _cmbPcWorld.SelectedIndex));
            _cfg.PcIndoorLightMode = Math.Max(0, Math.Min(2, _cmbPcIndoorLight.SelectedIndex));
            _cfg.PcAmbientEnhance = (_cfg.PcIndoorLightMode != 2);
            _cfg.PcAsyncCompute = _chkPcAsyncCompute.IsChecked == true;
            _cfg.PcDisableHeavyRt = _chkPcDisableRt.IsChecked == true;
            _cfg.PcWaterSsr = _chkPcWaterSsr.IsChecked == true;
            _cfg.PcVrsRdna2 = _chkPcVrs.IsChecked == true;
            _cfg.PcBorderless = _chkPcBorderless.IsChecked == true;
            _cfg.PcBorderlessDpi = _chkPcBorderlessDpi.IsChecked == true;
            _cfg.TextureKeepMode = Math.Max(0, Math.Min(2, _cmbTexKeep.SelectedIndex));
            _cfg.TextureFavorReused = _chkTexFavorReused.IsChecked == true;
            _cfg.LevelsOnDemand = _chkLevelsOnDemand.IsChecked == true;
            int dispSel = _cmbPcDisplayMode.SelectedIndex;
            _cfg.PcDisplayMode = (dispSel >= 0 && dispSel < _displayModeChoices.Count) ? _displayModeChoices[dispSel] : _hw.NativeMode;
            _cfg.PcLowLatency = _chkPcLowLatency.IsChecked == true;
            _cfg.PcKeepSnapshots = _chkPcKeepSnapshots.IsChecked == true;
            _cfg.PcRamRelief = _chkPcRamRelief.IsChecked == true;
            _cfg.MouseLook = _chkMouseLook.IsChecked == true;
            _cfg.MouseSens = ParseSensOr(_txtMouseSens.Text);
            _cfg.CpuThreadProfile = Math.Max(0, Math.Min(2, _cmbCpuProfile.SelectedIndex));
            _cfg.CpuBufferOffload = _chkCpuBufOffload.IsChecked == true;
            _cfg.PcControlsRemap = _chkPcControlsRemap.IsChecked == true;

            _cfg.EngineExe = _txtEngineExe.Text.Trim();
            _cfg.RtSkipFile = _txtRtSkip.Text.Trim();
            _cfg.DataDir = _txtDataDir.Text.Trim();
            _cfg.CacheDir = _txtCacheDir.Text.Trim();
            _cfg.StreamCacheDir = _txtStreamDir.Text.Trim();

            _cfg.CardBuffersMb = ParseIntOr(_txtCardBufMb.Text, 896, 256, 8192);
            _cfg.PressureFreeMb = ParseIntOr(_txtPressFreeMb.Text, 256, 128, 8192);
            _cfg.WideThreads = ParseIntOr(_txtWideThreads.Text, Math.Max(4, Math.Min(8, _hw.PhysicalCores)), 1, 24);
            _cfg.ExtraTitleArgs = _txtExtraArgs.Text.Trim();
            _cfg.ExtraEnvLines = _txtExtraEnv.Text;
        }

        public Dictionary<string, string> BuildEnvironment(out string arguments)
        {
            PresetInfo preset = Presets[Math.Max(0, Math.Min(Presets.Length - 1, _cfg.PresetIndex))];
            string gameDir = string.IsNullOrEmpty(_cfg.GameExe) ? "" : Path.GetDirectoryName(_cfg.GameExe);
            string engDir = string.IsNullOrEmpty(_cfg.EngineExe) ? Path.Combine(_appDir, "engine") : Path.GetDirectoryName(_cfg.EngineExe);

            Dictionary<string, string> env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            env["VICTORY_GAME_DIR"] = gameDir ?? "";
            env["VICTORY_DATA_DIR"] = _cfg.DataDir;
            env["VICTORY_CACHE_DIR"] = _cfg.CacheDir;

            // Optional FidelityFX (AMD FSR 3 FG for RTX 20/30) & Streamline (NVIDIA DLSS/FG) discovery
            string ffxDir = Path.Combine(engDir, "fidelityfx");
            if (Directory.Exists(ffxDir))
            {
                env["VICTORY_FIDELITYFX_DIR"] = ffxDir;
            }
            string slDir = "";
            string[] slCandidates = new string[]
            {
                Path.Combine(engDir, "streamline"),
                Path.Combine(engDir, "nvidia-sdk", "Streamline", "bin", "x64"),
                Path.Combine(_appDir, "streamline")
            };
            for (int i = 0; i < slCandidates.Length; i++)
            {
                if (File.Exists(Path.Combine(slCandidates[i], "sl.interposer.dll")))
                {
                    slDir = slCandidates[i];
                    break;
                }
            }
            bool hasNvidiaDlss = (_hw.GpuVendor == "NVIDIA" && !string.IsNullOrEmpty(slDir));

            // Write-sites list (prevents CPU read/write page stalls)
            string engWriteSites = Path.Combine(engDir, "victory-write-sites.txt");
            string appWriteSites = Path.Combine(_appDir, "victory-write-sites.txt");
            string writeSitesPath = File.Exists(engWriteSites)
                ? engWriteSites
                : (File.Exists(appWriteSites)
                    ? appWriteSites
                    : Path.Combine(string.IsNullOrEmpty(gameDir) ? _appDir : gameDir, "victory-write-sites.txt"));
            env["VICTORY_WRITE_SITES"] = writeSitesPath;

            // Blur leave-out file (skips 8 MotionBlur:* shaders while keeping motionBlur=true in settings.xml so VBD stays intact)
            if (_cfg.PcCleanSharpness && !string.IsNullOrEmpty(_cfg.RtSkipFile) && File.Exists(_cfg.RtSkipFile))
            {
                env["VICTORY_LEAVE_OUT_FILE"] = _cfg.RtSkipFile;
            }
            // Heat haze + decal defrag skip: saves 20-35 ms GPU on RX 6600 LE & removes smears
            if (_cfg.WatchdogBypass)
            {
                env["VICTORY_LEAVE_OUT"] = "02384a60fda6f2d0,731a39171b568298";
            }

            // Logging (error by default in gameplay to eliminate synchronous stderr formatting stalls)
            if (string.Equals(_cfg.LogLevel, "info", StringComparison.OrdinalIgnoreCase))
            {
                env["VICTORY_LOG"] = "victory_gpu::queue=info,victory_gpu::host=info,victory_gpu::pipeline=info,victory_gpu::device=info,victory_gpu::streamline=info,victory_loader::write_sites=info,victory=info";
            }
            else if (string.Equals(_cfg.LogLevel, "warn", StringComparison.OrdinalIgnoreCase))
            {
                env["VICTORY_LOG"] = "warn";
            }
            else
            {
                env["VICTORY_LOG"] = "error";
            }

            // Core Engine v16 Submission, Low-Delay & Ryzen Parallelism (verified +26% walking FPS, zero ghosting, zero crashes)
            int dynWide, dynDs, dynPipe;
            ComputeThreadCounts(_cfg.CpuThreadProfile, out dynWide, out dynDs, out dynPipe);
            int wideThreads = (_cfg.WideThreads > 0) ? _cfg.WideThreads : Math.Max(4, Math.Min(12, Math.Max(_hw.PhysicalCores, _hw.LogicalThreads - 4)));
            int landThreads = Math.Max(4, Math.Min(8, _hw.PhysicalCores));
            int dsWorkers = Math.Max(2, Math.Min(6, dynDs));

            env["VICTORY_THIN"] = "0";
            env["VICTORY_ASYNC_SUBMIT"] = "1";
            env["VICTORY_SUBMIT_FRAMES"] = _cfg.PcLowLatency ? "2" : "3";
            env["VICTORY_FRESH_OPEN"] = "0";
            env["VICTORY_D3D12_BACKGROUND"] = "0";
            env["VICTORY_TEARING"] = _cfg.PcLowLatency ? "1" : "0";
            env["VICTORY_RELAY"] = _cfg.PcKeepSnapshots ? "0" : "2";
            env["VICTORY_RELAY_COPY"] = _cfg.PcKeepSnapshots ? "0" : "1";
            env["VICTORY_JOIN_PARTS"] = "24";
            env["VICTORY_JOIN_COPIES"] = "1";
            env["VICTORY_WIDE_BACK"] = "1";
            env["VICTORY_WIDE_MERGE"] = "1";
            env["VICTORY_WIDE_REFRESH"] = "1";
            env["VICTORY_WIDE_THREADS"] = wideThreads.ToString(CultureInfo.InvariantCulture);
            env["VICTORY_WIDE_SPIN"] = "200";
            env["VICTORY_DSTORAGE_WORKERS"] = dsWorkers.ToString(CultureInfo.InvariantCulture);
            env["VICTORY_MAP_THREADS"] = "1";
            env["VICTORY_CARD_AWAKE"] = "0";
            env["VICTORY_LAND"] = "1";
            env["VICTORY_LAND_THREADS"] = landThreads.ToString(CultureInfo.InvariantCulture);
            env["VICTORY_LAND_SKIP"] = "1";
            env["VICTORY_STORE_BESIDE"] = "1";
            env["VICTORY_COPY_BESIDE"] = "1";
            env["VICTORY_FILL_TITLE"] = "1";
            env["VICTORY_INPLACE"] = _cfg.PcRamRelief ? "0" : "1";
            env["VICTORY_ADVISOR_FIRST"] = "0";

            // VRAM, BAR & CopyBack Acceleration (cuts CopyBack 37 ms -> 14 ms; prevents 16 GB RAM crash)
            env["VICTORY_WC_NO_BACK"] = "1";
            env["VICTORY_WC_NO_BACK_MIN_KB"] = "512";
            env["VICTORY_SOFT_VIEWS"] = "copies";
            env["VICTORY_REFRESH_LOCKLESS"] = "1";
            env["VICTORY_STAGING_OUTSIDE"] = "1";
            env["VICTORY_CARD_STEPS"] = _cfg.PcKeepSnapshots ? "0" : "1"; // 1 fixes green cars
            env["VICTORY_CARD_REHASH_RUNS"] = "1";
            if (_cfg.CpuBufferOffload)
            {
                env["VICTORY_CARD_BUFFERS"] = "0";
            }
            else
            {
                env["VICTORY_CARD_BUFFERS_MB"] = _cfg.CardBuffersMb.ToString(CultureInfo.InvariantCulture);
                env["VICTORY_CARD_BUFFERS_MIN_KB"] = "64";
            }
            env["VICTORY_CARD_ROOM_FOR_TARGETS_MB"] = (_hw.VramMb >= 10500) ? "1792" : "1280";
            env["VICTORY_CARD_ROOM_FOR_BUFFERS"] = "1";

            string barMb = (_hw.VramMb >= 11500) ? "3072" : ((_hw.VramMb >= 7500) ? "1536" : "1024");
            env["VICTORY_WINDOWS_BAR_MB"] = barMb;

            // Fix v18 (ZERO visual loss): strict WDDM-safe VRAM budget cap prevents 7.6/6.6 GB overflow,
            // shared RAM spill, SSD pagefile thrashing & 540 ms GPU stalls (1.4 FPS -> 8-10.5 FPS).
            // Never force SLOT_EVICT_PERCENT above TEXTURE_ROOM_PERCENT — victory.exe derives bands cleanly from VRAM_BUDGET_MB.
            int vramBudgetMb = (_hw.VramMb >= 15000) ? 0
                : ((_hw.VramMb >= 10500) ? 9216
                : ((_hw.VramMb >= 7000) ? 5888 : 4608));
            if (vramBudgetMb > 0)
            {
                env["VICTORY_VRAM_BUDGET_MB"] = vramBudgetMb.ToString(CultureInfo.InvariantCulture);
            }

            env["VICTORY_INDIRECT_WINDOW"] = "1";
            env["VICTORY_INDIRECT_BATCH"] = "2";
            env["VICTORY_INDIRECT_REST"] = "0";
            env["VICTORY_INDIRECT_CARD_BUDGET"] = "1";
            env["VICTORY_UPLOAD_AHEAD"] = "1";
            env["VICTORY_SHOW_AFTER"] = "1";

            // Texture Pool, Eviction & 16 GB RAM Safety (HELD_LEVELS=1 saves ~2.5-3 GB RAM & prevents 0xc0000005)
            // NOTE: RIPE_BLOCKS=0, NO GUARD_REST=15000, NO RECHECK_SOON=0, NO PORT_CONSTANTS=1 (prevents ghosting/corruption/stalls!)
            string roomPct = Math.Max(80, Math.Min(95, _cfg.TextureRoomPercent > 0 ? _cfg.TextureRoomPercent : 90)).ToString(CultureInfo.InvariantCulture);
            env["VICTORY_TEXTURE_POOL"] = "1";
            env["VICTORY_RIPE_BLOCKS"] = "0";
            env["VICTORY_TEXTURE_NO_WAIT"] = "1";
            env["VICTORY_TEXTURE_CATCHUP"] = "0";
            env["VICTORY_TEXTURE_STAGE_MS"] = "16";
            env["VICTORY_TEXTURE_ROOM_PERCENT"] = roomPct;
            env["VICTORY_HELD_LEVELS"] = _cfg.LevelsOnDemand ? "0" : "1";
            env["VICTORY_LEVELS_ON_DEMAND"] = _cfg.LevelsOnDemand ? "1" : "0";
            env["VICTORY_PRELUDE_UPLOADS"] = "1";
            env["VICTORY_SHOW_NEW_LATER"] = "1";
            env["VICTORY_POOL_SMALL"] = "1"; // Fix v19: packs ~22k small textures at 4 KiB -> frees ~700 MB VRAM (0% visual loss)
            env["VICTORY_TABLED_REREAD"] = "1";
            env["VICTORY_QUEUE_HOST_TEXTURES"] = "0";
            env["VICTORY_SLOT_EVICT"] = "1";
            env["VICTORY_ALLOCATOR_TRIM"] = "1";
            env["VICTORY_ALLOCATOR_TRIM_S"] = "20";
            env["VICTORY_BUDGET_PACK"] = "1";

            // Descriptor Heap Sync (lock-free & submit-time sync)
            env["VICTORY_HEAP_SYNC_FIRST"] = "1";
            env["VICTORY_SYNC_IN_PLACE"] = "1";
            env["VICTORY_SPANS_QUICK"] = "1";
            env["VICTORY_SYNC_FINE"] = "1";
            env["VICTORY_HEAP_SYNC_AT_SUBMIT"] = "1";

            // Visual Quality & Bug Fixes (Anti-Ghosting FSR4, NaN Clamp, Water Light, Specular Reflections, Purple Foliage Fix)
            env["VICTORY_PLANE_NOW"] = "1";
            env["VICTORY_EARLY_DEPTH"] = "1";
            env["VICTORY_COMPOSE_NAN"] = "1";
            if (!hasNvidiaDlss)
            {
                // AMD/Intel Shipping FSR4 lacks RDNA4 ACO disocclusion rejection -> reset temporal history per frame to eliminate 100% of character ghosting & checkerboard edges!
                env["VICTORY_UPSCALE_RESET"] = "1";
            }
            if (_cfg.PcIndoorLightMode == 0)
            {
                env["VICTORY_AMBIENT"] = "1.0";
                env["VICTORY_AMBIENT_AIR"] = "1.5";
            }
            else if (_cfg.PcIndoorLightMode == 2)
            {
                env["VICTORY_AMBIENT"] = "0.65";
                env["VICTORY_AMBIENT_AIR"] = "1.0";
            }
            else
            {
                env["VICTORY_AMBIENT"] = "0.95";
                env["VICTORY_AMBIENT_AIR"] = "1.25";
            }
            env["VICTORY_AMBIENT_SPECULAR"] = "1";
            env["VICTORY_WATER_LIGHT"] = "1";
            env["VICTORY_PROBE_RAYS"] = "1";
            env["VICTORY_WAVE_WIDE_ONLY"] = "ae0deeafe219c15c,57f1b81de55c2842,5e3dd99e0f067aee,407eca669212d400,a10179ab7eda0dc3";

            // Anti-stutter, Shader Book & Input Comfort
            env["VICTORY_PIPELINE_BOOK"] = "1";
            env["VICTORY_PIPELINE_WAIT_MS"] = _cfg.AntiStutterExtra ? "16" : "150";
            if (_cfg.AntiStutterExtra)
            {
                env["VICTORY_SKIP_BINK"] = "1";
            }
            env["VICTORY_IME_ENGLISH"] = "1";
            env["VICTORY_MOUSE_CAPTURE"] = _cfg.MouseLook ? "1" : "0";
            env["VICTORY_PANEL"] = _cfg.ShowPanel ? "1" : "0";
            env["VICTORY_FPS_LINE"] = _cfg.ShowPanel ? "1" : "0";

            int fpsCap = (_cfg.FpsMax > 0) ? _cfg.FpsMax : 1000;
            int intervalUs = (fpsCap >= 1000) ? 1000 : Math.Max(1000, (int)Math.Round(1000000.0 / fpsCap));
            env["VICTORY_FRAME_INTERVAL_US"] = intervalUs.ToString(CultureInfo.InvariantCulture);

            // F1 In-Game Menu & Upscaling / FrameGen Integration (AMD FSR 4 native + AFMF 2 vs NVIDIA DLSS/FG)
            string consoleProf = string.Equals(_cfg.ConsoleProfile, "series-x", StringComparison.OrdinalIgnoreCase) ? "series-x" : "series-s";
            env["VICTORY_MENU_CONSOLE"] = consoleProf;
            env["VICTORY_MENU_FPS"] = fpsCap.ToString(CultureInfo.InvariantCulture);
            env["VICTORY_MENU_FILE"] = Path.Combine(engDir, "victory-settings.txt");
            env["VICTORY_MENU_PLAY"] = EnsureF1RestartScript(engDir);
            env["VICTORY_MENU_ARGS"] = "";
            env["VICTORY_MENU_HIDDEN"] = "1";
            env["VICTORY_MENU_FG_TYPE"] = hasNvidiaDlss ? "auto" : "fsr";
            env["VICTORY_FULLSCREEN"] = _cfg.PcBorderless ? "1" : "0";

            if (hasNvidiaDlss)
            {
                string dlssMode = (preset.Sharpen == "dlaa" || preset.Sharpen == "quality" || preset.Sharpen == "balanced" || preset.Sharpen == "performance") ? preset.Sharpen : "quality";
                env["VICTORY_STREAMLINE_DIR"] = slDir;
                env["VICTORY_DLSS"] = "1";
                env["VICTORY_DLSS_MODE"] = dlssMode;
                env["VICTORY_MENU_DLSS"] = dlssMode;
                if (consoleProf == "series-x")
                {
                    env["VICTORY_MENU_RES"] = (preset.RenderScale == "1080to1440") ? "1080to1440" : "1440";
                    if (preset.RenderScale == "1080to1440") env["VICTORY_RENDER_1080P"] = "1";
                    else env["VICTORY_NATIVE_1440P"] = "1";
                }
                else
                {
                    env["VICTORY_MENU_S_RES"] = (preset.RenderScale == "540" || preset.RenderScale == "626" || preset.RenderScale == "1080") ? preset.RenderScale : "720";
                }
                if (_cfg.FrameGen)
                {
                    env["VICTORY_FRAMEGEN"] = "1";
                    env["VICTORY_FRAMEGEN_X"] = "2";
                    env["VICTORY_MENU_FRAMEGEN"] = "2";
                    env["VICTORY_TEXTURE_ROOM_PERCENT"] = "82";
                }
                else
                {
                    env["VICTORY_MENU_FRAMEGEN"] = "0";
                }
            }
            else
            {
                // AMD / Intel: native GTA VI FSR 4 (Series S 720p -> 1080p); for 2x FrameGen on RX 6000/7000 enable AFMF 2 in AMD Adrenalin
                env["VICTORY_MENU_DLSS"] = "off";
                env["VICTORY_MENU_FRAMEGEN"] = "0";
                env["VICTORY_MENU_S_RES"] = "720";
                if (consoleProf == "series-x")
                {
                    env["VICTORY_MENU_RES"] = "1080to1440";
                    env["VICTORY_RENDER_1080P"] = "1";
                }
            }

            // Apply overrides saved by the in-game F1 Menu (or our Menu F1 PT-BR tab) in engine\victory-settings.txt
            // Fix v17: when the user edits main-tab settings (launcher-config.json newer than victory-settings.txt),
            // do NOT let stale victory-settings.txt silently revert main-tab toggles (panel, fullscreen, lighting, low-delay, console, fps).
            string f1FilePath = GetVictorySettingsPath();
            bool f1NewerThanLauncher = true;
            try
            {
                if (File.Exists(f1FilePath) && File.Exists(_configPath))
                {
                    DateTime f1Time = File.GetLastWriteTimeUtc(f1FilePath);
                    DateTime cfgTime = File.GetLastWriteTimeUtc(_configPath);
                    f1NewerThanLauncher = (f1Time >= cfgTime.AddSeconds(-2));
                }
            }
            catch { }
            Dictionary<string, string> f1Overrides = ReadVictorySettingsFile();
            HashSet<string> bannedF1Keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "VICTORY_BVH_BUILDER", "VICTORY_PORT_CONSTANTS", "VICTORY_GUARD_REST",
                "VICTORY_RECHECK_SOON", "VICTORY_WAIT_RESIDENT", "VICTORY_GPU_TIMING"
            };
            HashSet<string> mainTabManagedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "VICTORY_MENU_FPS", "VICTORY_MENU_CONSOLE", "VICTORY_FULLSCREEN",
                "VICTORY_PANEL", "VICTORY_FPS_LINE", "VICTORY_MOUSE_CAPTURE",
                "VICTORY_AMBIENT", "VICTORY_AMBIENT_AIR", "VICTORY_SUBMIT_FRAMES", "VICTORY_LEAVE_OUT"
            };
            foreach (KeyValuePair<string, string> kv in f1Overrides)
            {
                string fk = kv.Key;
                string fv = kv.Value;
                if (bannedF1Keys.Contains(fk)) continue;
                if (!f1NewerThanLauncher && mainTabManagedKeys.Contains(fk)) continue;
                if (string.Equals(fk, "VICTORY_MENU_CONSOLE", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.Equals(fv, "series-x", StringComparison.OrdinalIgnoreCase) || string.Equals(fv, "series-s", StringComparison.OrdinalIgnoreCase))
                    {
                        consoleProf = fv.ToLowerInvariant();
                        env["VICTORY_MENU_CONSOLE"] = consoleProf;
                    }
                    continue;
                }
                if (string.Equals(fk, "VICTORY_MENU_FPS", StringComparison.OrdinalIgnoreCase))
                {
                    int f1Fps;
                    if (int.TryParse(fv, out f1Fps) && f1Fps >= 15 && f1Fps <= 1000)
                    {
                        env["VICTORY_MENU_FPS"] = f1Fps.ToString(CultureInfo.InvariantCulture);
                        int f1Us = (f1Fps >= 1000) ? 1000 : Math.Max(1000, (int)Math.Round(1000000.0 / f1Fps));
                        env["VICTORY_FRAME_INTERVAL_US"] = f1Us.ToString(CultureInfo.InvariantCulture);
                    }
                    continue;
                }
                if (string.Equals(fk, "VICTORY_MENU_S_RES", StringComparison.OrdinalIgnoreCase))
                {
                    // On AMD/Intel without NVIDIA DLSS, Series S FSR 4 requires fixed 1280x720 (prevents Shipping FSR4 crash)
                    if (hasNvidiaDlss && (fv == "1080" || fv == "720" || fv == "626" || fv == "540"))
                    {
                        env["VICTORY_MENU_S_RES"] = fv;
                        env["VICTORY_DLSS_MODE"] = (fv == "1080") ? "dlaa" : ((fv == "626") ? "balanced" : ((fv == "540") ? "performance" : "quality"));
                    }
                    else
                    {
                        env["VICTORY_MENU_S_RES"] = "720";
                    }
                    continue;
                }
                if (string.Equals(fk, "VICTORY_MENU_RES", StringComparison.OrdinalIgnoreCase))
                {
                    if (consoleProf == "series-x" && (fv == "1440" || fv == "1080to1440" || fv == "4k"))
                    {
                        env["VICTORY_MENU_RES"] = fv;
                        env.Remove("VICTORY_NATIVE_1440P");
                        env.Remove("VICTORY_RENDER_1080P");
                        if (fv == "1440") env["VICTORY_NATIVE_1440P"] = "1";
                        else if (fv == "1080to1440") env["VICTORY_RENDER_1080P"] = "1";
                    }
                    continue;
                }
                if (string.Equals(fk, "VICTORY_MENU_DLSS", StringComparison.OrdinalIgnoreCase))
                {
                    if (hasNvidiaDlss)
                    {
                        env["VICTORY_MENU_DLSS"] = fv;
                        if (fv == "off") { env.Remove("VICTORY_DLSS"); env.Remove("VICTORY_DLSS_MODE"); }
                        else { env["VICTORY_DLSS"] = "1"; env["VICTORY_DLSS_MODE"] = fv; }
                    }
                    continue;
                }
                if (string.Equals(fk, "VICTORY_MENU_FRAMEGEN", StringComparison.OrdinalIgnoreCase))
                {
                    int fgx;
                    if (hasNvidiaDlss && int.TryParse(fv, out fgx) && fgx >= 0 && fgx <= 6)
                    {
                        env["VICTORY_MENU_FRAMEGEN"] = fgx.ToString(CultureInfo.InvariantCulture);
                        if (fgx >= 2) { env["VICTORY_FRAMEGEN"] = "1"; env["VICTORY_FRAMEGEN_X"] = fgx.ToString(CultureInfo.InvariantCulture); }
                        else { env.Remove("VICTORY_FRAMEGEN"); env.Remove("VICTORY_FRAMEGEN_X"); }
                    }
                    continue;
                }
                if (string.Equals(fk, "VICTORY_VRAM_BUDGET_MB", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrEmpty(fv) || string.Equals(fv, "off", StringComparison.OrdinalIgnoreCase) || fv == "0")
                    {
                        env.Remove("VICTORY_VRAM_BUDGET_MB");
                    }
                    else if (!string.Equals(fv, "auto", StringComparison.OrdinalIgnoreCase))
                    {
                        int vmb;
                        if (int.TryParse(fv, out vmb) && vmb >= 3072 && vmb <= 32768)
                        {
                            env["VICTORY_VRAM_BUDGET_MB"] = vmb.ToString(CultureInfo.InvariantCulture);
                        }
                    }
                    continue;
                }
                if (string.IsNullOrEmpty(fv)) env.Remove(fk);
                else env[fk] = fv;
            }

            // Custom dev overrides (KEY=VALUE; empty value removes key)
            if (!string.IsNullOrEmpty(_cfg.ExtraEnvLines))
            {
                string[] lines = _cfg.ExtraEnvLines.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                    int eq = line.IndexOf('=');
                    if (eq > 0)
                    {
                        string k = line.Substring(0, eq).Trim();
                        string v = line.Substring(eq + 1).Trim();
                        if (k.Length > 0)
                        {
                            if (v.Length == 0) env.Remove(k);
                            else env[k] = v;
                        }
                    }
                }
            }

            StringBuilder args = new StringBuilder();
            args.AppendFormat("run \"{0}\" --execute --console {1}", _cfg.GameExe, consoleProf);
            if (!string.IsNullOrEmpty(_cfg.ExtraTitleArgs))
            {
                args.Append(" -- ");
                args.Append(_cfg.ExtraTitleArgs);
            }
            arguments = args.ToString();
            return env;
        }

        private void OnPreloadShadersClick(object sender, RoutedEventArgs e)
        {
            if (_gameProc != null && !_gameProc.HasExited)
            {
                MessageBox.Show("Encerre o processo atual antes de iniciar o Preload de Shaders.", "Preload Shaders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            PullConfigFromControls();
            SaveConfig();
            ApplyPcSettingsToXml(true);

            if (string.IsNullOrEmpty(_cfg.EngineExe) || !File.Exists(_cfg.EngineExe))
            {
                MessageBox.Show("Emulador victory.exe não encontrado em:\n" + _cfg.EngineExe, "Preload Shaders", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(_cfg.GameExe) || !File.Exists(_cfg.GameExe))
            {
                MessageBox.Show("Selecione o executável game_scarlett_master.exe antes de rodar o Preload.", "Preload Shaders", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string gameDir = Path.GetDirectoryName(_cfg.GameExe);
            string unusedArgs;
            Dictionary<string, string> env = BuildEnvironment(out unusedArgs);
            env["VICTORY_LOG"] = "info";

            try
            {
                Directory.CreateDirectory(_cfg.CacheDir);
                Directory.CreateDirectory(_logsDir);
                _currentLogFile = Path.Combine(_logsDir, "preload-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
                _logWriter = new StreamWriter(_currentLogFile, false, new UTF8Encoding(false));
                _logWriter.AutoFlush = true;

                lock (_logLock) { _allLogLines.Clear(); _pendingLogLines.Clear(); }
                _txtConsole.Clear();
                AppendLogLine("======================================================================");
                AppendLogLine("[Speaks Devs] Preload de Shaders & Pipelines v19 (victory.exe preload)");
                AppendLogLine("[Speaks Devs] Pasta do jogo : " + gameDir);
                AppendLogLine("[Speaks Devs] Cache destino : " + _cfg.CacheDir);
                AppendLogLine("[Speaks Devs] Pode parar a qualquer momento; o progresso fica salvo e continua da próxima vez.");
                AppendLogLine("======================================================================");

                int preloadJobs = Math.Max(4, Math.Min(12, Math.Max(_hw.PhysicalCores, _hw.LogicalThreads - 4)));
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = _cfg.EngineExe;
                psi.Arguments = string.Format(CultureInfo.InvariantCulture, "preload --jobs {0} \"{1}\"", preloadJobs, gameDir);
                psi.WorkingDirectory = Path.GetDirectoryName(_cfg.EngineExe);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;
                foreach (KeyValuePair<string, string> kv in env) psi.EnvironmentVariables[kv.Key] = kv.Value;

                _gameProc = new Process();
                _gameProc.StartInfo = psi;
                _gameProc.EnableRaisingEvents = true;
                _gameProc.OutputDataReceived += OnProcessOutput;
                _gameProc.ErrorDataReceived += OnProcessOutput;
                _gameProc.Exited += OnProcessExited;
                _gameProc.Start();
                try { _gameProc.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
                _launchTime = DateTime.Now;
                _gameProc.BeginOutputReadLine();
                _gameProc.BeginErrorReadLine();

                SetRunningUiState(true);
                _tabs.SelectedIndex = 3;
                _txtStatus.Text = "Pré-compilando shaders e PSOs (v19)...";
            }
            catch (Exception ex)
            {
                CloseLogWriter();
                _gameProc = null;
                SetRunningUiState(false);
                MessageBox.Show("Falha ao iniciar o Preload de Shaders:\n" + ex.Message, "Preload Shaders", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnLaunchOrStopClick(object sender, RoutedEventArgs e)
        {
            if (_gameProc != null && !_gameProc.HasExited)
            {
                MessageBoxResult res = MessageBox.Show(
                    "Deseja encerrar o processo do GTA 6 (victory.exe) agora?",
                    "Encerrar Jogo",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    StopGameProcess();
                }
                return;
            }

            PullConfigFromControls();
            SaveConfig();
            RefreshHealthBadges();

            // Validate files
            if (string.IsNullOrEmpty(_cfg.EngineExe) || !File.Exists(_cfg.EngineExe))
            {
                MessageBox.Show(
                    "Nao foi encontrado o emulador victory.exe em:\n" + _cfg.EngineExe +
                    "\n\nVerifique a pasta 'engine' ou ajuste o caminho na aba Pastas & Avancado.",
                    "Emulador nao encontrado", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(_cfg.GameExe) || !File.Exists(_cfg.GameExe))
            {
                MessageBox.Show(
                    "Selecione o arquivo game_scarlett_master.exe do GTA 6 antes de iniciar.",
                    "Executavel do jogo nao encontrado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Guard against running two instances on the GPU
            Process[] existing = Process.GetProcessesByName("victory");
            if (existing != null && existing.Length > 0)
            {
                MessageBox.Show(
                    string.Format("Ja existe uma instancia do victory.exe em execucao (PID {0}).\nFeche-a antes de abrir outra para evitar estouro de VRAM.", existing[0].Id),
                    "Instancia ja aberta", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Guard against .victory-root ancestor (victory.exe refuses game-derived data inside it)
            if (LauncherConfig.HasVictoryRootAncestor(_cfg.DataDir)
                || LauncherConfig.HasVictoryRootAncestor(_cfg.CacheDir)
                || LauncherConfig.HasVictoryRootAncestor(_cfg.StreamCacheDir))
            {
                string safeBase = Directory.Exists(@"C:\GTA6-game")
                    ? @"C:\GTA6-game"
                    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SpeaksDevs-VIctory", "data");
                if (LauncherConfig.HasVictoryRootAncestor(_cfg.DataDir)) _cfg.DataDir = Path.Combine(safeBase, "victory-data");
                if (LauncherConfig.HasVictoryRootAncestor(_cfg.CacheDir)) _cfg.CacheDir = Path.Combine(safeBase, "victory-cache-v13");
                if (LauncherConfig.HasVictoryRootAncestor(_cfg.StreamCacheDir)) _cfg.StreamCacheDir = Path.Combine(safeBase, "victory-stream-cache");
                PopulateControlsFromConfig();
                SaveConfig();
            }

            try
            {
                if (!string.IsNullOrEmpty(_cfg.DataDir)) Directory.CreateDirectory(_cfg.DataDir);
                if (!string.IsNullOrEmpty(_cfg.CacheDir)) Directory.CreateDirectory(_cfg.CacheDir);
                Directory.CreateDirectory(_logsDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao preparar pastas de perfil/cache:\n" + ex.Message, "Erro de Pasta", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            bool highPerfGpuSet = EnsureWindowsHighPerfGpu(_cfg.EngineExe);

            string arguments;
            Dictionary<string, string> env = BuildEnvironment(out arguments);

            try
            {
                _currentLogFile = Path.Combine(_logsDir, "session-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
                _logWriter = new StreamWriter(_currentLogFile, false, new UTF8Encoding(false));
                _logWriter.AutoFlush = true;

                lock (_logLock)
                {
                    _allLogLines.Clear();
                    _pendingLogLines.Clear();
                }
                _txtConsole.Clear();

                AppendLogLine("======================================================================");
                AppendLogLine(string.Format("[Speaks Devs] Iniciando Speaks Devs Build v19 (POOL_SMALL + 0 MB CPU Snap + Pipeline 2x + Preload PSOs) em {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
                AppendLogLine("[Speaks Devs] Engine : " + _cfg.EngineExe + (highPerfGpuSet ? "  (Windows GPU Alto Desempenho: OK)" : ""));
                AppendLogLine("[Speaks Devs] Args   : " + arguments);
                AppendLogLine("[Speaks Devs] Atalhos: F1 = Menu interno do motor  •  F3 = Painel FPS/tempos  •  F8 = Pausar remapeamento PC");
                if (_hw.GpuVendor == "AMD")
                {
                    AppendLogLine("[Speaks Devs] Dica AMD RX: Ative AFMF 2 (AMD Fluid Motion Frames 2) no AMD Software: Adrenalin para dobrar os quadros (2x) sem custo de CPU!");
                }
                AppendLogLine("[Speaks Devs] Log    : " + _currentLogFile);
                AppendLogLine("======================================================================");

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = _cfg.EngineExe;
                psi.Arguments = arguments;
                psi.WorkingDirectory = Path.GetDirectoryName(_cfg.EngineExe);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;

                foreach (KeyValuePair<string, string> kv in env)
                {
                    psi.EnvironmentVariables[kv.Key] = kv.Value;
                }

                _gameProc = new Process();
                _gameProc.StartInfo = psi;
                _gameProc.EnableRaisingEvents = true;
                _gameProc.OutputDataReceived += OnProcessOutput;
                _gameProc.ErrorDataReceived += OnProcessOutput;
                _gameProc.Exited += OnProcessExited;

                _gameProc.Start();
                try { _gameProc.PriorityClass = ProcessPriorityClass.AboveNormal; } catch { }
                _launchTime = DateTime.Now;
                _gameProc.BeginOutputReadLine();
                _gameProc.BeginErrorReadLine();
                if (_cfg.PcControlsRemap)
                {
                    _keyMapper.Start(_gameProc.Id);
                    AppendLogLine(string.Format("[Speaks Devs] Tradução de controles GTA PC ativada ({0} atalhos, polling 1 ms, F8=pausar/retomar).", PcKeyMapper.BindCount));
                }

                SetRunningUiState(true);
                if (_cfg.SwitchToConsoleOnLaunch)
                {
                    _tabs.SelectedIndex = 3;
                }
            }
            catch (Exception ex)
            {
                _keyMapper.Stop();
                CloseLogWriter();
                _gameProc = null;
                SetRunningUiState(false);
                MessageBox.Show("Falha ao iniciar o jogo:\n" + ex.Message, "Erro ao Iniciar", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnProcessOutput(object sender, DataReceivedEventArgs e)
        {
            if (e.Data == null) return;
            string clean = AnsiRegex.Replace(e.Data, "");
            AppendLogLine(clean);
        }

        private void OnProcessExited(object sender, EventArgs e)
        {
            _keyMapper.Stop();
            int code = -1;
            try { if (_gameProc != null) code = _gameProc.ExitCode; } catch { }
            AppendLogLine(string.Format("[Launcher] Processo encerrado com codigo {0} em {1:HH:mm:ss}.", code, DateTime.Now));
            CloseLogWriter();
            Dispatcher.BeginInvoke(new Action(delegate
            {
                SetRunningUiState(false);
                _txtStatus.Text = string.Format("Jogo encerrado (exit code {0})", code);
                if (code != 0)
                {
                    _tabs.SelectedIndex = 3;
                }
                RefreshHealthBadges();
            }));
        }

        private void StopGameProcess()
        {
            _keyMapper.Stop();
            try
            {
                if (_gameProc != null && !_gameProc.HasExited)
                {
                    _gameProc.Kill();
                }
            }
            catch { }
        }

        private void AppendLogLine(string line)
        {
            lock (_logLock)
            {
                if (_logWriter != null)
                {
                    try { _logWriter.WriteLine(line); } catch { }
                }
                _allLogLines.Add(line);
                if (_allLogLines.Count > 2500)
                {
                    _allLogLines.RemoveRange(0, _allLogLines.Count - 2000);
                }
                _pendingLogLines.Enqueue(line);
            }
        }

        private void CloseLogWriter()
        {
            lock (_logLock)
            {
                if (_logWriter != null)
                {
                    try { _logWriter.Flush(); _logWriter.Dispose(); } catch { }
                    _logWriter = null;
                }
            }
        }

        private void OnUiTick(object sender, EventArgs e)
        {
            // Flush batched console lines
            List<string> batch = null;
            int totalCount = 0;
            lock (_logLock)
            {
                totalCount = _allLogLines.Count;
                if (_pendingLogLines.Count > 0)
                {
                    batch = new List<string>(_pendingLogLines.Count);
                    while (_pendingLogLines.Count > 0)
                    {
                        batch.Add(_pendingLogLines.Dequeue());
                    }
                }
            }

            if (batch != null)
            {
                bool warnOnly = (_cmbLogFilter.SelectedIndex == 1);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < batch.Count; i++)
                {
                    string l = batch[i];
                    if (!warnOnly || IsWarnOrError(l))
                    {
                        sb.AppendLine(l);
                    }
                }
                if (sb.Length > 0)
                {
                    if (_txtConsole.Text.Length > 260000)
                    {
                        RebuildConsoleView();
                    }
                    else
                    {
                        _txtConsole.AppendText(sb.ToString());
                    }
                    if (_chkAutoScroll.IsChecked == true)
                    {
                        _txtConsole.ScrollToEnd();
                    }
                }
                _txtLogCount.Text = string.Format("{0} linhas", totalCount);
            }

            // Live elapsed runtime display
            if (_gameProc != null && !_gameProc.HasExited)
            {
                TimeSpan elapsed = DateTime.Now - _launchTime;
                _txtStatus.Text = string.Format("Em execução • PID {0} • {1:00}:{2:00}:{3:00}",
                    _gameProc.Id, (int)elapsed.TotalHours, elapsed.Minutes, elapsed.Seconds);
            }
        }

        private void RebuildConsoleView()
        {
            bool warnOnly = (_cmbLogFilter.SelectedIndex == 1);
            StringBuilder sb = new StringBuilder();
            int total = 0;
            lock (_logLock)
            {
                total = _allLogLines.Count;
                for (int i = 0; i < _allLogLines.Count; i++)
                {
                    string l = _allLogLines[i];
                    if (!warnOnly || IsWarnOrError(l))
                    {
                        sb.AppendLine(l);
                    }
                }
            }
            _txtConsole.Text = sb.ToString();
            _txtLogCount.Text = string.Format("{0} linhas", total);
            if (_chkAutoScroll.IsChecked == true)
            {
                _txtConsole.ScrollToEnd();
            }
        }

        private static bool IsWarnOrError(string line)
        {
            return line.IndexOf(" WARN", StringComparison.OrdinalIgnoreCase) >= 0
                || line.IndexOf(" ERROR", StringComparison.OrdinalIgnoreCase) >= 0
                || line.IndexOf("[Launcher]", StringComparison.OrdinalIgnoreCase) >= 0
                || line.IndexOf("[Speaks Devs]", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void SetRunningUiState(bool running)
        {
            if (running)
            {
                _btnLaunch.Content = "■   ENCERRAR JOGO";
                _btnLaunch.Background = BrushHex("#DC2626");
            }
            else
            {
                _btnLaunch.Content = "▶   INICIAR GTA 6";
                _btnLaunch.Background = MakeAccentBrush();
            }
        }

        private void OnCopyCmdClick(object sender, RoutedEventArgs e)
        {
            PullConfigFromControls();
            SaveConfig();
            string args;
            Dictionary<string, string> env = BuildEnvironment(out args);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("@echo off");
            sb.AppendLine("setlocal");
            string engDir = string.IsNullOrEmpty(_cfg.EngineExe) ? "" : Path.GetDirectoryName(_cfg.EngineExe);
            if (!string.IsNullOrEmpty(engDir))
            {
                sb.AppendFormat("cd /d \"{0}\"", engDir);
                sb.AppendLine();
            }
            foreach (KeyValuePair<string, string> kv in env)
            {
                sb.AppendFormat("set \"{0}={1}\"", kv.Key, kv.Value);
                sb.AppendLine();
            }
            sb.AppendFormat("\"{0}\" {1}", _cfg.EngineExe, args);
            sb.AppendLine();
            try
            {
                Clipboard.SetText(sb.ToString());
                _txtStatus.Text = "Script .cmd copiado para a área de transferência!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível copiar:\n" + ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshHealthBadges()
        {
            _hw = HardwareProbe.Detect(true);
            Title = "Speaks Devs  •  GTA VI PC (" + _hw.ShortLabel + ")";
            if (_txtHeaderSub != null)
                _txtHeaderSub.Text = "Build v19  •  POOL_SMALL + 0 MB CPU Snap + Pipeline 2x + Preload PSOs  •  " + _hw.FullSummary;
            if (_txtPcHwSummary != null)
                _txtPcHwSummary.Text = "Hardware detectado: " + _hw.FullSummary;

            bool engineOk = !string.IsNullOrEmpty(_cfg.EngineExe) && File.Exists(_cfg.EngineExe);
            bool blurOk = !string.IsNullOrEmpty(_cfg.RtSkipFile) && File.Exists(_cfg.RtSkipFile);
            if (engineOk && blurOk)
                SetBadge(_badgeEngine, _txtBadgeEngine, "● Engine v19 PT-BR: OK", "#122B1E", "#22C55E");
            else if (engineOk)
                SetBadge(_badgeEngine, _txtBadgeEngine, "● Engine v19 (sem opt-shaders)", "#2E2411", "#F59E0B");
            else
                SetBadge(_badgeEngine, _txtBadgeEngine, "● Engine v19: Ausente", "#2E1518", "#EF4444");

            bool gameOk = !string.IsNullOrEmpty(_cfg.GameExe) && File.Exists(_cfg.GameExe);
            if (gameOk)
                SetBadge(_badgeGame, _txtBadgeGame, "● GTA 6: Encontrado", "#122B1E", "#22C55E");
            else
                SetBadge(_badgeGame, _txtBadgeGame, "● GTA 6: Selecione o .exe", "#2E2411", "#F59E0B");

            string gpuTxt = string.Format(CultureInfo.InvariantCulture, "● GPU: {0} ({1:F1} GB) • {2}",
                _hw.ShortGpu, _hw.VramMb / 1024.0, _hw.NativeMode.Replace("x", "×"));
            if (_hw.VramMb >= 6000) SetBadge(_badgeGpu, _txtBadgeGpu, gpuTxt, "#122B1E", "#22C55E");
            else SetBadge(_badgeGpu, _txtBadgeGpu, gpuTxt, "#2E2411", "#F59E0B");

            double freeGb, totalGb;
            if (NativeMemory.GetMemoryGb(out freeGb, out totalGb))
            {
                string ramTxt = string.Format(CultureInfo.InvariantCulture, "● RAM livre: {0:F1} / {1:F1} GB", freeGb, totalGb);
                if (freeGb >= 4.0) SetBadge(_badgeRam, _txtBadgeRam, ramTxt, "#142235", "#60A5FA");
                else SetBadge(_badgeRam, _txtBadgeRam, ramTxt, "#2E2411", "#F59E0B");
            }

            try
            {
                string probe = !string.IsNullOrEmpty(_cfg.StreamCacheDir) ? _cfg.StreamCacheDir : _appDir;
                string root = Path.GetPathRoot(Path.GetFullPath(probe));
                DriveInfo di = new DriveInfo(root);
                double freeDiskGb = di.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                string diskTxt = string.Format(CultureInfo.InvariantCulture, "● Disco {0} {1:F1} GB livres", root.TrimEnd('\\'), freeDiskGb);
                if (freeDiskGb >= Math.Max(4, _cfg.StreamCacheGb + 2))
                    SetBadge(_badgeDisk, _txtBadgeDisk, diskTxt, "#142235", "#60A5FA");
                else
                    SetBadge(_badgeDisk, _txtBadgeDisk, diskTxt, "#2E2411", "#F59E0B");
            }
            catch
            {
                SetBadge(_badgeDisk, _txtBadgeDisk, "● Disco Cache: N/D", "#1E2430", "#8B949E");
            }
        }

        private void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            PullConfigFromControls();
            SaveConfig();

            if (_gameProc != null && !_gameProc.HasExited)
            {
                MessageBoxResult r = MessageBox.Show(
                    "O GTA 6 ainda esta rodando.\n\nSim = Encerrar o jogo e fechar o launcher\nNao = Fechar apenas o launcher (jogo continua rodando)\nCancelar = Voltar",
                    "Jogo em Execucao",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Warning);

                if (r == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                if (r == MessageBoxResult.Yes)
                {
                    StopGameProcess();
                }
                else
                {
                    _keyMapper.Stop();
                }
            }
            else
            {
                _keyMapper.Stop();
            }
            CloseLogWriter();
        }

        private LauncherConfig LoadConfig()
        {
            LauncherConfig defaults = LauncherConfig.CreateDefaults(_appDir);
            if (!File.Exists(_configPath))
            {
                return defaults;
            }
            try
            {
                string json = File.ReadAllText(_configPath, Encoding.UTF8);
                JavaScriptSerializer ser = new JavaScriptSerializer();
                LauncherConfig loaded = ser.Deserialize<LauncherConfig>(json);
                if (loaded == null) return defaults;

                // Ensure relative/missing engine or non-existent drives recover cleanly on another dev's PC
                if (string.IsNullOrEmpty(loaded.EngineExe) || !File.Exists(loaded.EngineExe))
                {
                    if (File.Exists(defaults.EngineExe)) loaded.EngineExe = defaults.EngineExe;
                }
                if (string.IsNullOrEmpty(loaded.RtSkipFile) || !File.Exists(loaded.RtSkipFile))
                {
                    if (File.Exists(defaults.RtSkipFile)) loaded.RtSkipFile = defaults.RtSkipFile;
                }
                if (string.IsNullOrEmpty(loaded.GameExe) || !File.Exists(loaded.GameExe))
                {
                    if (!string.IsNullOrEmpty(defaults.GameExe)) loaded.GameExe = defaults.GameExe;
                }
                if (!DriveRootExists(loaded.DataDir) || LauncherConfig.HasVictoryRootAncestor(loaded.DataDir)) loaded.DataDir = defaults.DataDir;
                if (!DriveRootExists(loaded.CacheDir) || LauncherConfig.HasVictoryRootAncestor(loaded.CacheDir)) loaded.CacheDir = defaults.CacheDir;
                if (!DriveRootExists(loaded.StreamCacheDir) || LauncherConfig.HasVictoryRootAncestor(loaded.StreamCacheDir)) loaded.StreamCacheDir = defaults.StreamCacheDir;
                if (loaded.CardBuffersMb <= 0) loaded.CardBuffersMb = 768;
                if (loaded.PressureFreeMb <= 0) loaded.PressureFreeMb = 384;
                if (loaded.WideThreads <= 0) loaded.WideThreads = 8;
                if (loaded.ConfigVersion < 3)
                {
                    loaded.ConfigVersion = 3;
                    loaded.PresetIndex = 0;
                    loaded.TextureMax = 1024;
                    loaded.PressureFreeMb = 384;
                    loaded.WideThreads = 8;
                    loaded.FrameGen = true;
                    loaded.PcCleanSharpness = true;
                    loaded.PcAniso = 16;
                    loaded.PcWorldQuality = 1;
                    loaded.PcAmbientEnhance = false;
                    loaded.PcDisableHeavyRt = true;
                    loaded.PcWaterSsr = false;
                    loaded.PcLowLatency = true;
                    loaded.MouseLook = true;
                    loaded.MouseSens = "1.0";
                    loaded.CpuThreadProfile = 0;
                    loaded.CpuBufferOffload = false;
                    loaded.PcKeepSnapshots = true;
                    loaded.PcRamRelief = true;
                    loaded.PcAsyncCompute = true;
                    loaded.PcBorderless = false;
                    loaded.PcBorderlessDpi = false;
                    loaded.PcDisplayMode = "1920x1080";
                    loaded.PcControlsRemap = true;
                }
                if (loaded.ConfigVersion < 4)
                {
                    loaded.ConfigVersion = 4;
                    loaded.PcBorderless = false;
                    loaded.PcBorderlessDpi = false;
                }
                if (loaded.ConfigVersion < 5)
                {
                    loaded.ConfigVersion = 5;
                    loaded.PresetIndex = 0;
                    loaded.TextureMax = 2048;
                    loaded.CardBuffersMb = 1024;
                    loaded.PressureFreeMb = 384;
                    loaded.WideThreads = 8;
                    loaded.FrameGen = true;
                    loaded.Rx6600SafeMode = true;
                    loaded.AntiStutterExtra = true;
                    loaded.PcCleanSharpness = true;
                    loaded.PcAniso = 16;
                    loaded.PcWorldQuality = 1;
                    loaded.PcVrsRdna2 = true;
                    loaded.PcAsyncCompute = true;
                    loaded.PcDisableHeavyRt = true;
                    loaded.PcAmbientEnhance = false;
                    loaded.PcWaterSsr = false;
                    loaded.PcLowLatency = true;
                    loaded.PcKeepSnapshots = true;
                    loaded.PcRamRelief = true;
                    loaded.MouseLook = true;
                    loaded.CpuThreadProfile = 0;
                    loaded.CpuBufferOffload = false;
                    loaded.PcBorderless = false;
                    loaded.PcBorderlessDpi = false;
                    loaded.PcDisplayMode = "1920x1080";
                    loaded.PcControlsRemap = true;
                }
                if (loaded.ConfigVersion < 6)
                {
                    loaded.ConfigVersion = 6;
                    loaded.PresetIndex = 0;
                    loaded.TextureMax = 2048;
                    loaded.CardBuffersMb = 1024;
                    loaded.PressureFreeMb = 512;
                    loaded.WideThreads = 8;
                    loaded.FrameGen = true;
                    loaded.Rx6600SafeMode = true;
                    loaded.AntiStutterExtra = true;
                    loaded.PcCleanSharpness = true;
                    loaded.PcAniso = 16;
                    loaded.PcWorldQuality = 0;
                    loaded.PcIndoorLightMode = 0;
                    loaded.PcAmbientEnhance = true;
                    loaded.PcVrsRdna2 = false;
                    loaded.PcAsyncCompute = true;
                    loaded.PcDisableHeavyRt = true;
                    loaded.PcWaterSsr = false;
                    loaded.PcLowLatency = true;
                    loaded.PcKeepSnapshots = true;
                    loaded.PcRamRelief = true;
                    loaded.MouseLook = true;
                    loaded.CpuThreadProfile = 0;
                    loaded.CpuBufferOffload = false;
                    loaded.PcBorderless = false;
                    loaded.PcBorderlessDpi = false;
                    loaded.PcDisplayMode = "1920x1080";
                    loaded.PcControlsRemap = true;
                    if (!string.IsNullOrEmpty(defaults.RtSkipFile) && File.Exists(defaults.RtSkipFile))
                    {
                        loaded.RtSkipFile = defaults.RtSkipFile;
                    }
                }
                if (loaded.ConfigVersion < 7)
                {
                    loaded.ConfigVersion = 7;
                    loaded.PresetIndex = 0;
                    loaded.TextureMax = 1024;
                    loaded.CardBuffersMb = 1024;
                    loaded.PressureFreeMb = 512;
                    loaded.WideThreads = 8;
                    loaded.FrameGen = true;
                    loaded.Rx6600SafeMode = true;
                    loaded.AntiStutterExtra = true;
                    loaded.PcCleanSharpness = true;
                    loaded.PcAniso = 16;
                    loaded.PcWorldQuality = 0;
                    loaded.PcIndoorLightMode = 0;
                    loaded.PcAmbientEnhance = true;
                    loaded.PcVrsRdna2 = true;
                    loaded.PcAsyncCompute = true;
                    loaded.PcDisableHeavyRt = true;
                    loaded.PcWaterSsr = false;
                    loaded.PcLowLatency = true;
                    loaded.PcKeepSnapshots = false;
                    loaded.PcRamRelief = true;
                    loaded.MouseLook = true;
                    loaded.CpuThreadProfile = 0;
                    loaded.CpuBufferOffload = false;
                    loaded.PcBorderless = false;
                    loaded.PcBorderlessDpi = false;
                    loaded.PcDisplayMode = "1440x900";
                    loaded.PcControlsRemap = true;
                }
                if (loaded.ConfigVersion < 8)
                {
                    loaded.ConfigVersion = 8;
                    loaded.PresetIndex = 0;
                    loaded.TextureMax = 1024;
                    loaded.CardBuffersMb = 1024;
                    loaded.PressureFreeMb = 640;
                    loaded.FrameGen = true;
                    loaded.Rx6600SafeMode = true;
                    loaded.AntiStutterExtra = true;
                    loaded.PcCleanSharpness = true;
                    loaded.PcAniso = 8;
                    loaded.PcWorldQuality = 0;
                    loaded.PcIndoorLightMode = 1;
                    loaded.PcAmbientEnhance = true;
                    loaded.PcVrsRdna2 = false;
                    loaded.PcAsyncCompute = true;
                    loaded.PcDisableHeavyRt = true;
                    loaded.PcWaterSsr = false;
                    loaded.PcLowLatency = true;
                    loaded.PcKeepSnapshots = false;
                    loaded.PcRamRelief = true;
                    loaded.MouseLook = true;
                    loaded.CpuThreadProfile = 0;
                    loaded.CpuBufferOffload = false;
                    loaded.PcBorderless = false;
                    loaded.PcBorderlessDpi = false;
                    loaded.PcDisplayMode = "1440x900";
                    loaded.PcControlsRemap = true;
                }
                if (loaded.ConfigVersion < 19)
                {
                    loaded.AutoAdaptPc = true;
                    if (!string.IsNullOrEmpty(defaults.RtSkipFile) && File.Exists(defaults.RtSkipFile))
                    {
                        loaded.RtSkipFile = defaults.RtSkipFile;
                    }
                    // Preserve victory-cache-v13 (preloaded & compatible with v19) and DataDir / user saves 100%!
                    if (string.IsNullOrEmpty(loaded.CacheDir) || loaded.CacheDir.IndexOf("victory-cache-v9", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        loaded.CacheDir = defaults.CacheDir;
                    }
                    LauncherConfig.ApplyHardwareProfile(loaded, _hw, true);
                }
                else if (loaded.AutoAdaptPc && !string.Equals(loaded.HardwareSignature, _hw.Signature, StringComparison.Ordinal))
                {
                    LauncherConfig.ApplyHardwareProfile(loaded, _hw, true);
                }
                if (string.IsNullOrEmpty(loaded.PcDisplayMode)) loaded.PcDisplayMode = _hw.NativeMode;
                if (loaded.TextureRoomPercent < 50 || loaded.TextureRoomPercent > 97) loaded.TextureRoomPercent = 90;
                loaded.MouseSens = ParseSensOr(loaded.MouseSens);
                return loaded;
            }
            catch
            {
                return defaults;
            }
        }

        private static bool DriveRootExists(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(path));
                return !string.IsNullOrEmpty(root) && Directory.Exists(root);
            }
            catch
            {
                return false;
            }
        }

        private void SaveConfig()
        {
            try
            {
                JavaScriptSerializer ser = new JavaScriptSerializer();
                string raw = ser.Serialize(_cfg);
                File.WriteAllText(_configPath, PrettyJson(raw), new UTF8Encoding(false));
            }
            catch { }
        }

        private static string PrettyJson(string json)
        {
            StringBuilder sb = new StringBuilder();
            bool inQuotes = false;
            bool escaped = false;
            int indent = 0;
            for (int i = 0; i < json.Length; i++)
            {
                char ch = json[i];
                if (escaped)
                {
                    sb.Append(ch);
                    escaped = false;
                    continue;
                }
                if (ch == '\\' && inQuotes)
                {
                    sb.Append(ch);
                    escaped = true;
                    continue;
                }
                if (ch == '"')
                {
                    inQuotes = !inQuotes;
                    sb.Append(ch);
                    continue;
                }
                if (!inQuotes)
                {
                    if (ch == '{' || ch == '[')
                    {
                        sb.Append(ch).AppendLine();
                        indent++;
                        sb.Append(' ', indent * 2);
                    }
                    else if (ch == '}' || ch == ']')
                    {
                        sb.AppendLine();
                        indent = Math.Max(0, indent - 1);
                        sb.Append(' ', indent * 2).Append(ch);
                    }
                    else if (ch == ',')
                    {
                        sb.Append(ch).AppendLine();
                        sb.Append(' ', indent * 2);
                    }
                    else if (ch == ':')
                    {
                        sb.Append(": ");
                    }
                    else if (!char.IsWhiteSpace(ch))
                    {
                        sb.Append(ch);
                    }
                }
                else
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }

        private static void OpenFolder(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return;
                Directory.CreateDirectory(path);
                Process.Start("explorer.exe", "\"" + path + "\"");
            }
            catch { }
        }

        private static int ParseIntOr(string s, int fallback, int min, int max)
        {
            int v;
            if (!int.TryParse((s ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
                return fallback;
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        // UI helper factories
        private static SolidColorBrush BrushHex(string hex)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        }

        private static LinearGradientBrush MakeAccentBrush()
        {
            LinearGradientBrush g = new LinearGradientBrush();
            g.StartPoint = new Point(0, 0);
            g.EndPoint = new Point(1, 1);
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#FF2E88"), 0.0));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#FF7B3B"), 1.0));
            return g;
        }

        private static Border WrapCard(string title, UIElement content)
        {
            Border card = new Border();
            card.Background = BrushHex("#161B22");
            card.BorderBrush = BrushHex("#262D3A");
            card.BorderThickness = new Thickness(1);
            card.CornerRadius = new CornerRadius(8);
            card.Padding = new Thickness(16, 11, 16, 12);
            card.Margin = new Thickness(0, 0, 0, 10);

            StackPanel inner = new StackPanel();
            inner.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 0, 7)
            });
            inner.Children.Add(content);
            card.Child = inner;
            return card;
        }

        private static CheckBox MakeCheckBox(string text)
        {
            return new CheckBox
            {
                Content = new TextBlock
                {
                    Text = text,
                    Foreground = BrushHex("#E6EDF3"),
                    FontSize = 12.5,
                    TextWrapping = TextWrapping.Wrap
                },
                Margin = new Thickness(0, 3, 0, 3)
            };
        }

        private static TextBlock MakeLabel(string text, double topMargin = 0)
        {
            return new TextBlock
            {
                Text = text,
                Foreground = BrushHex("#9CA3AF"),
                FontSize = 12,
                Margin = new Thickness(0, topMargin, 0, 0)
            };
        }

        private static Border CreateBadge(string initial, out TextBlock tb)
        {
            tb = new TextBlock
            {
                Text = initial,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushHex("#E6EDF3")
            };
            Border b = new Border
            {
                Background = BrushHex("#1E2430"),
                BorderBrush = BrushHex("#30363D"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10, 3, 10, 3),
                Margin = new Thickness(0, 0, 8, 4),
                Child = tb
            };
            return b;
        }

        private static void SetBadge(Border b, TextBlock tb, string text, string bgHex, string fgHex)
        {
            tb.Text = text;
            tb.Foreground = BrushHex(fgHex);
            b.Background = BrushHex(bgHex);
            b.BorderBrush = BrushHex(fgHex);
        }

        private static Button CreatePrimaryButton(string text)
        {
            Button btn = new Button
            {
                Content = text,
                Foreground = Brushes.White,
                Background = MakeAccentBrush(),
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Cursor = System.Windows.Input.Cursors.Hand,
                Padding = new Thickness(18, 8, 18, 8)
            };
            btn.Template = MakeRoundedButtonTemplate(8, 0.88);
            return btn;
        }

        private static Button CreateSecondaryButton(string text)
        {
            Button btn = new Button
            {
                Content = text,
                Foreground = BrushHex("#E6EDF3"),
                Background = BrushHex("#21262D"),
                BorderBrush = BrushHex("#363D47"),
                BorderThickness = new Thickness(1),
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                Cursor = System.Windows.Input.Cursors.Hand,
                Padding = new Thickness(12, 6, 12, 6)
            };
            btn.Template = MakeRoundedButtonTemplate(6, 0.85);
            return btn;
        }

        private static Button CreateGhostButton(string text)
        {
            Button btn = CreateSecondaryButton(text);
            btn.Margin = new Thickness(0, 0, 6, 0);
            btn.Padding = new Thickness(9, 6, 9, 6);
            return btn;
        }

        private static ControlTemplate MakeRoundedButtonTemplate(int radius, double hoverOpacity)
        {
            string xaml = string.Format(CultureInfo.InvariantCulture,
@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                   xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                   TargetType='Button'>
  <Border x:Name='Bd' Background='{{TemplateBinding Background}}'
          BorderBrush='{{TemplateBinding BorderBrush}}'
          BorderThickness='{{TemplateBinding BorderThickness}}'
          CornerRadius='{0}' Padding='{{TemplateBinding Padding}}'>
    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
  </Border>
  <ControlTemplate.Triggers>
    <Trigger Property='IsMouseOver' Value='True'>
      <Setter TargetName='Bd' Property='Opacity' Value='{1}'/>
    </Trigger>
    <Trigger Property='IsPressed' Value='True'>
      <Setter TargetName='Bd' Property='Opacity' Value='0.72'/>
    </Trigger>
  </ControlTemplate.Triggers>
</ControlTemplate>", radius, hoverOpacity);
            return (ControlTemplate)XamlReader.Parse(xaml);
        }

        public void RenderSnapshot(string pngPath)
        {
            Measure(new Size(Width, Height));
            Arrange(new Rect(0, 0, Width, Height));
            UpdateLayout();
            FrameworkElement root = Content as FrameworkElement;
            if (root == null) return;
            root.Measure(new Size(Width, Height));
            root.Arrange(new Rect(0, 0, Width, Height));
            root.UpdateLayout();

            RenderTargetBitmap rtb = new RenderTargetBitmap((int)Width, (int)Height, 96, 96, PixelFormats.Pbgra32);
            DrawingVisual dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                dc.DrawRectangle(Background, null, new Rect(0, 0, Width, Height));
                dc.DrawRectangle(new VisualBrush(root), null, new Rect(0, 0, Width, Height));
            }
            rtb.Render(dv);
            PngBitmapEncoder enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = File.Create(pngPath))
            {
                enc.Save(fs);
            }
        }

        public void SelectTab(int index)
        {
            if (_tabs != null && index >= 0 && index < _tabs.Items.Count)
            {
                _tabs.SelectedIndex = index;
            }
        }

        public void TriggerAutoLaunch()
        {
            OnLaunchButtonClick(this, new RoutedEventArgs());
        }

        public void TriggerAutoPreload()
        {
            OnPreloadShadersClick(this, new RoutedEventArgs());
        }

        public string RunSelfTest()
        {
            PullConfigFromControls();
            SaveConfig();
            bool xmlUpdated = ApplyPcSettingsToXml(true);
            bool highPerfGpu = EnsureWindowsHighPerfGpu(_cfg.EngineExe);
            string args;
            Dictionary<string, string> env = BuildEnvironment(out args);
            string xmlPath = GetSettingsXmlPath();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELFTEST_OK");
            sb.AppendLine("Hardware=" + _hw.FullSummary + " | AutoAdapt=" + _cfg.AutoAdaptPc);
            sb.AppendLine("ConfigVersion=" + _cfg.ConfigVersion + " HighPerfGpu=" + highPerfGpu + " BarMb=" + (env.ContainsKey("VICTORY_WINDOWS_BAR_MB") ? env["VICTORY_WINDOWS_BAR_MB"] : "default"));
            sb.AppendLine("EngineExe=" + _cfg.EngineExe + " (exists=" + File.Exists(_cfg.EngineExe) + ")");
            sb.AppendLine("BlurLeaveOutFile=" + _cfg.RtSkipFile + " (exists=" + File.Exists(_cfg.RtSkipFile) + ")");
            sb.AppendLine("GameExe=" + _cfg.GameExe + " (exists=" + File.Exists(_cfg.GameExe) + ")");
            sb.AppendLine("SettingsXml=" + xmlPath + " (exists=" + File.Exists(xmlPath) + ", updated=" + xmlUpdated + ")");
            sb.AppendLine("CacheDir=" + _cfg.CacheDir + " DataDir=" + _cfg.DataDir);
            sb.AppendLine("PcPort=CleanSharp:" + _cfg.PcCleanSharpness + ",AF:" + _cfg.PcAniso + "x,World:" + _cfg.PcWorldQuality + ",IndoorLight:" + _cfg.PcIndoorLightMode + ",Ambient:" + env["VICTORY_AMBIENT"] + ",Air:" + env["VICTORY_AMBIENT_AIR"] + ",WaterLight:" + env["VICTORY_WATER_LIGHT"] + ",Specular:" + env["VICTORY_AMBIENT_SPECULAR"] + ",LowLatency:" + _cfg.PcLowLatency + ",RamRelief:" + _cfg.PcRamRelief + ",Async:" + _cfg.PcAsyncCompute + ",Disp:" + _cfg.PcDisplayMode + ",Remap:" + _cfg.PcControlsRemap + ",MouseCapture:" + env["VICTORY_MOUSE_CAPTURE"] + ",ImeEn:" + env["VICTORY_IME_ENGLISH"]);
            sb.AppendLine("V19Core=PoolSmall:" + env["VICTORY_POOL_SMALL"] + ",FreshOpen:" + env["VICTORY_FRESH_OPEN"] + ",D3d12Bg:" + env["VICTORY_D3D12_BACKGROUND"] + ",VramBudgetMb:" + (env.ContainsKey("VICTORY_VRAM_BUDGET_MB") ? env["VICTORY_VRAM_BUDGET_MB"] : "auto") + ",AllocTrimS:" + env["VICTORY_ALLOCATOR_TRIM_S"] + ",UpscaleReset:" + (env.ContainsKey("VICTORY_UPSCALE_RESET") ? env["VICTORY_UPSCALE_RESET"] : "0") + ",ComposeNan:" + (env.ContainsKey("VICTORY_COMPOSE_NAN") ? env["VICTORY_COMPOSE_NAN"] : "0") + ",WcNoBack:" + env["VICTORY_WC_NO_BACK"] + ",WcMinKb:" + env["VICTORY_WC_NO_BACK_MIN_KB"] + ",PlaneNow:" + env["VICTORY_PLANE_NOW"] + ",StagingOutside:" + env["VICTORY_STAGING_OUTSIDE"] + ",RefreshLockless:" + env["VICTORY_REFRESH_LOCKLESS"] + ",EarlyDepth:" + env["VICTORY_EARLY_DEPTH"] + ",HeldLevels:" + env["VICTORY_HELD_LEVELS"] + ",RipeBlocks:" + env["VICTORY_RIPE_BLOCKS"] + ",SubmitFrames:" + env["VICTORY_SUBMIT_FRAMES"] + ",Tearing:" + env["VICTORY_TEARING"] + ",JoinParts:" + env["VICTORY_JOIN_PARTS"] + ",WideThreads:" + env["VICTORY_WIDE_THREADS"] + ",LandThreads:" + (env.ContainsKey("VICTORY_LAND_THREADS") ? env["VICTORY_LAND_THREADS"] : "default") + ",DStorageWorkers:" + env["VICTORY_DSTORAGE_WORKERS"] + ",CardBufMb:" + env["VICTORY_CARD_BUFFERS_MB"] + ",RoomPct:" + env["VICTORY_TEXTURE_ROOM_PERCENT"] + ",TexStageMs:" + env["VICTORY_TEXTURE_STAGE_MS"] + ",Fullscreen:" + env["VICTORY_FULLSCREEN"] + ",PipeWaitMs:" + env["VICTORY_PIPELINE_WAIT_MS"] + ",SkipBink:" + (env.ContainsKey("VICTORY_SKIP_BINK") ? env["VICTORY_SKIP_BINK"] : "0"));
            sb.AppendLine("F1Menu=File:" + env["VICTORY_MENU_FILE"] + ",RestartScript:" + env["VICTORY_MENU_PLAY"] + " (exists=" + File.Exists(env["VICTORY_MENU_PLAY"]) + ")");
            sb.AppendLine("SafetyGuards=NoPortConstants:" + (!env.ContainsKey("VICTORY_PORT_CONSTANTS")) + ",NoGuardRest:" + (!env.ContainsKey("VICTORY_GUARD_REST")) + ",NoRecheckSoon:" + (!env.ContainsKey("VICTORY_RECHECK_SOON")) + ",NoWaitRes0:" + (!env.ContainsKey("VICTORY_WAIT_RESIDENT")) + ",RipeBlocks0:" + (env["VICTORY_RIPE_BLOCKS"] == "0") + ",CardRoomBuf1:" + (env["VICTORY_CARD_ROOM_FOR_BUFFERS"] == "1") + ",HeatHazeSkip:" + env.ContainsKey("VICTORY_LEAVE_OUT") + ",OptShadersFile:" + env.ContainsKey("VICTORY_LEAVE_OUT_FILE") + ",KeyMapperOk:" + PcKeyMapper.VerifyBindings() + ",KeyBinds:" + PcKeyMapper.BindCount);
            sb.AppendLine("WriteSites=" + (env.ContainsKey("VICTORY_WRITE_SITES") ? env["VICTORY_WRITE_SITES"] + " (exists=" + File.Exists(env["VICTORY_WRITE_SITES"]) + ")" : "none"));
            sb.AppendLine("EnvCount=" + env.Count);
            sb.AppendLine("Args=" + args);
            return sb.ToString();
        }
    }

    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                bool selfTest = false;
                bool autoLaunch = false;
                bool autoPreload = false;
                string selfTestOut = null;
                string snapshotOut = null;
                int tabIndex = -1;
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--selftest", StringComparison.OrdinalIgnoreCase))
                    {
                        selfTest = true;
                        if (i + 1 < args.Length && !args[i + 1].StartsWith("--")) selfTestOut = args[++i];
                    }
                    else if (string.Equals(args[i], "--autolaunch", StringComparison.OrdinalIgnoreCase))
                    {
                        autoLaunch = true;
                    }
                    else if (string.Equals(args[i], "--autopreload", StringComparison.OrdinalIgnoreCase))
                    {
                        autoPreload = true;
                    }
                    else if (string.Equals(args[i], "--snapshot", StringComparison.OrdinalIgnoreCase))
                    {
                        if (i + 1 < args.Length) snapshotOut = args[++i];
                    }
                    else if (string.Equals(args[i], "--tab", StringComparison.OrdinalIgnoreCase))
                    {
                        int parsed;
                        if (i + 1 < args.Length && int.TryParse(args[++i], out parsed)) tabIndex = parsed;
                    }
                }

                Application app = new Application();
                MainWindow win = new MainWindow();
                if (tabIndex >= 0) win.SelectTab(tabIndex);

                if (!string.IsNullOrEmpty(snapshotOut))
                {
                    win.RenderSnapshot(snapshotOut);
                }

                if (selfTest)
                {
                    string report = win.RunSelfTest();
                    if (!string.IsNullOrEmpty(selfTestOut))
                    {
                        File.WriteAllText(selfTestOut, report, Encoding.UTF8);
                    }
                    return 0;
                }

                if (autoLaunch)
                {
                    win.Loaded += delegate { win.TriggerAutoLaunch(); };
                }
                else if (autoPreload)
                {
                    win.Loaded += delegate { win.TriggerAutoPreload(); };
                }

                app.Run(win);
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro fatal no launcher Speaks Devs:\n\n" + ex.ToString(),
                    "Speaks Devs", MessageBoxButton.OK, MessageBoxImage.Error);
                return 1;
            }
        }
    }
}
