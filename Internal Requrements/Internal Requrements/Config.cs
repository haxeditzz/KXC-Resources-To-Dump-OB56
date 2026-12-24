using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Numerics;
using System.Reflection;
using System.Windows.Forms;

namespace AotForms
{
    internal static class Config
    {
        // ============================================================
        // 🎯 AIMBOT
        // ============================================================
        internal static bool AimBot = false;
        internal static bool SilnetAim = false;
        internal static bool SilentAim = false;
        internal static bool AimbotVisible = false;
        internal static int AimFov = 200;
        internal static bool AimBotRage = false;
        internal static bool AimBotLegit = false;
        internal static bool safeSilentAim = false;
        internal static bool kcsafeSilentAim = false;
        internal static bool kcbrutasilnetaim = false;
        internal static bool kcbrutasilnetaimBODY = false;
        internal static bool KxcLiteSilnet = false;
        internal static bool forceaim = false;
        internal static bool Krishusilnet = false;
        internal static bool PullEnemy = false;
        internal static float PullStrength = 0.65f;
        internal static int PullMaxDistance = 250;
        internal static int PullTickMs = 6;
        // ⚡ ADD THESE MISSING PROPERTIES
        internal static bool AimbotAob = false;           // ← ADDED
        internal static bool GlitchFire = false;          // ← ADDED
        internal static bool FastLanding = false;         // ← ADDED
        internal static float FlyHackHeight = 30f;        // ← ADDED
        internal static bool CharmsMenu = false;          // ← ADDED
        internal static Color ESPBoxColor2 = Color.White; // ← ADDED
        internal static bool KXCEnemyPull = false;
        internal static bool aimIsVisible = true;
        internal static bool aimbotvisible = false;
        internal static bool AimbotRubix = false;
        internal static bool enableAimBot = false;
        internal static bool AimLock = false;
        internal static bool TriggerBot = false;
        internal static bool DrawClosest = false;
        internal static bool AutoLoadConfig = false;
        internal static bool FOVEnabled = false;
        internal static bool SilentKillEnabled = false;
        internal static bool SilentKillDragEnabled = false;

        internal static Keys AimbotKey = Keys.LButton;
        internal static int AimBotMaxDistance = 2000;
        internal static int AimBotFov = 200;

        internal static float SilentFOV = 200f;
        internal static float TriggerFOV = 8f;
        internal static float AimSmoothness = 0f;
        internal static float AimSmoothing = 0.15f;
        internal static int AimbotSmoothness = 0;
        internal static float AimBotSmooth = 0f;
        internal static bool PredictionEnabled = true;
        internal static float PredictionFactor = 0.12f;
        internal static int AimFovCircle = 500;
        internal static int AimBonePriority = 0;
        internal static AimBotType AimBotType = AimBotType.Silent;

        // ============================================================
        // 🎯 TARGETING MODE - FIXED
        // ============================================================
        // Enum
        public enum TargetingModes
        {
            ClosestToCrosshair,
            Target360,
            ClosestToPlayer,
            LowestHealth,
        }
        // Field
        internal static TargetingModes CurrentTargetingMode = TargetingModes.ClosestToCrosshair;

        // ============================================================
        // 🌀 SPINBOT
        // ============================================================
        internal static bool spinbot = false;
        internal static float SpinBotSpeed = 4.2f;

        // ============================================================
        // 🚀 FLY HACKS
        // ============================================================
        internal static bool FlyHack = false;
        internal static bool FlyHackEnabled = false;
        internal static bool flyhackEnabled = false;
        internal static bool flyhack = false;
        internal static bool FlyHack50x = false;
        internal static bool FlyHack50xx = false;
        internal static bool FlyHack80x = false;
        internal static bool FlyHack80xx = false;
        internal static bool FLYHACKINTTTT = false;
        internal static bool FLYHACKINTTT = false;
        internal static bool FLYHACKX400 = false;
        internal static bool FLYHACKX40 = false;
        internal static bool flyhacks = false;
        internal static float FlyHeight = 6f;

        // ============================================================
        // 🧗 CLIMB
        // ============================================================
        internal static bool ClimbDownEnabled = false;
        internal static bool ClimbUpEnabled = false;
        internal static bool ClimbUpV2Enabled = false;
        internal static float ClimbUpV2Value = 12f;

