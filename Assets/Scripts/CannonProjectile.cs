using UnityEngine;

public class CannonProjectile : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private int lifeTime = 7;
    
    public int Damage => damage;

    private IMovePattern _movePattern;
    private Vector3 _initialPosition;
    private Vector3 _initialVelocity;

    private float _createTime;
        
    public void Initialize(Vector3 initialPosition, Vector3 initialVelocity, IMovePattern movePattern)
    {
        _movePattern = movePattern;
        _initialPosition = initialPosition;
        _initialVelocity = initialVelocity;
    }

    public void Start()
    {
        _createTime = Time.time;
    }

    private void Update()
    {
        transform.position = _movePattern.GetPosition(_createTime, Time.time, _initialPosition, _initialVelocity);
        if (Time.time - _createTime >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var monster = other.gameObject.GetComponent<Monster>();
        if (monster == null)
            return;

        monster.TakeDamage(damage);

        Destroy(gameObject);
    }
}