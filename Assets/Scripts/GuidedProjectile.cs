using UnityEngine;

public class GuidedProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 0.2f;
    [SerializeField] private int damage = 10;
    
    public GameObject Target { get; set; }

    private void Update()
    {
        if (Target == null)
        {
            Destroy(gameObject);
            return;
        }

        var translation = Target.transform.position - transform.position;
        if (translation.magnitude > speed)
        {
            translation = translation.normalized * speed;
        }

        transform.Translate(translation);
    }

    private void OnTriggerEnter(Collider other)
    {
        var monster = other.gameObject.GetComponent<Monster>();
        if (monster == null)
            return;

        monster.Hp -= damage;
        if (monster.Hp <= 0)
        {
            Destroy(monster.gameObject);
        }

        Destroy(gameObject);
    }
}