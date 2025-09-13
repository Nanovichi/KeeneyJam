using UnityEngine;
using System.Collections.Generic;

public class EnnemySpawner : MonoBehaviour
{
    public float spawnInterval = 2f; // Time between spawns

    private float timer;// Singleton instance

    public List<WayPoint> waypoints; 

    public int side = 0; // Side of the lane (0 for left, 1 for right)

    public int maxEnnemies = 3;
    int currennumber = 0;// Maximum number of enemies to spawn at once
    public List<Ennemy> curentEnnemies;
    
    public float minSpeed = 1f; // Minimum speed for enemies
    public float maxSpeed = 3f; // Maximum speed for enemies

    // List of enemy prefabs to spawn
    [Header("Enemy Health Settings")]
    public float minHealth = 1f;
    public float maxHealth = 2f;


    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnnemy(minSpeed,maxSpeed);
            timer = 0f;
        }
    }

    public void SpawnEnnemy(float minSpeed , float maxSpeed)
    {
        if(currennumber < maxEnnemies)
        {
            currennumber++;
            GameObject ennemyPrefab = ObjectPool.Instance.SpawnFromPool("Ennemy", transform.position, Quaternion.identity);
            ennemyPrefab.transform.SetParent(transform); // Set the parent to the spawner
            Ennemy enemyComponent = ennemyPrefab.GetComponent<Ennemy>();
            enemyComponent.lane = Random.Range(1, 3);
            enemyComponent.side = side; 
            enemyComponent.speed = Random.Range(minSpeed,maxSpeed);
            enemyComponent.maxHealth = Random.Range(0 ,2) +1;
            enemyComponent.Initialize();            
            curentEnnemies.Add(enemyComponent);
        }
        else
        {
            return; // Don't spawn if the maximum number of enemies is reached
        }
        


    }

    public void OnDestroyEnnemy(Ennemy ennemy)
    {
        currennumber--;
        curentEnnemies.Remove(ennemy);

    }
}
