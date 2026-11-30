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
            FpsMax = 60;
            StreamCacheGb = 6;
            LogLevel = "warn";
            ShowPanel = false;
            FrameGen = true;
            AntiStutterExtra = true;
            Rx6600SafeMode = true;
            WatchdogBypass = true;
            SwitchToConsoleOnLaunch = false;
            ConfigVersion = 12;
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
            PcBorderless = false;
            PcBorderlessDpi = false;
            PcDisplayMode = "";
            PcControlsRemap = true;
            CardBuffersMb = 896;
            PressureFreeMb = 256;
            WideThreads = 4;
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
                Path.Combine(appDir, "engine", "rt_safe_extra_hashes.txt"),
                Path.Combine(appDir, "rt_safe_extra_hashes.txt"),
                @"C:\GTA6-game\engine\rt_safe_extra_hashes.txt",
                Path.Combine(appDir, "engine", "rt_off_hashes.txt"),
                Path.Combine(appDir, "rt_off_hashes.txt"),
                @"C:\GTA6-game\engine\rt_off_hashes.txt"
            );
            if (string.IsNullOrEmpty(c.RtSkipFile))
                c.RtSkipFile = Path.Combine(appDir, "engine", "rt_off_hashes.txt");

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
            c.CacheDir = Path.Combine(safeBase, "victory-cache-v9");
            c.StreamCacheDir = Path.Combine(safeBase, "victory-stream-cache");

            ApplyHardwareProfile(c, HardwareProbe.Detect(), true);
            return c;
        }

        public static void ApplyHardwareProfile(LauncherConfig c, HardwareInfo hw, bool preserveCustomPaths)
        {
            if (c == null || hw == null) return;
            c.ConfigVersion = 12;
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
            c.PcControlsRemap = true;
            c.MouseLook = true;
            if (string.IsNullOrEmpty(c.MouseSens)) c.MouseSens = "1.0";
            c.AntiStutterExtra = true;
            c.WatchdogBypass = true;
            c.ShowPanel = false;
            c.FrameGen = true;
            c.CpuBufferOffload = false;
            c.CpuThreadProfile = 0;
            c.TextureFavorReused = false;
            c.FpsMax = (hw.RefreshHz >= 120) ? 0 : 60;

            // GPU VRAM & throughput adaptation
            int pixels = hw.NativeWidth * hw.NativeHeight;
            if (hw.VramMb >= 10500)
            {
                c.ConsoleProfile = (hw.VramMb >= 15000 && hw.TotalRamGb >= 24.0) ? "series-x" : "series-s";
                c.TextureMax = (hw.VramMb >= 15000) ? 2048 : 1536;
                c.LevelsOnDemand = true;
                c.TextureKeepMode = 1; // vram_keep dynamic 88%
                c.TextureRoomPercent = 94;
                c.CardBuffersMb = (hw.VramMb >= 15000) ? 2048 : 1536;
                c.PcAniso = 16;
                c.PcWaterSsr = (hw.VramMb >= 15000);
                c.Rx6600SafeMode = (hw.GpuVendor == "AMD" || hw.VramMb < 12000);
                c.PresetIndex = (hw.VramMb >= 15000 && pixels <= 2073600) ? 5 : 4;
            }
            else if (hw.VramMb >= 5500)
            {
                c.ConsoleProfile = "series-s";
                c.TextureMax = 1024;
                c.LevelsOnDemand = false;
                c.TextureKeepMode = 2; // VICTORY_TEXTURE_KEEP=1 prevents 2.5s texture thrashing on 6-8 GB cards
                c.TextureRoomPercent = 90; // 90% leaves headroom to avoid VRAM pressure / TDR on 8 GB GPUs
                c.CardBuffersMb = 896;
                c.PcAniso = (hw.VramMb >= 7500) ? 16 : 8;
                c.PcWaterSsr = false;
                c.Rx6600SafeMode = true;
                // 0.6667 (720p internal) + CAS 0.45 + GI 0.90 verified clean & crisp in open world; >1080p picks 0.625
                c.PresetIndex = (pixels > 2300000) ? 1 : 0;
            }
            else
            {
                c.ConsoleProfile = "series-s";
                c.TextureMax = (hw.VramMb >= 3800) ? 768 : 512;
                c.LevelsOnDemand = false;
                c.TextureKeepMode = 2;
                c.TextureRoomPercent = 86;
                c.CardBuffersMb = 512;
                c.PcAniso = 4;
                c.PcWaterSsr = false;
                c.Rx6600SafeMode = true;
                c.PresetIndex = 2; // 0.50 ultra light
            }

            // CPU core/thread adaptation (avoids oversubscribing title recording threads)
            c.WideThreads = Math.Max(2, Math.Min(6, hw.PhysicalCores / 2));

            // System RAM adaptation (256 MiB / 512 MiB clear prevents 51 MiB OOM/TDR spikes without staying stuck in pressure)
            if (hw.TotalRamGb <= 10.5)
            {
                c.PcRamRelief = true;
                c.PressureFreeMb = 256;
            }
            else if (hw.TotalRamGb <= 20.5)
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
            for (int i = 0; i < Binds.Length; i++)
            {
                if (Binds[i].SrcVk <= 0 || Binds[i].DstVk == 0) return false;
                if (!seenSrc.Add(Binds[i].SrcVk)) return false;
            }
            return Binds.Length == 19;
        }

        private volatile bool _running;
        private System.Threading.Thread _thread;
        private readonly bool[] _held = new bool[Binds.Length];
        private readonly bool[] _waitReleaseOnFocus = new bool[Binds.Length];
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

        private static void SendKey(ushort vk, bool down, bool extended)
        {
            INPUT[] inp = new INPUT[1];
            inp[0].type = INPUT_KEYBOARD;
            inp[0].U.ki.wVk = vk;
            inp[0].U.ki.wScan = (ushort)MapVirtualKeyW(vk, 0);
            uint flags = down ? 0u : KEYEVENTF_KEYUP;
            if (extended) flags |= KEYEVENTF_EXTENDEDKEY;
            inp[0].U.ki.dwFlags = flags;
            inp[0].U.ki.dwExtraInfo = SynthTag;
            SendInput(1, inp, Marshal.SizeOf(typeof(INPUT)));
        }

        private void ReleaseAll()
        {
            for (int i = 0; i < Binds.Length; i++)
            {
                if (_held[i])
                {
                    _held[i] = false;
                    SendKey(Binds[i].DstVk, false, Binds[i].Extended);
                }
                _waitReleaseOnFocus[i] = false;
            }
        }

        private static bool IsCursorInsideClient(IntPtr hwnd)
        {
            POINT pt;
            RECT rc;
            if (!GetCursorPos(out pt) || !GetClientRect(hwnd, out rc)) return false;
            if (!ScreenToClient(hwnd, ref pt)) return false;
            return pt.X >= 0 && pt.Y >= 0 && pt.X < rc.Right && pt.Y < rc.Bottom;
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

                        bool inClient = IsCursorInsideClient(fg);
                        for (int i = 0; i < Binds.Length; i++)
                        {
                            bool rawDown = (GetAsyncKeyState(Binds[i].SrcVk) & 0x8000) != 0;
                            if (_waitReleaseOnFocus[i])
                            {
                                if (!rawDown) _waitReleaseOnFocus[i] = false;
                                rawDown = false;
                            }
                            bool srcDown = rawDown;
                            if (Binds[i].RequireClientMouse && !inClient) srcDown = false;
                            if (srcDown != _held[i])
                            {
                                _held[i] = srcDown;
                                SendKey(Binds[i].DstVk, srcDown, Binds[i].Extended);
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
                "PC Mundo Aberto Nítido  |  720p (0.6667) → Monitor Nativo (CAS 0.45, GI Dinâmica 0.90 — Recomendado)",
                "Escala 0.6667 (1280×720 interno → resolução nativa) + CAS 0.45 + AF 16× + Mip -0.55 + GI Dinâmica 0.90 + Motor v12 (DMA Copy, StoreBeside, Anti-OOM & Write-Sites limpos).",
                "1440x900", "0.6667", "0.45", "1"),
            new PresetInfo(
                "PC +FPS Estável  |  0.625 (675p HD+) → Monitor Nativo (CAS 0.48, +Fôlego GPU/VRAM)",
                "Escala 0.625 (1200×675 interno) + CAS 0.48 + GI Dinâmica 0.90 + VRS Off. Ideal para monitores 1080p+/1440p ou GPUs de 6–8 GB buscando folga extra.",
                "1440x900", "0.625", "0.48", "1"),
            new PresetInfo(
                "PC Ultra Leve 2×2  |  0.50 → Monitor Nativo (CAS 0.65, GPUs 4–6 GB)",
                "Redução 0.50 com CAS 0.65. Máximo alívio em placas de entrada ou VRAM apertada.",
                "1440x900", "0.50", "0.65", "1"),
            new PresetInfo(
                "PC Equilibrado  |  0.58 → Monitor Nativo (CAS 0.52, Monitores 1440p)",
                "Escala 0.58 + CAS 0.52 + AF 16× + GI Dinâmica. Bom equilíbrio para telas acima de 1080p.",
                "1440x900", "0.58", "0.52", "1"),
            new PresetInfo(
                "PC Alta Definição  |  0.75 → Monitor Nativo (CAS 0.36, GPUs 10–12 GB+)",
                "Escala 0.75 + CAS 0.36 + AF 16× para máxima definição de rostos, vegetação e textos.",
                "1440x900", "0.75", "0.36", "1"),
            new PresetInfo(
                "PC Nativo 1:1  |  1.00 → Monitor Nativo (CAS 0.25, Exige GPU High-End >=12 GB)",
                "Renderização 1:1 na resolução nativa sem upscaling de redução. Alto consumo de GPU.",
                "1440x900", "1.0", "0.25", "1")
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
                Text = "Build v12  •  Auto-PC  •  " + _hw.FullSummary,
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
            _badgeEngine = CreateBadge("Engine v9: ...", out _txtBadgeEngine);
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
            Button bLogs = CreateGhostButton("Logs");
            bLogs.Click += delegate { OpenFolder(_logsDir); };
            Button bCache = CreateGhostButton("Cache");
            bCache.Click += delegate { OpenFolder(_cfg.StreamCacheDir); };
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
            _chkPcCleanSharp = MakeCheckBox("Remover dupla nitidez, grão e Motion Blur do console (Recomendado — mantém apenas o CAS limpo do PC)");
            _chkPcCleanSharp.ToolTip = "Desliga sharpenEnabled, fsrSharpen, motionBlur e zera manualMipBias no settings.xml para evitar imagem granulada/serrilhada.";
            visPanel.Children.Add(_chkPcCleanSharp);

            Grid visGrid = new Grid { Margin = new Thickness(0, 8, 0, 4) };
            visGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            visGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            visGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel colAniso = new StackPanel();
            colAniso.Children.Add(MakeLabel("Filtragem Anisotrópica (Texturas nítidas em ângulo)"));
            _cmbPcAniso = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            _cmbPcAniso.Items.Add("16x  (Máxima nitidez PC)");
            _cmbPcAniso.Items.Add("8x  (Equilibrado)");
            _cmbPcAniso.Items.Add("4x  (Leve)");
            _cmbPcAniso.Items.Add("Desligado  (Xbox 0x — borrado)");
            colAniso.Children.Add(_cmbPcAniso);
            Grid.SetColumn(colAniso, 0);
            visGrid.Children.Add(colAniso);

            StackPanel colWorld = new StackPanel();
            colWorld.Children.Add(MakeLabel("Interiores, Objetos & Cenário (LOD / Culling)"));
            _cmbPcWorld = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            _cmbPcWorld.Items.Add("Mundo Aberto Turbo  (LOD 0.72 / Cull 2.20 / Dec 1 / TexUp 96 — Recomendado)");
            _cmbPcWorld.Items.Add("Equilibrada  (LOD 0.88 / Cull 1.40 / Grama 0.35 / Dec 1)");
            _cmbPcWorld.Items.Add("Máximo Detalhe Distante  (LOD 1.00 / Cull 0.90 / Grama 0.45 / Dec 1)");
            colWorld.Children.Add(_cmbPcWorld);
            Grid.SetColumn(colWorld, 2);
            visGrid.Children.Add(colWorld);
            visPanel.Children.Add(visGrid);

            StackPanel lightRow = new StackPanel { Margin = new Thickness(0, 4, 0, 6) };
            lightRow.Children.Add(MakeLabel("Iluminação de Interiores & Mundo Aberto (Substitui o GI de Ray Tracing desligado)"));
            _cmbPcIndoorLight = new ComboBox { Margin = new Thickness(0, 4, 0, 0) };
            _cmbPcIndoorLight.Items.Add("GI Dinâmica Clara  (AMBIENT 1.15 / MOST 1.5 — Interiores Mais Claros)");
            _cmbPcIndoorLight.Items.Add("GI Dinâmica Equilibrada PC  (AMBIENT 0.90 / MOST 1.15 — Sem Paredes Pretas — Recomendado)");
            _cmbPcIndoorLight.Items.Add("GI Fixa Neutra Constant 0.26  |  Alternativa sem sondas dinâmicas");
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
            _chkPcBorderless = MakeCheckBox("Tela Sem Bordas PC (Bloqueada automaticamente se FrameGen estiver ativo)");
            _chkPcBorderlessDpi = MakeCheckBox("Ajuste de DPI em Modo Sem Bordas (VICTORY_BORDERLESS_DPI)");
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
            _chkPcRamRelief = MakeCheckBox("Modo Alívio de RAM <=16 GB (DStorage Direct + RAM 48 MB + Pool 256 + PressFree 256 MB + InPlace Off)");
            _chkMouseLook = MakeCheckBox("Mouse Look Nativo no PC (VICTORY_MOUSE_LOOK=1 — movimenta câmera pelo mouse)");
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
                wideThreads = Math.Max(2, Math.Min(4, cores / 2));
                subThreads = Math.Max(3, Math.Min(4, cores / 2));
                pipeWorkers = Math.Max(4, Math.Min(6, cores - 2));
            }
            else if (profile == 2)
            {
                wideThreads = Math.Max(4, Math.Min(8, cores));
                subThreads = Math.Max(4, Math.Min(8, cores));
                pipeWorkers = Math.Max(6, Math.Min(12, threads - 2));
            }
            else
            {
                // Balanced for game recording threads (5 threads) + engine workers without core oversubscription
                wideThreads = Math.Max(2, Math.Min(6, cores / 2));
                subThreads = Math.Max(3, Math.Min(6, (cores * 3) / 4));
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
    <decorationResolutionShift value=""1"" />
    <directionalScreenSpaceShadowQuality value=""0.000000"" />
    <fsrSharpen value=""0.000000"" />
    <grassLod value=""0.200000"" />
    <lodScale value=""0.720000"" />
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
    <smallCullThreshold value=""2.200000"" />
    <maxTexUpgradesPerFrame value=""96"" />
    <lensFlaresScreenResDivExponent value=""2"" />
    <motionBlur value=""false"" />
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
    <vehicleLodBias value=""0.350000"" />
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
                if (_cfg.PcCleanSharpness)
                {
                    SetXmlScalar(ref xml, "fsrSharpen", "0.000000");
                    SetXmlScalar(ref xml, "sharpenEnabled", "false");
                    SetXmlScalar(ref xml, "sharpenIntensity", "0.000000");
                    SetXmlScalar(ref xml, "motionBlur", "false");
                    SetXmlScalar(ref xml, "manualMipBias", "-0.550000");
                }
                else
                {
                    SetXmlScalar(ref xml, "fsrSharpen", "0.200000");
                    SetXmlScalar(ref xml, "sharpenEnabled", "true");
                    SetXmlScalar(ref xml, "sharpenIntensity", "1.000000");
                    SetXmlScalar(ref xml, "motionBlur", "true");
                    SetXmlScalar(ref xml, "manualMipBias", "-1.500000");
                }

                if (_cfg.PcWorldQuality == 2)
                {
                    SetXmlScalar(ref xml, "lodScale", "1.000000");
                    SetXmlScalar(ref xml, "grassLod", "0.450000");
                    SetXmlScalar(ref xml, "decorationResolutionShift", "1");
                    SetXmlScalar(ref xml, "smallCullThreshold", "0.900000");
                    SetXmlScalar(ref xml, "vehicleLodBias", "0.000000");
                    SetXmlScalar(ref xml, "damageModelsEnabled", "false");
                }
                else if (_cfg.PcWorldQuality == 1)
                {
                    SetXmlScalar(ref xml, "lodScale", "0.880000");
                    SetXmlScalar(ref xml, "grassLod", "0.350000");
                    SetXmlScalar(ref xml, "decorationResolutionShift", "1");
                    SetXmlScalar(ref xml, "smallCullThreshold", "1.400000");
                    SetXmlScalar(ref xml, "vehicleLodBias", "0.200000");
                    SetXmlScalar(ref xml, "damageModelsEnabled", "false");
                }
                else
                {
                    SetXmlScalar(ref xml, "lodScale", "0.720000");
                    SetXmlScalar(ref xml, "grassLod", "0.200000");
                    SetXmlScalar(ref xml, "decorationResolutionShift", "1");
                    SetXmlScalar(ref xml, "smallCullThreshold", "2.200000");
                    SetXmlScalar(ref xml, "vehicleLodBias", "0.350000");
                    SetXmlScalar(ref xml, "damageModelsEnabled", "false");
                }
                SetXmlScalar(ref xml, "maxTexUpgradesPerFrame", "96");
                SetXmlScalar(ref xml, "lensFlaresScreenResDivExponent", "2");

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
                SetXmlScalar(ref xml, "ssroSampleCount", "1");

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

            _chkPanel = MakeCheckBox("Mostrar HUD de FPS / VRAM na tela");
            _chkFrameGen = MakeCheckBox("Gerador de Quadros 2× (VICTORY_FRAMEGEN)");
            _chkAntiStutter = MakeCheckBox("Streaming & Anti-Stutter (RECHECK_SOON=0, LAND_SKIP=1, PIPE_WAIT=150)");
            _chkRxSafe = MakeCheckBox("Motor Turbo Seguro GPU v12 (DMA RELAY_COPY=1 + JOIN=5 + StoreBeside + WriteSites + Anti-OOM)");
            _chkNoWatchdog = MakeCheckBox("Desativar Watchdog 30s da RAGE (NO_WATCHDOG + POKE)");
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
            _txtEngineExe = AddPathPickerRow(pathsBody, "Emulador (victory.exe)", true, "Executável (*.exe)|*.exe");
            _txtRtSkip = AddPathPickerRow(pathsBody, "Lista de Skip RT (rt_off_hashes.txt — 1.034 hashes oficiais v9)", true, "Texto (*.txt)|*.txt");
            _txtDataDir = AddPathPickerRow(pathsBody, "Pasta do Perfil / Saves (VICTORY_DATA_DIR)", false, null);
            _txtCacheDir = AddPathPickerRow(pathsBody, "Pasta do Cache de Shaders (VICTORY_CACHE_DIR)", false, null);
            _txtStreamDir = AddPathPickerRow(pathsBody, "Pasta do Cache Streaming NVMe (VICTORY_DSTORAGE_CACHE_DIR)", false, null);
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
            _cfg.WideThreads = ParseIntOr(_txtWideThreads.Text, Math.Max(2, Math.Min(6, _hw.PhysicalCores / 2)), 1, 24);
            _cfg.ExtraTitleArgs = _txtExtraArgs.Text.Trim();
            _cfg.ExtraEnvLines = _txtExtraEnv.Text;
        }

        public Dictionary<string, string> BuildEnvironment(out string arguments)
        {
            PresetInfo preset = Presets[Math.Max(0, Math.Min(Presets.Length - 1, _cfg.PresetIndex))];
            string gameDir = string.IsNullOrEmpty(_cfg.GameExe) ? "" : Path.GetDirectoryName(_cfg.GameExe);

            Dictionary<string, string> env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            env["VICTORY_GAME_DIR"] = gameDir ?? "";
            env["VICTORY_DATA_DIR"] = _cfg.DataDir;
            env["VICTORY_CACHE_DIR"] = _cfg.CacheDir;

            if (_cfg.StreamCacheGb > 0 && !string.IsNullOrEmpty(_cfg.StreamCacheDir))
            {
                env["VICTORY_DSTORAGE_CACHE_DIR"] = _cfg.StreamCacheDir;
                env["VICTORY_DSTORAGE_CACHE_MB"] = (_cfg.StreamCacheGb * 1024).ToString(CultureInfo.InvariantCulture);
                env["VICTORY_DSTORAGE_RAM_CACHE_MB"] = (_hw.TotalRamGb <= 10.5) ? "32" : (_cfg.PcRamRelief ? "48" : "128");
                env["VICTORY_DSTORAGE_IO"] = _cfg.PcRamRelief ? "direct" : "handles";
                env["VICTORY_DSTORAGE_IO_CONCURRENCY"] = "4";
                env["VICTORY_DSTORAGE_WORKERS"] = Math.Max(2, Math.Min(6, _hw.PhysicalCores / 2)).ToString(CultureInfo.InvariantCulture);
                env["VICTORY_DSTORAGE_RETRIES"] = "20";
                env["VICTORY_DSTORAGE_ELEVATOR"] = "1";
            }

            string dispMode = string.IsNullOrEmpty(_cfg.PcDisplayMode) ? _hw.NativeMode : _cfg.PcDisplayMode;
            env["VICTORY_DISPLAY_MODE"] = dispMode;
            // Safety guard: VICTORY_BORDERLESS + VICTORY_FRAMEGEN crashes swapchain with 0x80070057 (50x50 out)
            if (_cfg.PcBorderless && !_cfg.FrameGen)
            {
                env["VICTORY_BORDERLESS"] = "1";
                if (_cfg.PcBorderlessDpi)
                {
                    env["VICTORY_BORDERLESS_DPI"] = "1";
                }
            }
            env["VICTORY_RENDER_SCALE"] = preset.RenderScale;
            env["VICTORY_OWN_UPSCALER"] = preset.OwnUpscaler;
            env["VICTORY_SHARPEN"] = preset.Sharpen;
            if (_cfg.FpsMax > 0)
            {
                env["VICTORY_FPS_MAX"] = _cfg.FpsMax.ToString(CultureInfo.InvariantCulture);
            }
            env["VICTORY_MOUSE_LOOK"] = _cfg.MouseLook ? "1" : "0";
            env["VICTORY_MOUSE_SENS"] = ParseSensOr(_cfg.MouseSens);
            env["VICTORY_PANEL"] = _cfg.ShowPanel ? "1" : "0";
            env["VICTORY_LOG"] = _cfg.LogLevel;
            if (_cfg.FrameGen)
            {
                env["VICTORY_FRAMEGEN"] = "1";
            }

            if (_cfg.PcIndoorLightMode == 1)
            {
                env["VICTORY_AMBIENT"] = "0.90";
                env["VICTORY_AMBIENT_AIR"] = "0.75";
                env["VICTORY_AMBIENT_MOST"] = "1.15";
                env["VICTORY_AMBIENT_SHADE"] = "0.60,0.55";
                env["VICTORY_AMBIENT_REFLECT"] = "1";
            }
            else if (_cfg.PcIndoorLightMode == 2)
            {
                env["VICTORY_AMBIENT"] = "constant:0.26";
                env["VICTORY_AMBIENT_AIR"] = "0.75";
                env["VICTORY_AMBIENT_MOST"] = "1.2";
                env["VICTORY_AMBIENT_SHADE"] = "0.65,0.55";
                env["VICTORY_AMBIENT_REFLECT"] = "1";
            }
            else
            {
                env["VICTORY_AMBIENT"] = "1.15";
                env["VICTORY_AMBIENT_AIR"] = "1.0";
                env["VICTORY_AMBIENT_MOST"] = "1.5";
                env["VICTORY_AMBIENT_SHADE"] = "0.55,0.55";
                env["VICTORY_AMBIENT_REFLECT"] = "1";
            }
            env["VICTORY_AMBIENT_FIREFLY"] = "1";
            env["VICTORY_NAN_SCRUB"] = "1";

            int dynWide, dynSub, dynPipe;
            ComputeThreadCounts(_cfg.CpuThreadProfile, out dynWide, out dynSub, out dynPipe);
            string landThreads = dynSub.ToString(CultureInfo.InvariantCulture);
            string underThreads = Math.Max(2, Math.Min(6, _hw.PhysicalCores / 2)).ToString(CultureInfo.InvariantCulture);
            string viewThreads = dynSub.ToString(CultureInfo.InvariantCulture);
            string pipeWorkers = dynPipe.ToString(CultureInfo.InvariantCulture);

            // Verified CPU/GPU stability & memory control
            env["VICTORY_D3D12_BACKGROUND"] = "0";
            env["VICTORY_PICKED_WRITES"] = "0";
            env["VICTORY_FETCH_CHECK"] = "1";
            env["VICTORY_PLACED_ORDER"] = "1";
            env["VICTORY_ASK_EARLY"] = "0";
            env["VICTORY_BVH_MISS"] = "1";
            env["VICTORY_CARD_AWAKE"] = "1";
            if (_cfg.CpuBufferOffload)
            {
                env["VICTORY_CARD_BUFFERS"] = "0";
            }
            else
            {
                env["VICTORY_CARD_BUFFERS_MB"] = _cfg.CardBuffersMb.ToString(CultureInfo.InvariantCulture);
                env["VICTORY_CARD_BUFFERS_MIN_KB"] = "256";
            }
            if (_cfg.PcKeepSnapshots)
            {
                env["VICTORY_KEEP_SNAPSHOTS"] = "1";
                env["VICTORY_KEEP_SNAPSHOTS_MB"] = "128";
            }
            else
            {
                env["VICTORY_KEEP_SNAPSHOTS"] = "0";
            }
            string inplaceMb = (_hw.TotalRamGb <= 10.5) ? "384" : (_cfg.PcRamRelief ? "512" : "1536");
            string stageMb = (_hw.VramMb >= 10500) ? "512" : (_hw.VramMb >= 5500 ? "384" : "192");
            string roomPct = Math.Max(80, Math.Min(96, _cfg.TextureRoomPercent > 0 ? _cfg.TextureRoomPercent : 90)).ToString(CultureInfo.InvariantCulture);

            env["VICTORY_SNAPSHOT_POOL"] = (_hw.TotalRamGb <= 10.5) ? "128" : (_cfg.PcRamRelief ? "256" : "512");
            env["VICTORY_CARD_REHASH_RUNS"] = "1";
            env["VICTORY_CARD_ROOM_FOR_TARGETS_MB"] = _cfg.Rx6600SafeMode ? "1280" : "1792";
            env["VICTORY_DYNAMIC_SLOTS"] = "524288";
            env["VICTORY_INDIRECT_BATCH"] = "2";
            env["VICTORY_INDIRECT_WINDOW"] = "1";
            env["VICTORY_INDIRECT_REST"] = "0";
            env["VICTORY_JOIN_COPIES"] = "1";
            if (_cfg.LevelsOnDemand)
            {
                env["VICTORY_HELD_LEVELS"] = "0";
                env["VICTORY_LEVELS_ON_DEMAND"] = "1";
                env["VICTORY_LEVELS_MIN_KB"] = "256";
            }
            else
            {
                env["VICTORY_HELD_LEVELS"] = "1";
                env["VICTORY_LEVELS_ON_DEMAND"] = "0";
            }
            env["VICTORY_MAP_THREADS"] = "2";
            env["VICTORY_PIPELINE_BOOK"] = "1";
            env["VICTORY_PIPELINE_WORKERS"] = pipeWorkers;
            env["VICTORY_PIPELINE_WAIT_MS"] = _cfg.AntiStutterExtra ? "150" : "500";
            env["VICTORY_SCREEN_WAIT_MS"] = "100";
            env["VICTORY_POOL_FULLEST"] = "1";
            env["VICTORY_PRESSURE_CLEAR_MB"] = (_cfg.PressureFreeMb * 2).ToString(CultureInfo.InvariantCulture);
            env["VICTORY_PRESSURE_FREE_MB"] = _cfg.PressureFreeMb.ToString(CultureInfo.InvariantCulture);
            env["VICTORY_RIPE_BLOCKS"] = "4";
            env["VICTORY_SHOW_AFTER"] = "1";
            env["VICTORY_EARLY_TEXTURES_MS"] = (_hw.VramMb >= 10500) ? "24" : "20";
            env["VICTORY_BAKE_TEXTURES_MS"] = "1500";
            env["VICTORY_TEXTURE_FAVOR_REUSED"] = _cfg.TextureFavorReused ? "1" : "0";
            env["VICTORY_TEXTURE_ROOM_PERCENT"] = roomPct;
            env["VICTORY_TEXTURE_STAGE_MB"] = stageMb;
            env["VICTORY_TEXTURE_STAGE_MS"] = "35";

            if (_cfg.TextureKeepMode == 0) env["VICTORY_TEXTURE_KEEP"] = "0";
            else if (_cfg.TextureKeepMode == 2) env["VICTORY_TEXTURE_KEEP"] = "1";

            string appWriteSites = Path.Combine(_appDir, "victory-write-sites.txt");
            string writeSitesPath = File.Exists(appWriteSites)
                ? appWriteSites
                : Path.Combine(string.IsNullOrEmpty(gameDir) ? _appDir : gameDir, "victory-write-sites.txt");
            env["VICTORY_WRITE_SITES"] = writeSitesPath;
            env["VICTORY_WIDE_SPIN"] = "0";
            env["VICTORY_FILL_TITLE"] = "1";

            if (_cfg.Rx6600SafeMode)
            {
                if (_cfg.PcKeepSnapshots)
                {
                    env["VICTORY_RELAY"] = "0";
                    env["VICTORY_LATE_WAIT"] = "3";
                    env["VICTORY_RELAY_COPY"] = "0";
                    env["VICTORY_CARD_STEPS"] = "0";
                }
                else
                {
                    env["VICTORY_RELAY"] = "2";
                    env["VICTORY_RELAY_COPY"] = "1";
                    env["VICTORY_CARD_STEPS"] = "1";
                }
                env["VICTORY_ASYNC_SUBMIT"] = "1";
                env["VICTORY_JOIN_PARTS"] = "5";
                env["VICTORY_JOIN_LISTS"] = "24";
                env["VICTORY_THIN"] = "0";
                env["VICTORY_UPLOAD_AHEAD"] = "1";
                env["VICTORY_KEEP_FREED"] = "0";
                env["VICTORY_TEXTURE_DEAD"] = "1";
                env["VICTORY_TEXTURE_BACK"] = "0";
                if (_cfg.PcRamRelief)
                {
                    env["VICTORY_INPLACE"] = "0";
                }
                else
                {
                    env["VICTORY_INPLACE"] = "1";
                    env["VICTORY_INPLACE_MB"] = inplaceMb;
                }
                env["VICTORY_LAND"] = "1";
                env["VICTORY_LAND_THREADS"] = landThreads;
                env["VICTORY_UNDER_THREADS"] = underThreads;
                env["VICTORY_VIEW_THREADS"] = viewThreads;
                env["VICTORY_WIDE_MERGE"] = "1";
                env["VICTORY_WIDE_REFRESH"] = "1";
                env["VICTORY_REFRESH_FRONT"] = "1";
                env["VICTORY_COPY_BESIDE"] = "1";
                env["VICTORY_STORE_BESIDE"] = "1";
                env["VICTORY_GUARD_REST"] = "15000";
                env["VICTORY_SEND_CHANGED"] = "0";
                env["VICTORY_CARD_ROOM_FOR_BUFFERS"] = "1";
                env["VICTORY_WINDOW_KB"] = "1024";
                env["VICTORY_WINDOW_TAILS"] = "1";
            }
            else
            {
                env["VICTORY_RELAY"] = _cfg.PcKeepSnapshots ? "0" : "2";
                if (_cfg.PcKeepSnapshots) env["VICTORY_LATE_WAIT"] = "3";
                env["VICTORY_RELAY_COPY"] = _cfg.PcKeepSnapshots ? "0" : "1";
                env["VICTORY_ASYNC_SUBMIT"] = "1";
                env["VICTORY_JOIN_PARTS"] = "5";
                env["VICTORY_JOIN_LISTS"] = "24";
                env["VICTORY_THIN"] = "0";
                env["VICTORY_UPLOAD_AHEAD"] = "1";
                env["VICTORY_CARD_STEPS"] = _cfg.PcKeepSnapshots ? "0" : "1";
                env["VICTORY_COPY_BESIDE"] = "1";
                env["VICTORY_STORE_BESIDE"] = "1";
                env["VICTORY_GUARD_REST"] = "15000";
                if (_cfg.PcRamRelief)
                {
                    env["VICTORY_INPLACE"] = "0";
                }
                else
                {
                    env["VICTORY_INPLACE"] = "1";
                    env["VICTORY_INPLACE_MB"] = inplaceMb;
                }
                env["VICTORY_INDIRECT_WINDOW"] = "1";
                env["VICTORY_LAND"] = "1";
                env["VICTORY_LAND_THREADS"] = landThreads;
                env["VICTORY_UNDER_THREADS"] = underThreads;
                env["VICTORY_VIEW_THREADS"] = viewThreads;
                env["VICTORY_WINDOWS_BAR_MB"] = "1024";
            }

            if (_cfg.WatchdogBypass)
            {
                env["VICTORY_NO_WATCHDOG"] = "1";
                env["VICTORY_POKE"] = "71b6340:01";
            }

            if (!string.IsNullOrEmpty(_cfg.RtSkipFile) && File.Exists(_cfg.RtSkipFile))
            {
                env["VICTORY_SKIP_PIPELINES"] = "@" + _cfg.RtSkipFile.Replace('\\', '/');
            }

            env["VICTORY_TEXTURE_MAX"] = _cfg.TextureMax.ToString(CultureInfo.InvariantCulture);
            env["VICTORY_TEXTURE_NO_WAIT"] = "1";
            env["VICTORY_TEXTURE_RAM_GUARD"] = "1";
            env["VICTORY_VRAM_RESERVE"] = "max";
            env["VICTORY_WAVE_WIDE_DIGESTS"] = "7099a57fded142613b44f410463d6be6";
            env["VICTORY_WIDE_BACK"] = "1";
            env["VICTORY_WIDE_THREADS"] = _cfg.WideThreads.ToString(CultureInfo.InvariantCulture);

            if (_cfg.AntiStutterExtra)
            {
                env["VICTORY_RECHECK_SOON"] = "0";
                env["VICTORY_LAND_SKIP"] = "1";
            }

            // Custom dev overrides (KEY=VALUE)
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
                        if (k.Length > 0) env[k] = v;
                    }
                }
            }

            StringBuilder args = new StringBuilder();
            args.AppendFormat("run \"{0}\" --execute --console {1}", _cfg.GameExe, _cfg.ConsoleProfile);
            if (!string.IsNullOrEmpty(_cfg.ExtraTitleArgs))
            {
                args.Append(" -- ");
                args.Append(_cfg.ExtraTitleArgs);
            }
            arguments = args.ToString();
            return env;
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
                if (LauncherConfig.HasVictoryRootAncestor(_cfg.CacheDir)) _cfg.CacheDir = Path.Combine(safeBase, "victory-cache-v9");
                if (LauncherConfig.HasVictoryRootAncestor(_cfg.StreamCacheDir)) _cfg.StreamCacheDir = Path.Combine(safeBase, "victory-stream-cache");
                PopulateControlsFromConfig();
                SaveConfig();
            }

            try
            {
                if (!string.IsNullOrEmpty(_cfg.DataDir)) Directory.CreateDirectory(_cfg.DataDir);
                if (!string.IsNullOrEmpty(_cfg.CacheDir)) Directory.CreateDirectory(_cfg.CacheDir);
                if (_cfg.StreamCacheGb > 0 && !string.IsNullOrEmpty(_cfg.StreamCacheDir))
                {
                    Directory.CreateDirectory(_cfg.StreamCacheDir);
                }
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
                AppendLogLine(string.Format("[Speaks Devs] Iniciando Speaks Devs Build v12 (Engine v9) em {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now));
                AppendLogLine("[Speaks Devs] Engine : " + _cfg.EngineExe + (highPerfGpuSet ? "  (Windows GPU Alto Desempenho: OK)" : ""));
                AppendLogLine("[Speaks Devs] Args   : " + arguments);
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
                _launchTime = DateTime.Now;
                _gameProc.BeginOutputReadLine();
                _gameProc.BeginErrorReadLine();
                if (_cfg.PcBorderless && _cfg.FrameGen)
                {
                    AppendLogLine("[Speaks Devs] AVISO: Tela Sem Bordas ignorada automaticamente porque causa erro 0x80070057 com FrameGen ativo.");
                }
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
                _txtHeaderSub.Text = "Build v12  •  Auto-PC  •  " + _hw.FullSummary;
            if (_txtPcHwSummary != null)
                _txtPcHwSummary.Text = "Hardware detectado: " + _hw.FullSummary;

            bool engineOk = !string.IsNullOrEmpty(_cfg.EngineExe) && File.Exists(_cfg.EngineExe);
            bool rtOk = !string.IsNullOrEmpty(_cfg.RtSkipFile) && File.Exists(_cfg.RtSkipFile);
            if (engineOk && rtOk)
                SetBadge(_badgeEngine, _txtBadgeEngine, "● Engine v9: OK", "#122B1E", "#22C55E");
            else if (engineOk)
                SetBadge(_badgeEngine, _txtBadgeEngine, "● Engine v9 (sem rt_off)", "#2E2411", "#F59E0B");
            else
                SetBadge(_badgeEngine, _txtBadgeEngine, "● Engine v9: Ausente", "#2E1518", "#EF4444");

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
                if (loaded.ConfigVersion < 12)
                {
                    loaded.AutoAdaptPc = true;
                    if (!string.IsNullOrEmpty(defaults.RtSkipFile) && File.Exists(defaults.RtSkipFile))
                    {
                        loaded.RtSkipFile = defaults.RtSkipFile;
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
            sb.AppendLine("ConfigVersion=" + _cfg.ConfigVersion + " InplaceMb=" + (env.ContainsKey("VICTORY_INPLACE_MB") ? env["VICTORY_INPLACE_MB"] : "0") + " PressFreeMb=" + _cfg.PressureFreeMb + " HighPerfGpu=" + highPerfGpu);
            sb.AppendLine("EngineExe=" + _cfg.EngineExe + " (exists=" + File.Exists(_cfg.EngineExe) + ")");
            sb.AppendLine("RtSkipFile=" + _cfg.RtSkipFile + " (exists=" + File.Exists(_cfg.RtSkipFile) + ")");
            sb.AppendLine("GameExe=" + _cfg.GameExe + " (exists=" + File.Exists(_cfg.GameExe) + ")");
            sb.AppendLine("SettingsXml=" + xmlPath + " (exists=" + File.Exists(xmlPath) + ", updated=" + xmlUpdated + ")");
            sb.AppendLine("PresetIndex=" + _cfg.PresetIndex + " RenderScale=" + env["VICTORY_RENDER_SCALE"] + " Sharpen=" + env["VICTORY_SHARPEN"] + " TexMax=" + _cfg.TextureMax + " FrameGen=" + _cfg.FrameGen + " CardBufMb=" + _cfg.CardBuffersMb);
            sb.AppendLine("PcPort=CleanSharp:" + _cfg.PcCleanSharpness + ",AF:" + _cfg.PcAniso + "x,World:" + _cfg.PcWorldQuality + ",IndoorLight:" + _cfg.PcIndoorLightMode + ",Ambient:" + env["VICTORY_AMBIENT"] + ",VRS:" + _cfg.PcVrsRdna2 + ",LowLatency:" + _cfg.PcLowLatency + ",KeepSnap:" + _cfg.PcKeepSnapshots + ",RamRelief:" + _cfg.PcRamRelief + ",Async:" + _cfg.PcAsyncCompute + ",Disp:" + _cfg.PcDisplayMode + ",Borderless:" + _cfg.PcBorderless + ",Remap:" + _cfg.PcControlsRemap + ",CpuProf:" + _cfg.CpuThreadProfile + ",CpuBufOffload:" + _cfg.CpuBufferOffload + ",MouseLook:" + _cfg.MouseLook);
            sb.AppendLine("TexChecks=FavReused:" + env["VICTORY_TEXTURE_FAVOR_REUSED"] + ",LevelsOnDemand:" + env["VICTORY_LEVELS_ON_DEMAND"] + ",TexKeep:" + (env.ContainsKey("VICTORY_TEXTURE_KEEP") ? env["VICTORY_TEXTURE_KEEP"] : "vram_keep") + ",RoomPct:" + env["VICTORY_TEXTURE_ROOM_PERCENT"] + ",StageMb:" + env["VICTORY_TEXTURE_STAGE_MB"] + ",StageMs:" + env["VICTORY_TEXTURE_STAGE_MS"] + ",EarlyMs:" + env["VICTORY_EARLY_TEXTURES_MS"]);
            sb.AppendLine("CpuThreads=Wide:" + env["VICTORY_WIDE_THREADS"] + ",Land:" + env["VICTORY_LAND_THREADS"] + ",Under:" + env["VICTORY_UNDER_THREADS"] + ",View:" + env["VICTORY_VIEW_THREADS"] + ",Pipe:" + env["VICTORY_PIPELINE_WORKERS"]);
            sb.AppendLine("G7Checks=NoTexBudgetCap:" + (!env.ContainsKey("VICTORY_TEXTURE_BUDGET_MB")) + ",Relay:" + (env.ContainsKey("VICTORY_RELAY") ? env["VICTORY_RELAY"] : "auto") + ",RelayCopy:" + (env.ContainsKey("VICTORY_RELAY_COPY") ? env["VICTORY_RELAY_COPY"] : "0") + ",JoinParts:" + (env.ContainsKey("VICTORY_JOIN_PARTS") ? env["VICTORY_JOIN_PARTS"] : "0") + ",StoreBeside:" + (env.ContainsKey("VICTORY_STORE_BESIDE") ? env["VICTORY_STORE_BESIDE"] : "0") + ",GuardRest:" + (env.ContainsKey("VICTORY_GUARD_REST") ? env["VICTORY_GUARD_REST"] : "0") + ",FillTitle:" + (env.ContainsKey("VICTORY_FILL_TITLE") ? env["VICTORY_FILL_TITLE"] : "0") + ",IndirectRest:" + (env.ContainsKey("VICTORY_INDIRECT_REST") ? env["VICTORY_INDIRECT_REST"] : "1") + ",CardSteps:" + (env.ContainsKey("VICTORY_CARD_STEPS") ? env["VICTORY_CARD_STEPS"] : "0") + ",LateWaitLists:" + (env.ContainsKey("VICTORY_LATE_WAIT_LISTS") ? env["VICTORY_LATE_WAIT_LISTS"] : "0") + ",HeapSyncEarly:" + (env.ContainsKey("VICTORY_HEAP_SYNC_EARLY") ? env["VICTORY_HEAP_SYNC_EARLY"] : "0") + ",AsyncSubmit:" + env["VICTORY_ASYNC_SUBMIT"] + ",Inplace:" + env["VICTORY_INPLACE"] + ",Thin:" + env["VICTORY_THIN"] + ",KeyMapperOk:" + PcKeyMapper.VerifyBindings() + ",KeyBinds:" + PcKeyMapper.BindCount);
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
