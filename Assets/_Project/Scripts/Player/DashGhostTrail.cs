using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashGhostTrail : MonoBehaviour
{
	[Header("Ghost Settings")]
	[Tooltip("Kéo đối tượng PlayerModel (chứa toàn bộ robot) vào đây")]
	[SerializeField] private Transform _modelTransform;
	[SerializeField] private float _ghostLifetime = 0.35f;
	[SerializeField] private float _spawnInterval = 0.04f;
	[SerializeField] private Material _ghostMaterial;

	private bool _isGenerating;

	private void Awake()
	{
		if (_modelTransform == null)
		{
			// Tự động tìm kiếm nếu chưa kéo thả
			_modelTransform = transform.Find("PlayerModel");
			if (_modelTransform == null) _modelTransform = transform;
		}
	}

	public void StartGhostTrail()
	{
		if (_isGenerating) return;
		_isGenerating = true;
		StartCoroutine(SpawnGhostRoutine());
	}

	public void StopGhostTrail()
	{
		_isGenerating = false;
	}

	private IEnumerator SpawnGhostRoutine()
	{
		while (_isGenerating)
		{
			CreateGhost();
			yield return new WaitForSeconds(_spawnInterval);
		}
	}

	private void CreateGhost()
	{
		if (_modelTransform == null) return;

		// 1. NHÂN BẢN trực tiếp toàn bộ PlayerModel hiện tại
		GameObject ghostObj = Instantiate(_modelTransform.gameObject, _modelTransform.position, _modelTransform.rotation);

		// 2. Khóa cứng scale theo đúng scale của nhân vật gốc (Ví dụ: 0.3)
		ghostObj.name = "GhostFrame";
		ghostObj.transform.localScale = _modelTransform.lossyScale;

		// 3. VÔ HIỆU HÓA các thành phần điều khiển, vật lý và âm thanh để tránh lỗi
		// Tắt Animator để "đóng băng" tư thế lướt của robot tại đúng tích tắc đó
		Animator ghostAnimator = ghostObj.GetComponentInChildren<Animator>();
		if (ghostAnimator != null)
		{
			ghostAnimator.enabled = false;
		}

		// Tắt toàn bộ Collider, RigidBody, Script, Particle... trên bản sao
		foreach (var comp in ghostObj.GetComponentsInChildren<Component>())
		{
			if (comp is Transform || comp is Renderer || comp is MeshFilter)
			{
				continue; // Giữ lại những cái cần để hiển thị hình ảnh
			}

			// Tắt hoặc xóa các thành phần phi vật lý khác
			if (comp is Behaviour behaviour) behaviour.enabled = false;
			else if (comp is Collider col) col.enabled = false;
			else if (comp is Rigidbody rb) Destroy(rb);
		}

		// 4. ÁP VẬT LIỆU GHOST LÊN TẤT CẢ CÁC BỘ PHẬN
		List<Material> ghostMaterials = new List<Material>();
		foreach (var ren in ghostObj.GetComponentsInChildren<Renderer>())
		{
			if (ren == null) continue;

			// Thay thế vật liệu mặc định bằng vật liệu bóng mờ (Fade/Translucent)
			if (_ghostMaterial != null)
			{
				Material[] mats = new Material[ren.sharedMaterials.Length];
				for (int i = 0; i < mats.Length; i++)
				{
					mats[i] = _ghostMaterial;
				}
				ren.materials = mats;
			}

			ghostMaterials.AddRange(ren.materials);
		}

		// Tự động hủy đối tượng vệt bóng
		Destroy(ghostObj, _ghostLifetime);

		// Chạy hiệu ứng nhạt dần (Fade out)
		StartCoroutine(FadeGhost(ghostObj, ghostMaterials));
	}

	private IEnumerator FadeGhost(GameObject ghost, List<Material> materials)
	{
		float elapsed = 0f;

		while (elapsed < _ghostLifetime)
		{
			if (ghost == null) yield break;

			elapsed += Time.deltaTime;
			float alpha = Mathf.Lerp(1f, 0f, elapsed / _ghostLifetime);

			foreach (var mat in materials)
			{
				if (mat == null) continue;

				// Đồng bộ độ mờ cho các loại shader khác nhau
				if (mat.HasProperty("_Color"))
				{
					Color col = mat.color;
					col.a = alpha;
					mat.color = col;
				}
				else if (mat.HasProperty("_BaseColor"))
				{
					Color col = mat.GetColor("_BaseColor");
					col.a = alpha;
					mat.SetColor("_BaseColor", col);
				}
			}
			yield return null;
		}
	}
}