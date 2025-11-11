using TeamCherry.Localization;

namespace StunDisplay;

internal static partial class Lang {
	private static string Get(string key) => Language.Get(key, $"Mods.{Plugin.Id}");

	internal static string Colon => Get(nameof(Colon));
	internal static string Stun => Get(nameof(Stun));
	internal static string Combo => Get(nameof(Combo));
	internal static string StunStateStunned => Get(nameof(StunStateStunned));
	internal static string StunStateDisabled => Get(nameof(StunStateDisabled));
}