        // ============================================================
        // 🧲 ENEMY PULL
        // ============================================================
        internal static bool EnemyPullEnabled = false;
        internal static float EnemyPullStrength = 0.65f;
        internal static int EnemyPullMaxDistance = 250;
        internal static int EnemyPullTickMs = 6;
        internal static bool EnemyPullEnabledv2 = false;
        internal static bool enemypullv2 = false;
        internal static bool MAGNETPULL = false;
        internal static float pullrange = 100f;

        // ============================================================
        // 👁️ ESP
        // ============================================================
        internal static bool ESPEnabled = true;
        internal static bool ESPBox = false;
        internal static bool ESPBox2 = false;
        internal static bool ESPFillBox = false;
        internal static bool ESPCorner = false;
        internal static bool ESPLine = false;
        internal static bool ESPLineRGB = false;
        internal static bool ESPLineRainbow = false;
        internal static bool ESPName = false;
        internal static bool ESPDistance = false;
        internal static bool ESPHealth = false;
        internal static bool ESPHealthText = false;
        internal static bool ESPWeapon = false;
        internal static bool ESPWeaponIcon = false;
        internal static bool ESPweaponicon = false;
        internal static bool ESPInfo = false;
        internal static bool ESPInfoV2 = false;
        internal static bool ESPInformation = false;
        internal static bool ESPSkeleton = false;
        internal static bool ESPMatchTimer = false;
        internal static bool ESPFove = false;
        internal static bool ESPRainbow = false;
        internal static bool ESPRGB = false;
        internal static bool ESPRefreshMode = false;
        internal static bool ESPEditor = false;
        internal static bool EspTimer = false;
        internal static bool EspTimerEnabled = false;
        internal static bool ESPclosest = false;
        internal static bool espweapon = false;
        internal static bool espdistance = false;
        internal static bool espbg = false;
        internal static bool espcfx = false;
        internal static bool BoxGlow = false;
        internal static bool EspBottom = false;
        internal static bool EspUp = false;
        internal static bool DrawArrow = false;
        internal static bool EspShowDragonLogo = true;
        internal static bool UiDragonParticleRain = false;
        internal static bool EspScreenSmooth = true;
        internal static bool VisualsEnabled = false;
        internal static bool wallhack = false;

        // ESP Colors
        internal static Color ESPBoxColor = Color.White;
        internal static Color ESPFillBoxColor = Color.Red;
        internal static Color ESPNameColor = Color.White;
        internal static Color ESPLineColor = Color.White;
        internal static Color ESPSkeletonColor = Color.White;
        internal static Color ESPHealthColor = Color.Green;
        internal static Color ESPHeath = Color.White;
        internal static Color WeaponTextColor = Color.White;
        internal static Color WeaponIconColor = Color.White;
        internal static Color AimTrackLineColor = Color.Cyan;
        internal static Color FOVColor = Color.White;
        internal static Color HackerTagColor = Color.Red;
        internal static Color NameCheat = Color.White;
        internal static Color MSG = Color.Red;

        // ============================================================
        // 🎨 MSG COLORS
        // ============================================================
        internal static Color MSG_Color_Wite = Color.White;

        // ESP Vectors
        internal static Vector4 ESPCOLOR = new Vector4(1.0f, 1.0f, 1.0f, 1.0f);
        internal static Vector4 ICONCOLOR = new Vector4(1f, 1f, 1f, 1f);
        internal static Vector4 ThemeColor = new Vector4(124f / 255f, 58f / 255f, 237f / 255f, 1f);

        // ESP Floats / Ints
        internal static int EspLineThickNess = 2;
        internal static int espran = 150;
        internal static float Esprender = 80f;
        internal static float GlowRadius = 16f;
        internal static float GlowRadiusdot = 16f;
        internal static float FeatherAmount = 3f;
        internal static float GlowOpacity = 0.02f;
        internal static float dotRadius = 5f;
        internal static float ESPLineThickness = 1.5f;
        internal static float ESPBoxOpacity = 1f;
        internal static float iconsize = 0.5f;
        internal static float cameraVal = 1.0f;
        internal static float visionVal = 3.141592741f;

        // ESP Offsets / Anchors
        internal static Vector2 EspWeaponIconOffsetPx = Vector2.Zero;
        internal static Vector2 EspNameOffsetPx = Vector2.Zero;
        internal static Vector2 EspHackerOffsetPx = Vector2.Zero;
        internal static Vector2 EspBoxOffsetPx = Vector2.Zero;
        internal static Vector2 EspHealthBarOffsetPx = Vector2.Zero;
        internal static Vector2 EspSnapLineStartOffsetPx = Vector2.Zero;
        internal static Vector2 EspSnapLineEndOffsetPx = Vector2.Zero;
        internal static Vector2 EspDistanceOffsetPx = Vector2.Zero;

