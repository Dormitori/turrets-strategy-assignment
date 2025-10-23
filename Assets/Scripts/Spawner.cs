using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float interval = 3;
    [SerializeField] private Transform moveTarget;
    [SerializeField] private GameObject monsterPrefab;

    private float _lastSpawn = -1;
    private CannonTowersShootingManager _shootingManager;
    private IMovePattern _movePattern;
    private List<Monster> _monsters = new();
    private bool _shieldEnabled;
    
    public void Instantiate(CannonTowersShootingManager shootingManager)
    {
        _shootingManager = shootingManager;
    }
    
    void Update()
    {
        if (Time.time > _lastSpawn + interval)
        {
            var newMonster = Instantiate(monsterPrefab, transform.position, Quaternion.identity);
            var monsterBeh = newMonster.GetComponent<Monster>();
            monsterBeh.Initialize(moveTarget, _movePattern, _shieldEnabled);

            _monsters.Add(monsterBeh);
            monsterBeh.OnDeath += OnMonsterDeath;
            _shootingManager.RegisterMonster(monsterBeh);
            _lastSpawn = Time.time;
        }
    }

    public void ToggleShield()
    {
        _shieldEnabled = !_shieldEnabled;
    }

    public void SetMovePattern(IMovePattern movePattern)
    {
        _movePattern = movePattern;
    }

    public void RemoveAllMonsters()
    {
        foreach (var monster in _monsters)
        {
            Destroy(monster.gameObject);
        }
        _monsters.Clear();
    }

    private void OnMonsterDeath(Monster monster)
    {
        _monsters.Remove(monster);
        monster.OnDeath -= OnMonsterDeath;
    }
}