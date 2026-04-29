using UnityEngine;


public class EnvelopeSpawner : MonoBehaviour
{
public GameObject envelopePrefab; // bullet: object to spawn
public Transform[] spawnPoints; // bullet: ARRAY of spawn positions


public float minSpawnDelay = 1f;
public float maxSpawnDelay = 3f;


void Start()
{
StartCoroutine(SpawnLoop()); // bullet: start spawning
}


private System.Collections.IEnumerator SpawnLoop()
{
while (true)
{
yield return new WaitForSeconds(Random.Range(minSpawnDelay, maxSpawnDelay)); // bullet: random delay


if (spawnPoints.Length > 0)
{
int i = Random.Range(0, spawnPoints.Length); // bullet: pick random index from ARRAY
Instantiate(envelopePrefab, spawnPoints[i].position, Quaternion.identity); // bullet: spawn letter
}
}
}
}
