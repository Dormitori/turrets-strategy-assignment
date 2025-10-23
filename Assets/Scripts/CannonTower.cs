using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CannonTower : MonoBehaviour
{
    [SerializeField] private float shootInterval = 0.5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float projectileSpeed = 10f;
    
    [SerializeField] private CannonProjectile projectilePrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform cannonHub;
    [SerializeField] private Transform cannonBarrel;
    
    public CannonProjectile ProjectilePrefab => projectilePrefab;
    public Transform CannonBarrel => cannonBarrel;
    
    private IMovePattern _projectileMovePattern;
    public (float, Vector3)? CurrentShot;
    private bool _isShooting;
    
    void Update()
    {
        if (CurrentShot == default) return;
        if (Time.time >= CurrentShot.Value.Item1 && !_isShooting)
        {
            StartCoroutine(Shoot());
            _isShooting = true;
        }
    }

    public void SetProjectileMovePattern(IMovePattern projectileMovePattern)
    {
        _projectileMovePattern = projectileMovePattern;
    }

    public (float?, Vector3?) GetTimeAndVelocityToHitTarget(Vector3 hitPoint)
    {
        return _projectileMovePattern.GetTimeAndVelocityToHitTarget(projectileSpeed, shootPoint.position, hitPoint);
    }

    public float GetTimeToRotateCannon(Vector3 initialVector, Vector3 targetVector)
    {
        var angle = Vector3.Angle(initialVector, targetVector);
        return angle / rotationSpeed;
    }

    public void SetCurrentShot(float time, Vector3 velocityVector)
    {
        RotateCannon(velocityVector);
        CurrentShot = (time, velocityVector);
    }

    private IEnumerator Shoot()
    {
        
        var projectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        projectile.Initialize(shootPoint.position, CurrentShot.Value.Item2, _projectileMovePattern);
        var waitForSeconds = new WaitForSeconds(shootInterval);
        yield return waitForSeconds;
        CurrentShot = null;
        _isShooting = false;
    }

    private void RotateCannon(Vector3 targetVector)
    {
        var animationDuration = GetTimeToRotateCannon(cannonBarrel.forward, targetVector);
        
        var lateralVector = new Vector3(targetVector.x, 0, targetVector.z).normalized;
        var targetHubRotation = Quaternion.LookRotation(lateralVector, Vector3.up);
        var targetBarrelRotation = Quaternion.LookRotation(targetVector.normalized, Vector3.up);
        cannonHub.DORotateQuaternion(targetHubRotation, animationDuration);
        cannonBarrel.DORotateQuaternion(targetBarrelRotation, animationDuration);
    }
}