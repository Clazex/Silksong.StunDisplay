using BepInEx.Configuration;

namespace StunDisplay;

internal static class Configs {
	internal static ConfigEntry<TextAnchor> Location { get; private set; } = null!;
	internal static ConfigEntry<int> FontSize { get; private set; } = null!;
	internal static ConfigEntry<float> Padding { get; private set; } = null!;

	internal static void Bind(ConfigFile config) {
		Location = config.Bind(
			"Style",
			nameof(Location),
			TextAnchor.LowerCenter,
			"Location of the text"
		);
		FontSize = config.Bind(
			"Style",
			nameof(FontSize),
			24,
			new ConfigDescription(
				"Font size",
				new AcceptableValueRange<int>(1, 48)
			)
		);
		Padding = config.Bind(
			"Style",
			nameof(Padding),
			10f,
			new ConfigDescription(
				"Padding",
				new AcceptableValueRange<float>(0, 40)
			)
		);
	}
}
