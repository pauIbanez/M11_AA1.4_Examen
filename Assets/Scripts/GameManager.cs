using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform player;
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    public int roundZombies;

    private List<EnemyController> zombies = new();

    private void Awake()
    {
        StartRound();
    }

    void Update()
    {
        foreach (var Enemy in player)
        {
            
        }
    }

    private void StartRound()
    {

        zombies.Clear();

        for (int i = 0; i < roundZombies; i++)
        {
            int index = Random.Range(0, spawnPoints.Length -1);
            EnemyController zombie = Instantiate(zombiePrefab, spawnPoints[index]).GetComponent<EnemyController>();
            zombie.player = player;
            zombies.Add(zombie);
            zombie.OnDeath += OnDeath;
        }
    }

    private void OnDeath(EnemyController zombie)
    {
        zombies.Remove(zombie);
        if (zombies.Count != 0) return;

        roundZombies = Mathf.CeilToInt(roundZombies * 1.2f);
        StartRound();
    }
}
