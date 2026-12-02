using UnityEngine;

public class MiningTotem : MonoBehaviour
{
    [Header("Mining Stats")]
    [SerializeField] private float _duration = 15f;
    [SerializeField] private int _extractPerSecond = 10;
    [SerializeField] private LineRenderer _miningBeam;

    [Header("Drone Hover & Orbit")]
    [SerializeField] private float _hoverHeight = 2.2f;
    [SerializeField] private float _orbitRadius = 1.4f;
    [SerializeField] private float _orbitSpeed = 90f; // Độ/giây
    [SerializeField, Range(-45f, 45f)] private float _tiltAngle = 20f; // Góc chúi mũi xuống quặng
    [SerializeField, Range(-45f, 45f)] private float _bankAngle = 15f; // Góc nghiêng cánh khi lượn vòng tròn

    private ResourceDeposit _targetDeposit;
    private float _lifeTimer;
    private float _tickTimer;
    private float _currentAngle;

    public void Init(ResourceDeposit deposit)
    {
        _targetDeposit = deposit;
        _currentAngle = Random.Range(0f, 360f);
        UpdateDronePosition();
    }

    private void Update()
    {
        _lifeTimer += Time.deltaTime;
        if (_lifeTimer >= _duration || _targetDeposit == null || _targetDeposit.IsDepleted)
        {
            Destroy(gameObject);
            return;
        }

        // Bay lượn vòng tròn phía trên vỉa quặng
        _currentAngle += _orbitSpeed * Time.deltaTime;
        UpdateDronePosition();

        // Hút tài nguyên mỗi giây
        _tickTimer += Time.deltaTime;
        if (_tickTimer >= 1f)
        {
            _tickTimer -= 1f;
            int extracted = _targetDeposit.Extract(_extractPerSecond);
            if (extracted > 0 && ResourceManager.Instance != null)
            {
                ResourceManager.Instance.Add(_targetDeposit.ResourceType, extracted);
            }
        }
    }

    private void UpdateDronePosition()
    {
        if (_targetDeposit == null) return;

        float rad = _currentAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(rad) * _orbitRadius, _hoverHeight, Mathf.Sin(rad) * _orbitRadius);
        transform.position = _targetDeposit.transform.position + offset;

        // Hướng mặt Drone nhìn ngang vào tâm vỉa quặng, sau đó cộng thêm góc chúi mũi (_tiltAngle) và nghiêng cánh (_bankAngle)
        Vector3 flatLookTarget = new Vector3(_targetDeposit.transform.position.x, transform.position.y, _targetDeposit.transform.position.z);
        Quaternion baseRotation = Quaternion.LookRotation(flatLookTarget - transform.position);
        transform.rotation = baseRotation * Quaternion.Euler(_tiltAngle, 0f, _bankAngle);

        if (_miningBeam != null)
        {
            Vector3 beamTarget = _targetDeposit.transform.position + Vector3.up * 0.4f;
            _miningBeam.positionCount = 2;
            _miningBeam.SetPosition(0, transform.position);
            _miningBeam.SetPosition(1, beamTarget);
        }
    }
}