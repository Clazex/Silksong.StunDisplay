using UnityEngine.UI;

using CUtil = CanvasUtil.CanvasUtil;

namespace StunDisplay;

[RequireComponent(typeof(RectTransform), typeof(Text))]
internal sealed class StunHud : MonoBehaviour {
	private static StunHud? instance = null;
	internal static StunHud Instance => instance != null
		? instance
		: throw new InvalidOperationException("instance not present");

	private static readonly List<EnemyStunInfo> enemies = [];
	private static bool MultiEnemies => enemies.Count > 1;

	internal static void Setup() {
		if (instance != null) {
			Plugin.Logger.LogDebug("HUD already existed");
			return;
		}

		Plugin.Logger.LogDebug("Creating HUD");

		GameObject canvas = CUtil.CreateCanvas(
			RenderMode.ScreenSpaceOverlay,
			new Vector2(1920f, 1080f)
		);
		canvas.name = "Stun Display HUD";
		DontDestroyOnLoad(canvas);

		GameObject textPanel = CUtil.CreateTextPanel(
			canvas,
			"",
			1,
			TextAnchor.LowerCenter,
			new(Vector2.zero, Vector2.zero),
			false
		);
		textPanel.name = "Text Panel";
		textPanel.AddComponent<StunHud>();
	}

	internal static void AddEnemy(HealthManager hm) =>
		Instance.StartCoroutine(AddEnemyCoro(hm));

	private static IEnumerator AddEnemyCoro(HealthManager hm) {
		// Make the initial hiding work
		GameManager gm = GameManager.instance;
		yield return new WaitUntil(() => gm.HasFinishedEnteringScene);
		yield return null;

		enemies.Add(new(hm));
		Plugin.Logger.LogDebug($"Adding enemy: {hm.name}");
		RemoveDeadEnemy();
	}

	private static void RemoveDeadEnemy() =>
		enemies.RemoveAll(i => i.IsDead);


	private RectTransform rt;
	private Text text;

	private void Awake() {
		instance = this;
		rt = GetComponent<RectTransform>();
		text = GetComponent<Text>();
		UpdateStyles();
	}

	private void Update() {
		UpdateStyles();

		GameManager gm = GameManager.UnsafeInstance;
		if (gm == null) {
			enemies.Clear();
			return;
		} else if (gm.IsGamePaused()) {
			return;
		}

		RemoveDeadEnemy();
		StringBuilder sb = new();

		EnemyStunInfo? infoFirst = enemies.FirstOrDefault();
		if (infoFirst != null && !infoFirst.CheckInitialHiding()) {
			infoFirst.BuildString(sb, MultiEnemies);
		}

		foreach (EnemyStunInfo info in enemies.Skip(1)) {
			if (info.CheckInitialHiding()) {
				continue;
			}

			sb.Append('\t');
			info.BuildString(sb, true);
		}

		text.text = sb.ToString();
	}

	private void UpdateStyles() {
		text.alignment = Configs.Location.Value;
		text.fontSize = Configs.FontSize.Value;

		Vector2 size = new Vector2(Screen.width, Screen.height) * 1920f / Screen.width;
		rt.sizeDelta = size - (2 * Configs.Padding.Value * Vector2.one);
	}
}