        internal static LinePosition ESPLinePosition = LinePosition.Top;
        internal static EspNameBoxAnchor EspNameAnchor = EspNameBoxAnchor.BoxTopCenter;
        internal static EspDistanceBoxAnchor EspDistanceAnchor = EspDistanceBoxAnchor.BoxMiddleLeft;
        internal static EspHealthBoxAnchor EspHealthAnchor = EspHealthBoxAnchor.BoxRight;
        internal static EspWeaponBoxAnchor EspWeaponAnchor = EspWeaponBoxAnchor.BoxBottomCenter;

        // ============================================================
        // ⚙️ MISC
        // ============================================================
        internal static bool FastReload = false;
        internal static bool FastFire = false;
        internal static bool FASTFIREONN = false;
        internal static bool RapidFire = false;
        internal static float RapidFireSpeed = 1f;
        internal static bool UnlimitedAmmo = false;
        internal static bool Unlimitedammo = false;
        internal static bool NoRecoil = false;
        internal static bool NoBulletTracking = false;
        internal static bool NoCache = false;
        internal static bool Speed = false;
        internal static bool speedint = false;
        internal static bool speed123 = false;
        internal static bool SpeedHack = false;
        internal static bool SpeedHackV2 = false;
        internal static bool speed = false;
        internal static bool speedext = false;
        internal static float speedVal = 5.0f;
        internal static bool UpPlayer = false;
        internal static bool DownPlayer = false;
        internal static bool ShakeKill = false;
        internal static bool Tele = false;
        internal static bool tele = false;
        internal static bool teliport = false;
        internal static bool teliportwall = false;
        internal static bool teleportmap = false;
        internal static bool TeleportAnywhere = false;
        internal static bool directteleport = false;
        internal static bool Kcspawnkill = false;
        internal static bool KxcUnderGroundKill = false;
        internal static bool undergroundkill = false;
        internal static bool underkill = false;
        internal static bool FixEsp = false;
        internal static bool StreamMode = false;
        internal static bool StreamModeHideEsp = false;
        internal static bool StreamModeNvidiaSafe = true;
        internal static bool RecordingPerformanceMode = true;
        internal static bool MuteSound = false;
        internal static bool sound = false;
        internal static bool IgnoreKnocked = false;
        internal static bool IgnoreBots = false;
        internal static bool ShowTeammates = false;
        internal static bool HackerTag = false;
        internal static bool HackerDetect = false;
        internal static bool SpoofNameEnabled = false;
        internal static bool UpdateEntities = false;
        internal static bool alignment = true;
        internal static bool rgb = false;
        internal static bool RGB = false;
        internal static bool highjumppp = false;
        internal static bool cameraleftt = false;
        internal static bool visionhackkk = false;
        internal static bool brsutfiree = false;
        internal static bool AimTrackLine = false;

        // ============================================================
        // 📱 ANDROID / EMULATOR
        // ============================================================
        internal static bool enableAndroidCheats = false;
        internal static bool androidSilentKill = false;
        internal static bool androidAutoFire = false;
        internal static bool androidAimkillSend = false;
        internal static bool androidAutoKill = false;
        internal static bool androidSpeedRun = false;
        internal static bool androidFlyHack = false;
        internal static float androidFov = 5000f;
        internal static int AdbPort = 5555;

        internal static string[] GetAdbConnectTargets()
        {
            int port = Math.Clamp(AdbPort, 1, 65535);
            return new[] { $"127.0.0.1:{port}", $"localhost:{port}" };
        }

        // ============================================================
        // ⏱️ TIMERS
        // ============================================================
        internal static bool EnemyTimerActive = false;
        internal static bool EnemyTimerEnded = false;
        internal static DateTime EnemyTimerStart = DateTime.Now;
        internal static DateTime LastEnemySeen = DateTime.MinValue;
        internal static int EnemyTimerDuration = 180;
        internal static int MatchTimerDuration = 180;
        internal static bool MatchTimer = false;
        internal static int ResetAfterNoEnemy = 40;
        internal const int EspMatchTimerDurationSec = 180;
        public static string InvalidText = "Game invalid! Minimum time not completed.";
        public static string ValidText = "Game completed in: {0}";

        // ============================================================
        // 🎨 UI
        // ============================================================
        internal static bool minimap = false;
        internal static bool Aimfovc = false;
        internal static Color Aimfovcolor = Color.White;

