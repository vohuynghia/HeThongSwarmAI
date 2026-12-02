using UnityEngine;

public class ResourceCollector : MonoBehaviour
{
	private PlacedBuildingInfo _info;
	private ResourceDeposit _boundDeposit;
	private float _tickTimer;
	private bool _isRegisteredToHUD;

	private void Awake()
	{
		_info = GetComponent<PlacedBuildingInfo>();
	}

	private void OnEnable()
	{
		if (_info == null || _info.Data == null) return;

		// Tìm và khóa vỉa quặng bên dưới máy khai thác
		if (_boundDeposit == null)
		{
			_boundDeposit = ResourceDeposit.FindDepositAt(transform.position, 3.5f, _info.Data.TargetResourceType, false);
			if (_boundDeposit != null)
				_boundDeposit.IsOccupiedByMiner = true;
		}

		// Báo cho ResourceManager cộng tốc độ sản xuất lên HUD (+15 ↑)
		if (!_isRegisteredToHUD && ResourceManager.Instance != null)
		{
			ResourceManager.Instance.ModifyRates(_info.Data.TargetResourceType, _info.Data.MiningRatePerSecond, 0);
			_isRegisteredToHUD = true;
		}
	}

	private void OnDisable()
	{
		// Khi mất điện hoặc bị phá hủy -> trừ tốc độ sản xuất trên HUD
		if (_isRegisteredToHUD && _info != null && _info.Data != null && ResourceManager.Instance != null)
		{
			ResourceManager.Instance.ModifyRates(_info.Data.TargetResourceType, -_info.Data.MiningRatePerSecond, 0);
			_isRegisteredToHUD = false;
		}
	}

	private void OnDestroy()
	{
		if (_boundDeposit != null)
			_boundDeposit.IsOccupiedByMiner = false;
	}

	private void Update()
	{
		if (_info == null || _info.Data == null) return;

		// Nếu máy yêu cầu vỉa quặng mà quặng đã cạn -> tự tắt khai thác
		if (_info.Data.RequiresDeposit && (_boundDeposit == null || _boundDeposit.IsDepleted))
		{
			enabled = false;
			return;
		}

		_tickTimer += Time.deltaTime;
		if (_tickTimer >= 1f)
		{
			_tickTimer -= 1f;
			int rate = _info.Data.MiningRatePerSecond;

			if (_boundDeposit != null)
			{
				// Rút quặng từ vỉa (ResourceManager đã tự cộng theo rate ở Update, nhưng nếu quặng sắp cạn thì điều chỉnh)
				int actual = _boundDeposit.Extract(rate);
				if (actual < rate && _boundDeposit.IsDepleted)
				{
					enabled = false;
				}
			}
		}
	}
}