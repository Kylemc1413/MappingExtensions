using System.Linq;
using UnityEngine.SceneManagement;
using HarmonyLib;
using IPA;
using IPA.Loader;
using IPA.Logging;

namespace MappingExtensions
{
    [Plugin(RuntimeOptions.DynamicInit)]
    public class Plugin
    {
        private readonly PluginMetadata _metadata;
        private readonly Harmony _harmony;

        // Mono inlines tiny methods, and patching compiles methods: patch tiny ones first so none is inlined unpatched.
        internal const string InlinablePatches = "Inlinable";

        internal static Logger Log { get; private set; } = null!;
        internal static bool active;

        [Init]
        public Plugin(Logger logger, PluginMetadata metadata)
        {
            Log = logger;
            _metadata = metadata;
            _harmony = new Harmony("com.kyle1413.BeatSaber.MappingExtensions");
        }

        [OnEnable]
        public void OnEnable()
        {
            SongCore.Collections.RegisterCapability("Mapping Extensions");
            SongCore.Collections.RegisterCapability("Mapping Extensions-Precision Placement");
            SongCore.Collections.RegisterCapability("Mapping Extensions-Extra Note Angles");
            SongCore.Collections.RegisterCapability("Mapping Extensions-More Lanes");
            _harmony.PatchCategory(_metadata.Assembly, InlinablePatches);
            _harmony.PatchAllUncategorized(_metadata.Assembly);
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
        }

        [OnDisable]
        public void OnDisable()
        {
            SongCore.Collections.DeregisterCapability("Mapping Extensions");
            SongCore.Collections.DeregisterCapability("Mapping Extensions-Precision Placement");
            SongCore.Collections.DeregisterCapability("Mapping Extensions-Extra Note Angles");
            SongCore.Collections.DeregisterCapability("Mapping Extensions-More Lanes");
            _harmony.UnpatchSelf();
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
        }

        private static void OnActiveSceneChanged(Scene previousScene, Scene newScene)
        {
            var newSceneName = newScene.name;
            if (newSceneName == BS_Utils.SceneNames.Menu)
            {
                active = false;
            }
            else if (newSceneName == BS_Utils.SceneNames.Game)
            {
                CheckActivation();
            }
        }

        private static void CheckActivation()
        {
            if (!BS_Utils.Plugin.LevelData.IsSet)
            {
                active = false;
                return;
            }

            var gameplayCoreSceneSetupData = BS_Utils.Plugin.LevelData.GameplayCoreSceneSetupData;
            var difficultyData = SongCore.Collections.GetCustomLevelSongDifficultyData(gameplayCoreSceneSetupData.beatmapKey);
            if (difficultyData != null && difficultyData.additionalDifficultyData._requirements.Contains("Mapping Extensions"))
            {
                active = true;
            }
        }

        public static void ForceActivateForSong()
        {
            active = true;
        }
    }
}