        // ============================================================
        // 🛡️ STREAM PROOF
        // ============================================================
        internal static int StreamModeStamp;

        // ============================================================
        // 🔥 BRUTAL SILENT
        // ============================================================
        internal static float BrutalSilentHeadBias = 0.085f;
        internal static float BrutalSilentFovScale = 1.0f;
        internal static float recoilcontrol = 10f;
        internal static float UpPlayerSpeed = 20f;
        internal static float speedTP = 10f;
        internal static float CameraD = 0f;

        // ============================================================
        // 💾 PROFILE SYSTEM
        // ============================================================
        private const string ProfileFileExt = ".profile.cfg";
        internal const string SingleConfigSlotName = "config";

        internal static string ProfilesDirectory
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dir = Path.Combine(baseDir, "Profiles");
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        internal static string SingleConfigFilePath => GetProfilePath(SingleConfigSlotName);

        internal static bool SaveSingleConfig(out string error) => SaveProfile(SingleConfigSlotName, out error);
        internal static bool LoadSingleConfig(out string error) => LoadProfile(SingleConfigSlotName, out error);
        internal static bool DeleteSingleConfig(out string error) => DeleteProfile(SingleConfigSlotName, out error);
        internal static bool SingleConfigExists() => File.Exists(SingleConfigFilePath);

        internal static void ApplyStartupFromSingleConfigFile()
        {
            if (!File.Exists(SingleConfigFilePath))
                return;
            try
            {
                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (string line in File.ReadAllLines(SingleConfigFilePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    int sep = line.IndexOf('=');
                    if (sep <= 0)
                        continue;
                    map[line[..sep].Trim()] = line[(sep + 1)..].Trim();
                }
                if (map.TryGetValue(nameof(AutoLoadConfig), out string? raw) &&
                    TryDeserializeValue(raw, typeof(bool), out object? v) && v is bool b)
                    AutoLoadConfig = b;
                if (AutoLoadConfig)
                    LoadSingleConfig(out _);
            }
            catch { /* ignore malformed startup file */ }
        }

        private static bool SaveProfile(string profileName, out string error)
        {
            error = "";
            string normalized = NormalizeProfileName(profileName);
            if (string.IsNullOrWhiteSpace(normalized))
            {
                error = "Profile name is empty.";
                return false;
            }

            try
            {
                string path = GetProfilePath(normalized);
                var lines = new List<string>();
                foreach (var f in GetPersistedFields())
                {
                    object? value = f.GetValue(null);
                    lines.Add($"{f.Name}={SerializeValue(value, f.FieldType)}");
                }
                File.WriteAllLines(path, lines);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool LoadProfile(string profileName, out string error)
        {
            error = "";
            string normalized = NormalizeProfileName(profileName);
            if (string.IsNullOrWhiteSpace(normalized))
            {
                error = "Profile name is empty.";
                return false;
            }

            string path = GetProfilePath(normalized);
            if (!File.Exists(path))
            {
                error = "Profile file not found.";
                return false;
            }

            try
            {
                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (string line in File.ReadAllLines(path))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    int sep = line.IndexOf('=');
                    if (sep <= 0)
                        continue;
                    map[line[..sep].Trim()] = line[(sep + 1)..].Trim();
                }

                foreach (var f in GetPersistedFields())
                {
                    if (!map.TryGetValue(f.Name, out string? raw))
                        continue;
                    if (TryDeserializeValue(raw, f.FieldType, out object? parsed))
                        f.SetValue(null, parsed);
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool DeleteProfile(string profileName, out string error)
        {
            error = "";
            string normalized = NormalizeProfileName(profileName);
            if (string.IsNullOrWhiteSpace(normalized))
            {
                error = "Profile name is empty.";
                return false;
            }

            string path = GetProfilePath(normalized);
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static IEnumerable<FieldInfo> GetPersistedFields()
        {
            return typeof(Config)
                .GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => !f.IsLiteral && !f.IsInitOnly);
        }

        private static string GetProfilePath(string normalizedName)
        {
            return Path.Combine(ProfilesDirectory, normalizedName + ProfileFileExt);
        }

        private static string NormalizeProfileName(string profileName)
        {
            string n = profileName?.Trim() ?? "";
            if (n.Length == 0)
                return "";
            foreach (char c in Path.GetInvalidFileNameChars())
                n = n.Replace(c.ToString(), "");
            return n.Trim();
        }

        private static string SerializeValue(object? value, Type t)
        {
            if (value == null)
                return "";
            if (t == typeof(bool))
                return (bool)value ? "true" : "false";
            if (t == typeof(int))
                return ((int)value).ToString(CultureInfo.InvariantCulture);
            if (t == typeof(float))
                return ((float)value).ToString("R", CultureInfo.InvariantCulture);
            if (t.IsEnum)
                return value.ToString() ?? "";
            if (t == typeof(Color))
            {
                Color c = (Color)value;
                return $"{c.A},{c.R},{c.G},{c.B}";
            }
            if (t == typeof(Vector2))
            {
                var v = (Vector2)value;
                return $"{v.X.ToString("R", CultureInfo.InvariantCulture)},{v.Y.ToString("R", CultureInfo.InvariantCulture)}";
            }
            if (t == typeof(Vector4))
            {
                var v = (Vector4)value;
                return string.Join(",",
                    v.X.ToString("R", CultureInfo.InvariantCulture),
                    v.Y.ToString("R", CultureInfo.InvariantCulture),
                    v.Z.ToString("R", CultureInfo.InvariantCulture),
                    v.W.ToString("R", CultureInfo.InvariantCulture));
            }
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        }

        private static bool TryDeserializeValue(string raw, Type t, out object? value)
        {
            value = null;
            if (t == typeof(bool))
            {
                if (bool.TryParse(raw, out bool b)) { value = b; return true; }
                return false;
            }
            if (t == typeof(int))
            {
                if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i)) { value = i; return true; }
                return false;
            }
            if (t == typeof(float))
            {
                if (float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float f)) { value = f; return true; }
                return false;
            }
            if (t.IsEnum)
            {
                try { value = Enum.Parse(t, raw, true); return true; }
                catch { return false; }
            }
            if (t == typeof(Color))
            {
                string[] p = raw.Split(',');
                if (p.Length == 4 &&
                    byte.TryParse(p[0], out byte a) &&
                    byte.TryParse(p[1], out byte r) &&
                    byte.TryParse(p[2], out byte g) &&
                    byte.TryParse(p[3], out byte b))
                {
                    value = Color.FromArgb(a, r, g, b);
                    return true;
                }
                return false;
            }
            if (t == typeof(Vector2))
            {
                string[] p = raw.Split(',');
                if (p.Length == 2 &&
                    float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
                {
                    value = new Vector2(x, y);
                    return true;
                }
                return false;
            }
            if (t == typeof(Vector4))
            {
                string[] p = raw.Split(',');
                if (p.Length == 4 &&
                    float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
                    float.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float z) &&
                    float.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out float w))
                {
                    value = new Vector4(x, y, z, w);
                    return true;
                }
                return false;
            }
            return false;
        }

        // ============================================================
        // 🔊 NOTIFICATION
        // ============================================================
        public static void Notif()
        {
            if (!sound)
            {
                Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Client.clicksound.wav");
                if (stream != null)
                {
                    using (SoundPlayer player = new SoundPlayer(stream))
                    {
                        player.Play();
                    }
                }
            }
        }
    }

