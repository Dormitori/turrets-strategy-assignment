using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;


public class CannonTowersShootingManager : MonoBehaviour
{
    [SerializeField] private float forwardSimulationTimeLimit = 5f;
    [SerializeField] private float forwardSimulationTimeDelta = 0.1f;
    private List<Monster> _monsters = new();
    private List<CannonTower> _cannonTowers;

    private Dictionary<CannonTower, HashSet<Monster>> _cannonToUnreachableMonsters = new();
    private Dictionary<Monster, int> _monsterToHp = new();


    public void Initialize(List<CannonTower> cannonTowers)
    {
        _cannonTowers = cannonTowers;

        foreach (var cannonTower in _cannonTowers)
        {
            _cannonToUnreachableMonsters.Add(cannonTower, new HashSet<Monster>());
        }
    }

    public void Update()
    {
        AssignShotsToCannonTowers();
    }

    public void RemoveMonster(Monster monster)
    {
        _monsters.Remove(monster);
        _monsterToHp.Remove(monster);

        foreach (HashSet<Monster> set in _cannonToUnreachableMonsters.Values)
            set.Remove(monster);

        monster.OnDeath -= RemoveMonster;
    }

    public void RegisterMonster(Monster monster)
    {
        _monsters.Add(monster);
        _monsterToHp.Add(monster, monster.MaxHp);
        monster.OnDeath += RemoveMonster;
    }

    public void ResetManager()
    {
        foreach (var cannonTower in _cannonTowers)
        {
            cannonTower.CurrentShot = null;
        }
    }

    private void AssignShotsToCannonTowers()
    {
        if (_monsters.Count == 0) return;

        foreach (var cannonTower in _cannonTowers)
        {
            if (cannonTower.CurrentShot != null) continue;
            var currentMonster = PickMonster(cannonTower);
            if (!currentMonster) return;

            var (time, velocityVector) = GetTimeAndVelocityToHitMonster(cannonTower, currentMonster);
            if (time == null)
            {
                _cannonToUnreachableMonsters[cannonTower].Add(currentMonster);
                continue;
            }

            cannonTower.SetCurrentShot(time.Value, velocityVector.Value);

            _monsterToHp[currentMonster] -= cannonTower.ProjectilePrefab.Damage;
        }
    }

    [CanBeNull]
    private Monster PickMonster(CannonTower cannonTower)
    {
        var unreachableMonsters = _cannonToUnreachableMonsters[cannonTower];
        return _monsters.FirstOrDefault(monster => _monsterToHp[monster] > 0 && !unreachableMonsters.Contains(monster));
    }

    private (float?, Vector3?) GetTimeAndVelocityToHitMonster(
        CannonTower cannonTower,
        Monster monster
    )
    {
        var currentShootingVector = cannonTower.CannonBarrel.forward;
        var timeSearchLimit = Time.time + forwardSimulationTimeLimit;
        (float?, Vector3?) desperationShot = (null, null); 
        
        for (var t = Time.time; t < timeSearchLimit; t += forwardSimulationTimeDelta)
        {
            var monsterPosition = monster.GetPositionAtTime(t);

            var shootingVector = cannonTower.transform.position - monsterPosition;
            if (monster.IsCoveredByShield(t, shootingVector))
                continue;

            var (timeToHit, velocityVector) = cannonTower.GetTimeAndVelocityToHitTarget(monsterPosition);
            if (timeToHit == null) continue;
            
            var timeToRotateCannon = cannonTower.GetTimeToRotateCannon(currentShootingVector, velocityVector.Value);
            if (t - timeToHit >= Time.time)
            {
                desperationShot = (timeToHit.Value, velocityVector.Value);
            }
            if (t - timeToHit.Value - timeToRotateCannon >= Time.time)
                return (t - timeToHit.Value, velocityVector.Value);
        }

        if (desperationShot.Item1 != null)
        {
            return desperationShot;
        }

        return (null, null);
    }
}