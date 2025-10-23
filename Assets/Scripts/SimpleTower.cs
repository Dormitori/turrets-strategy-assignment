using UnityEngine;

public class SimpleTower : MonoBehaviour
{
    [SerializeField] private float shootInterval = 0.5f;
    [SerializeField] private float range = 4f;
    [SerializeField] private GameObject projectilePrefab;

    private float _lastShotTime = -0.5f;

    void Update()
    {
        if (projectilePrefab == null)
            return;

        foreach (var monster in FindObjectsOfType<Monster>())
        {
            if (Vector3.Distance(transform.position, monster.transform.position) > range)
                continue;

            if (_lastShotTime + shootInterval > Time.time)
                continue;

            // shot
            var projectile =
                Instantiate(projectilePrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
            var projectileBeh = projectile.GetComponent<GuidedProjectile>();
            projectileBeh.Target = monster.gameObject;

            _lastShotTime = Time.time;
        }
    }
}