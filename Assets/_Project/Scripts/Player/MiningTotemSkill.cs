using UnityEngine;

public class MiningTotemSkill : MonoBehaviour
{
	[Header("Skill Settings")]
	[SerializeField] private KeyCode _skillKey = KeyCode.Q;
	[SerializeField] private GameObject _totemPrefab;
	[SerializeField] private float _searchRadius = 5f;
	[SerializeField] private float _cooldown = 10f;

	private float _cooldownTimer;

	public float CooldownRemaining => Mathf.Max(0f, _cooldownTimer);
	public float CooldownDuration => _cooldown;

	private void Update()
	{
		if (_cooldownTimer > 0f)
			_cooldownTimer -= Time.deltaTime;

		if (Input.GetKeyDown(_skillKey))
		{
			TrySummonTotem();
		}
	}

	public void TrySummonTotem()
	{
		if (_cooldownTimer > 0f)
		{
			Debug.Log($"[MiningTotemSkill] Đang hồi chiêu: {_cooldownTimer:F1}s");
			return;
		}

		// Tìm vỉa quặng bất kỳ (Carbonium hoặc Metal) gần Mecha
		ResourceDeposit nearestDeposit = ResourceDeposit.FindDepositAt(transform.position, _searchRadius);
		if (nearestDeposit == null)
		{
			Debug.Log("[MiningTotemSkill] Không có vỉa tài nguyên nào trong tầm để đặt Totem!");
			return;
		}

		if (_totemPrefab != null)
		{
			// Triệu hồi Totem ngay bên cạnh vỉa quặng (lệch về phía Mecha 1.2m để không đè tâm quặng)
			Vector3 dirToPlayer = (transform.position - nearestDeposit.transform.position).normalized;
			if (dirToPlayer == Vector3.zero) dirToPlayer = Vector3.back;
			Vector3 spawnPos = nearestDeposit.transform.position + Vector3.up * 2.2f;

			GameObject totemObj = Instantiate(_totemPrefab, spawnPos, Quaternion.identity);
			if (totemObj.TryGetComponent<MiningTotem>(out var totem))
			{
				totem.Init(nearestDeposit);
			}

			_cooldownTimer = _cooldown;
			Debug.Log($"[MiningTotemSkill] Triệu hồi Totem khai thác {nearestDeposit.ResourceType}!");
		}
	}
}