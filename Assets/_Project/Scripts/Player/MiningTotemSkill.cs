using UnityEngine;

public class MiningTotemSkill : MonoBehaviour
{
	[Header("Skill Settings")]
	[SerializeField] private KeyCode _skillKey = KeyCode.Q;
	[SerializeField] private GameObject _totemPrefab;
	[SerializeField] private LayerMask _groundLayer;
	[SerializeField] private float _mouseSearchRadius = 4.5f;
	[SerializeField] private float _playerSearchRadius = 8f;
	[SerializeField] private float _cooldown = 10f;

	private float _cooldownTimer;
	private Camera _mainCam;
	private Transform _actualPlayerTransform;

	public float CooldownRemaining => Mathf.Max(0f, _cooldownTimer);
	public float CooldownDuration => _cooldown;

	private void Awake()
	{
		_mainCam = Camera.main;
		var rb = GetComponentInChildren<Rigidbody>();
		_actualPlayerTransform = rb != null ? rb.transform : transform;
	}

	private void Update()
	{
		if (_cooldownTimer > 0f)
			_cooldownTimer -= Time.deltaTime;

		if (Input.GetKeyDown(_skillKey))
			TrySummonTotem();
	}

	public void TrySummonTotem()
	{
		if (_cooldownTimer > 0f)
		{
			Debug.Log($"[MiningTotemSkill] Đang hồi chiêu: {_cooldownTimer:F1}s");
			return;
		}

		ResourceDeposit targetDeposit = null;

		// 1. Ưu tiên tìm vỉa quặng tại vị trí con trỏ chuột
		if (_mainCam != null)
		{
			Ray ray = _mainCam.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out RaycastHit hit, 200f, _groundLayer))
			{
				targetDeposit = ResourceDeposit.FindDepositAt(hit.point, _mouseSearchRadius);
			}
		}

		// 2. Nếu chuột không chỉ vào quặng, tìm quặng gần vị trí Mecha đứng
		if (targetDeposit == null)
		{
			targetDeposit = ResourceDeposit.FindDepositAt(_actualPlayerTransform.position, _playerSearchRadius);
		}

		if (targetDeposit == null)
		{
			Debug.Log("[MiningTotemSkill] Không có vỉa tài nguyên nào tại vị trí chuột hoặc quanh Mecha!");
			return;
		}

		if (_totemPrefab != null)
		{
			Vector3 spawnPos = targetDeposit.transform.position + Vector3.up * 2.2f;
			GameObject totemObj = Instantiate(_totemPrefab, spawnPos, Quaternion.identity);
			if (totemObj.TryGetComponent<MiningTotem>(out var totem))
				totem.Init(targetDeposit);

			_cooldownTimer = _cooldown;
			Debug.Log($"[MiningTotemSkill] Triệu hồi Drone khai thác {targetDeposit.ResourceType}!");
		}
	}
}