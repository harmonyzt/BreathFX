using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BreathFX.Audio;
using HarmonyLib;

namespace BreathFX
{
    [BepInPlugin(Guid, "BreathFX", "2.0.0")]
    [BepInDependency("com.eft.effectmanager")]
    public class Plugin : BasePlugin
    {
        public const string Guid = "com.harmonyzt.BreathFX";

        internal static Plugin Instance { get; private set; }
        public static ManualLogSource LOGSource;
        internal new static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("BreathFX");

        private Harmony _harmony;

        public override void Load()
        {
            Instance = this;
            LOGSource = Log;

            Settings.Bind(Config);

            _harmony = new Harmony(Guid);
            _harmony.PatchAll(typeof(Plugin).Assembly);

            LOGSource.LogInfo("BreathFX loaded!");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
            BreathingAudioLoader.Dispose();
        }
    }
}
