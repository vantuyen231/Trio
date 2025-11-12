using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapSpawn : SpinoBehaviour
{
    public GameObject rockPrefab;
    public float spawnInterval;
    [SerializeField] private List<Transform> spawnList = new List<Transform>();


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTrapPoint();
    }
    private void Start()
    {
        spawnInterval = Random.Range(0.2f, 2f);
        InvokeRepeating(nameof(SpawnRock), 1f, spawnInterval);
    }

    void SpawnRock()
    {
        int index = Random.Range(0, spawnList.Count);
        Instantiate(rockPrefab, spawnList[index].position, Quaternion.identity);
    }
    protected virtual void LoadTrapPoint()
    {
        if (this.spawnList.Count > 0) return;
        foreach (Transform child in transform)
        {
            this.spawnList.Add(child);
        }
        Debug.LogWarning(transform.name + ": LoadEnemies ", gameObject);
    }
}
