using BepInEx;
using BepInEx.Logging;

using HarmonyLib;

namespace StunDisplay;

[BepInAutoPlugin(id: "dev.clazex.stundisplay")]
[BepInDependency("org.silksong-modding.i18n")]
[BepInDependency("io.github.flibber-hk.canvasutil")]
public sealed partial class StunDisplayPlugin : BaseUnityPlugin {
	public static StunDisplayPlugin Instance { get; private set; } = null!;
	internal static new ManualLogSource Logger { get; private set; } = null!;
	private Harmony Harmony { get; } = new(Id);

	private void Awake() {
		Instance = this;
		Logger = base.Logger;

		Configs.Bind(Config);
		Harmony.PatchAll(typeof(StunDisplayPlugin));

		Logger.LogInfo($"Plugin {Name} ({Id}) v{Version} has loaded!");
	}

	private void OnDestroy() {
#if !DEBUG
		Logger.LogWarning("Unloading in release build");
#endif
		Harmony.UnpatchSelf();
		Logger.LogInfo($"Plugin {Name} ({Id}) v{Version} has unloaded!");
	}

	[HarmonyPatch(typeof(HeroController), nameof(HeroController.Start))]
	[HarmonyWrapSafe]
	[HarmonyPostfix]
	private static void Setup() =>
		StunHud.Setup();

	[HarmonyPatch(typeof(HealthManager), nameof(HealthManager.Start))]
	[HarmonyWrapSafe]
	[HarmonyPostfix]
	private static void AddEnemy(HealthManager __instance) {
		if (__instance.isDead || !__instance.stunControlFsm) {
			return;
		}

		StunHud.AddEnemy(__instance);
	}
}
