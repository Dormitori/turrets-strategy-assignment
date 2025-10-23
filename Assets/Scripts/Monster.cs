using System;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public event Action<Monster> OnDeath;
    
    [SerializeField] private float speed = 10f;
    [SerializeField] private int maxHp = 30;
    [SerializeField] private FlyingShield flyingShieldPrefab;
    
    public int MaxHp => maxHp;
    
    private const float ReachDistance = 0.3f;

    public int Hp { get; set; }

    private Transform _moveTarget;
    private IMovePattern _movePattern;
    private Vector3 _speedVector;

    private float _createTime;
    private Vector3 _initialPosition;

    private bool _shieldEnabled;
    private FlyingShield _flyingShield;

    public void Initialize(Transform moveTarget, IMovePattern movePattern, bool shieldEnabled)
    {
        _moveTarget = moveTarget;
        _movePattern = movePattern;
        _shieldEnabled = shieldEnabled;
    }

    private void Start()
    {
        Hp = maxHp;
        _speedVector = (_moveTarget.transform.position - transform.position).normalized * speed;
        _initialPosition = transform.position;
        _createTime = Time.time;
        
        if (_shieldEnabled)
        {
            _flyingShield = Instantiate(flyingShieldPrefab, transform);
        }
    }

    private void Update()
    {
        if (_moveTarget == null)
            return;

        if (Vector3.Distance(transform.position, _moveTarget.transform.position) <= ReachDistance)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = _movePattern.GetPosition(_createTime, Time.time, _initialPosition, _speedVector);
    }

    public bool IsCoveredByShield(float time, Vector3 shotVector)
    {
        if (!_shieldEnabled) return false;
        
        var xzShotVector = new Vector3(shotVector.x, 0, shotVector.z).normalized;
        
        var t = time - _createTime;
        var currentShieldVector = Quaternion.AngleAxis(t * _flyingShield.AngularSpeed, Vector3.up) * _flyingShield.InitialShieldVector;
        var angle = Vector3.Angle(xzShotVector, currentShieldVector);
        if (angle < _flyingShield.ShieldCoverAngle / 2)
            return true;
        else
            return false;
    }

    public void TakeDamage(int damage)
    {
        Hp -= damage;

        if (Hp <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    public Vector3 GetPositionAtTime(float time)
    {
        return _movePattern.GetPosition(_createTime, time, _initialPosition, _speedVector);
    }

    public void OnDestroy()
    {
        OnDeath?.Invoke(this);
    }
    
    public void OnDrawGizmos()
    {
        if (_flyingShield == null) return;

        var t = Time.time - _createTime;
        var currentShieldVector = Quaternion.AngleAxis(
            t * _flyingShield.AngularSpeed,
            Vector3.up
        ) * _flyingShield.InitialShieldVector;
        currentShieldVector.y = 0f;
        currentShieldVector.Normalize();

        var halfCover = _flyingShield.ShieldCoverAngle * 0.5f;
        var leftRot = Quaternion.AngleAxis(-halfCover, Vector3.up);
        var rightRot = Quaternion.AngleAxis(halfCover, Vector3.up);
        const float radius = 4f;
        var leftLimit = leftRot * currentShieldVector;
        var rightLimit = rightRot * currentShieldVector;

        var center = transform.position;
        var pLeft = center + leftLimit * radius;
        var pRight = center + rightLimit * radius;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(center, pLeft);
        Gizmos.DrawLine(center, pRight);
        Gizmos.DrawLine(pLeft, pRight);
    }
}