    // ============================================================
    // 📋 ENUMS
    // ============================================================
    public enum TargetingMode
    {
        ClosestToCrosshair,
        Target360,
        ClosestToPlayer,
        LowestHealth,
    }

    public enum AimBotType
    {
        Silent,
        Rage
    }

    public enum LinePosition
    {
        Top,
        Center,
        Bottom
    }

    public enum EspNameBoxAnchor
    {
        BoxTopCenter,
        BoxBottomCenter,
        BoxTopLeft,
        BoxTopRight,
        BoxBottomLeft,
        BoxBottomRight,
        BoxMiddleLeft,
        BoxMiddleRight,
    }

    public enum EspDistanceBoxAnchor
    {
        InsideNameplate,
        AboveNameWhenNameAtTop,
        BoxTopCenter,
        BoxBottomCenter,
        BoxTopLeft,
        BoxTopRight,
        BoxBottomLeft,
        BoxBottomRight,
        BoxMiddleLeft,
        BoxMiddleRight,
    }

    public enum EspHealthBoxAnchor
    {
        BoxRight,
        BoxLeft,
        BoxTop,
        BoxBottom,
    }

    public enum EspWeaponBoxAnchor
    {
        BoxTopCenter,
        BoxBottomCenter,
        BoxTopLeft,
        BoxTopRight,
        BoxBottomLeft,
        BoxBottomRight,
        BoxMiddleLeft,
        BoxMiddleRight,
    }
}