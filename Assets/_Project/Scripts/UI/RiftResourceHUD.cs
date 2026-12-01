using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RiftResourceHUD : MonoBehaviour
{
	[System.Serializable]
	public class PrimaryRowUI
	{
		public TextMeshProUGUI NetText;     // +964 ↑ (Để trống với Chip_Row)
		public TextMeshProUGUI FlowText;    // 2672/1708 (Để trống với Chip_Row)
		public TextMeshProUGUI StorageText; // 8/72 hoặc 10.5K/403.6K
		public RectTransform FillBar;       // Kéo đối tượng Fillbar
		public Image FillBarImage;          // Kéo chính đối tượng Fillbar đó
	}

	[System.Serializable]
	public class CompactCellUI
	{
		public ResourceType Type;
		public TextMeshProUGUI AmountText;
	}

	[Header("Top Primary Rows")]
	[SerializeField] private PrimaryRowUI _chipRow;      
	[SerializeField] private PrimaryRowUI _energyRow;
	[SerializeField] private PrimaryRowUI _carboniumRow;
	[SerializeField] private PrimaryRowUI _metalRow;

	[Header("Bottom 2-Column Grid Cells")]
	[SerializeField] private List<CompactCellUI> _compactCells = new();

	private readonly Dictionary<ResourceType, CompactCellUI> _cellLookup = new();

	private void Awake()
	{
		foreach (var cell in _compactCells)
		{
			if (cell != null && cell.AmountText != null)
				_cellLookup[cell.Type] = cell;
		}
	}

	private void OnEnable()
	{
		EventBus.Subscribe<EnergyGridChangedEvent>(OnEnergyChanged);
		EventBus.Subscribe<ResourceChangedEvent>(OnResourceChanged);
	}

	private void OnDisable()
	{
		EventBus.Unsubscribe<EnergyGridChangedEvent>(OnEnergyChanged);
		EventBus.Unsubscribe<ResourceChangedEvent>(OnResourceChanged);
	}

	private void OnEnergyChanged(EnergyGridChangedEvent e)
	{
		UpdatePrimaryRow(_energyRow, e.Production, e.Consumption, e.CurrentStorage, e.MaxStorage);
	}

	private void OnResourceChanged(ResourceChangedEvent e)
	{
		if (!System.Enum.TryParse(e.ResourceType, out ResourceType type)) return;

		// Cập nhật Chip_Row (đổi ResourceType.Chip thành tên Enum tương ứng trong code của bạn)
		if (type == ResourceType.Chip)
		{
			UpdatePrimaryRow(_chipRow, 0, 0, e.NewAmount, e.MaxStorage);
		}
		else if (type == ResourceType.Carbonium)
		{
			UpdatePrimaryRow(_carboniumRow, e.Production, e.Consumption, e.NewAmount, e.MaxStorage);
		}
		else if (type == ResourceType.Metal)
		{
			UpdatePrimaryRow(_metalRow, e.Production, e.Consumption, e.NewAmount, e.MaxStorage);
		}
		else if (_cellLookup.TryGetValue(type, out var cell) && cell.AmountText != null)
		{
			cell.AmountText.text = $"{FormatNumber(e.NewAmount)}/{FormatNumber(e.MaxStorage)}";
		}
	}

	private void UpdatePrimaryRow(PrimaryRowUI row, int prod, int cons, float current, float max)
	{
		if (row == null) return;

		int net = prod - cons;

		if (row.NetText != null)
		{
			if (net > 0)
			{
				row.NetText.text = $"+{FormatNumber(net)} ↑";
				row.NetText.color = new Color32(76, 217, 100, 255);
			}
			else if (net < 0)
			{
				row.NetText.text = $"{FormatNumber(net)} ↓";
				row.NetText.color = new Color32(255, 69, 58, 255);
			}
			else
			{
				row.NetText.text = "0";
				row.NetText.color = Color.white;
			}
		}

		if (row.FlowText != null)
		{
			row.FlowText.text = $"<color=#4CD964>{FormatNumber(prod)}</color>/<color=#FF453A>{FormatNumber(cons)}</color>";
		}

		if (row.StorageText != null)
		{
			row.StorageText.text = $"{FormatNumber(current)}/{FormatNumber(max)}";
		}

		float ratio = (max > 0f) ? Mathf.Clamp01(current / max) : 0f;
		if (row.FillBar != null)
		{
			row.FillBar.anchorMin = new Vector2(1f - ratio, 0f);
			row.FillBar.anchorMax = Vector2.one;
			row.FillBar.offsetMin = Vector2.zero;
			row.FillBar.offsetMax = Vector2.zero;
		}

		if (row.FillBarImage != null)
		{
			row.FillBarImage.color = (net < 0 && ratio < 0.15f)
				? new Color32(255, 69, 58, 255)
				: new Color32(255, 195, 0, 255);
		}
	}

	private string FormatNumber(float num)
	{
		if (Mathf.Abs(num) >= 1000f)
			return (num / 1000f).ToString("0.#") + "K";
		return Mathf.RoundToInt(num).ToString();
	}
}