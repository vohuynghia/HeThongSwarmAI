using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Power Connection")]
    [SerializeField] private BuildingLifecycle _lifecycle;
    [SerializeField] private GameObject _noPowerIndicator; // Icon tia sét mất điện trên đầu trụ

    [Header("Turret Targeting & Rotation")]
    [SerializeField] private Transform _turretHead;        // Khớp xoay thân trên của tháp súng
    [SerializeField] private float _range = 10f;
    [SerializeField] private float _rotationSpeed = 8f;
    [SerializeField] private LayerMask _enemyLayer;

    [Header("Weapon Settings")]
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _fireRate = 1.0f;       // Giây giữa các phát bắn
    [SerializeField] private float _bulletSpeed = 25f;
    [SerializeField] private float _damage = 20f;

    private Transform _currentTarget;
    private float _nextFireTime;

    private void Awake()
    {
        if (_lifecycle == null)
            _lifecycle = GetComponentInParent<BuildingLifecycle>();

        if (_noPowerIndicator != null)
            _noPowerIndicator.SetActive(false);
    }

    private void Update()
    {
        // 1. Kiểm tra trạng thái cấp điện
        bool isPowered = _lifecycle == null || _lifecycle.IsPowered;

        // Cập nhật icon cảnh báo mất điện
        if (_noPowerIndicator != null)
        {
            _noPowerIndicator.SetActive(!isPowered);
        }

        // Mất điện -> Dừng toàn bộ hoạt động của trụ
        if (!isPowered)
        {
            _currentTarget = null;
            return;
        }

        // 2. Tìm kiếm mục tiêu nếu chưa có hoặc mục tiêu cũ đã bị tiêu diệt / ra khỏi tầm
        FindTarget();

        // 3. Xoay nòng và tấn công
        if (_currentTarget != null)
        {
            RotateTowardsTarget();

            if (Time.time >= _nextFireTime)
            {
                Shoot();
                _nextFireTime = Time.time + _fireRate;
            }
        }
    }

    private void FindTarget()
    {
        if (_currentTarget != null)
        {
            float dist = Vector3.Distance(transform.position, _currentTarget.position);
            if (dist > _range || !_currentTarget.gameObject.activeInHierarchy)
            {
                _currentTarget = null;
            }
        }

        if (_currentTarget == null)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, _range, _enemyLayer);
            float closestDistance = Mathf.Infinity;
            Transform closestEnemy = null;

            foreach (var hit in hits)
            {
                float distanceToEnemy = Vector3.Distance(transform.position, hit.transform.position);
                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }
            }

            _currentTarget = closestEnemy;
        }
    }

    private void RotateTowardsTarget()
    {
        if (_turretHead == null) return;

        Vector3 direction = _currentTarget.position - _turretHead.position;
        direction.y = 0; // Giữ nòng súng xoay ngang theo mặt đất phẳng

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _turretHead.rotation = Quaternion.Slerp(_turretHead.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
    }

    private void Shoot()
    {
        if (_projectilePrefab == null || _firePoint == null) return;

        Vector3 shootDirection = (_currentTarget.position - _firePoint.position).normalized;
        GameObject bullet = Instantiate(_projectilePrefab, _firePoint.position, Quaternion.identity);

        if (bullet.TryGetComponent<Projectile>(out var proj))
        {
            proj.Init(shootDirection, _bulletSpeed, _damage, "Enemy");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _range);
    }
}