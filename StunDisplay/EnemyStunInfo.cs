using System.Globalization;

using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using TeamCherry.Localization;

namespace StunDisplay;

internal sealed class EnemyStunInfo {
	private readonly HealthManager hm;
	private readonly Fsm stunFsm;
	private bool initialHiding = true; // Make it hidden before becoming hittable

	private readonly FsmFloat hit = 0;
	private readonly int max = 0;

	private readonly int comboMax = 0;
	private readonly float comboTime = 0;
	private readonly Wait comboWait;
	private readonly bool hasComboBonus = true;

	private readonly LocalisedString? name = null;

	private StunState State => stunFsm.ActiveStateName switch {
		"In Combo" or "Continue Combo" => StunState.InCombo,
		"Stun" or "Dazed Effect" or "Stunned" or "Quick End" or "Stun End" => StunState.Stunned,
		"Stop Daze Effect 2" or "Stop" or "Unstun Increment" or "Stop Daze Effect 3" or "Reset" => StunState.Disabled,
		_ => StunState.Idle
	};

	private float ComboTimeLeft => State == StunState.InCombo ? comboTime - comboWait.timer : 0;

	internal bool IsDead => hm == null || hm.isDead;

	internal EnemyStunInfo(HealthManager hm) {
		this.hm = hm;
		stunFsm = hm.stunControlFsm.Fsm;
		FsmVariables vars = stunFsm.Variables;

		hit = vars.GetFsmFloat("Hits Total");
		max = vars.GetFsmInt("Stun Hit Max").Value;

		comboMax = vars.GetFsmInt("Stun Combo").Value;
		comboTime = vars.GetFsmFloat("Combo Time").Value;
		comboWait = (Wait) stunFsm.GetState("In Combo").Actions[4];
		hasComboBonus = comboMax != max;

		if (hm.enemyDeathEffects != null && hm.enemyDeathEffects.journalRecord != null) {
			name = hm.enemyDeathEffects.journalRecord.DisplayName;
		}
	}

	internal bool CheckInitialHiding() {
		if (!initialHiding) {
			return false;
		}

		if (!hm.IsInvincible) {
			return initialHiding = false;
		}

		return true;
	}

	internal StringBuilder BuildString(StringBuilder sb, bool includeName = false) {
		if (includeName) {
			sb.Append(name.HasValue ? name.Value.ToString() : hm.name)
				.Append(' ');
		}

		sb.Append(Lang.Stun)
			.Append(Lang.Colon)
			.AppendFormat("{0:F2}", hit)
			.Append('/')
			.Append(max);

		if (hasComboBonus) {
			sb.Append(' ')
				.Append(Lang.Combo)
				.Append(Lang.Colon)
				.Append(comboMax)
				.Append(' ')
				.AppendFormat("{0:F2}", ComboTimeLeft)
				.Append('/')
				.Append(comboTime);
		}

		switch (State) {
			case StunState.Stunned:
				sb.Append(Lang.StunStateStunned);
				break;
			case StunState.Disabled:
				sb.Append(Lang.StunStateDisabled);
				break;
		}

		return sb;
	}

	public override string ToString() =>
		BuildString(new(), true).ToString();
}
