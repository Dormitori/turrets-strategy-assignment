using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [Header("Конфиг")]
    [SerializeField] private Vector3 gravity = new(0, -20f, 0);
    [SerializeField] private float monsterAcceleration = 10f;
    [SerializeField] private List<Transform> splinePoints;
    [SerializeField] private float splineMovementDuration = 10f;
    
    [SerializeField] private float circleAngularSpeed = 10f;
    [SerializeField] private Transform circleCenter;
    
    [Header("Объекты")]
    [SerializeField] private Transform moveTarget;
    [SerializeField] private Spawner spawner;
    [SerializeField] private List<CannonTower> cannonTowers;
    [SerializeField] private CannonTowersShootingManager cannonTowersShootingManager;
    
    private StraightMovePattern _constantSpeedStraightMovePattern;
    private AccelerationMovePattern _constantAccelerationStraightMovePattern;
    private AccelerationMovePattern _parabolicMovePattern;
    private SplineMovePattern _splineMovePattern;
    private CircleMovePattern _circleMovePattern;
    
    private void Awake()
    {
        _constantSpeedStraightMovePattern = new StraightMovePattern();
        var accelerationVector = (moveTarget.position - spawner.transform.position).normalized * monsterAcceleration;
        _constantAccelerationStraightMovePattern = new AccelerationMovePattern(accelerationVector);
        _parabolicMovePattern = new AccelerationMovePattern(gravity);
        _splineMovePattern = new SplineMovePattern(
            splinePoints.Select(t => t.position).ToList(), splineMovementDuration
            );
        _circleMovePattern = new CircleMovePattern(
            circleCenter.position, spawner.transform.position, circleAngularSpeed
            );
        
        foreach (var cannonTower in cannonTowers)
        {
            cannonTower.SetProjectileMovePattern(_constantSpeedStraightMovePattern);
        }

        cannonTowersShootingManager.Initialize(cannonTowers);
        
        spawner.Instantiate(cannonTowersShootingManager);
        spawner.SetMovePattern(_constantSpeedStraightMovePattern);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            SetProjectileMovePatternOnCannons(cannonTowers, _constantSpeedStraightMovePattern);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            SetProjectileMovePatternOnCannons(cannonTowers, _parabolicMovePattern);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            SetMonsterMovePattern(_constantSpeedStraightMovePattern);
        }
        
        if (Input.GetKeyDown(KeyCode.S))
        {
            SetMonsterMovePattern(_constantAccelerationStraightMovePattern);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            SetMonsterMovePattern(_splineMovePattern);
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            SetMonsterMovePattern(_circleMovePattern);
        }
        
        if (Input.GetKeyDown(KeyCode.G))
        {
            spawner.ToggleShield();
            cannonTowersShootingManager.ResetManager();
        }
    }

    private void SetMonsterMovePattern(IMovePattern movePattern)
    {
        spawner.RemoveAllMonsters();
        cannonTowersShootingManager.ResetManager();
        spawner.SetMovePattern(movePattern);
    }

    private void SetProjectileMovePatternOnCannons(List<CannonTower> cannonTowers, IMovePattern firePattern)
    {
        foreach (var cannonTower in cannonTowers)
        {
            cannonTower.SetProjectileMovePattern(firePattern);
        }
        cannonTowersShootingManager.ResetManager();
    }
}