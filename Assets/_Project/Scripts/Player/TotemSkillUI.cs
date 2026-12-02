using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TotemSkillUI : MonoBehaviour
{
	[SerializeField] private MiningTotemSkill _totemSkill;
	[SerializeField] private Image _cooldownOverlay; // Image kiểu Filled (Radial 360) phủ lên icon
	[SerializeField] private TextMeshProUGUI _cooldownText;

	private void Start()
	{
		if (_totemSkill == null)
		{
			var player = GameObject.FindGameObjectWithTag("Player");
			if (player != null) _totemSkill = player.GetComponent<MiningTotemSkill>();
		}
	}

	private void Update()
	{
		if (_totemSkill == null) return;

		float remain = _totemSkill.CooldownRemaining;
		float duration = _totemSkill.CooldownDuration;

		if (remain > 0f && duration > 0f)
		{
			if (_cooldownOverlay != null)
				_cooldownOverlay.fillAmount = remain / duration;

			if (_cooldownText != null)
				_cooldownText.text = $"{remain:F1}s";
		}
		else
		{
			if (_cooldownOverlay != null)
				_cooldownOverlay.fillAmount = 0f;

			if (_cooldownText != null)
				_cooldownText.text = "";
		}
	}
}