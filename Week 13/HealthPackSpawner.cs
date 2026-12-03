using UnityEngine;

public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;

    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4f;
    public float maxY = 4f;

    void Start()
    {
        SpawnHealthPack();
    }

    void SpawnHealthPack()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        Vector2 randomPosition = new Vector2(randomX, randomY);

        Instantiate(healthPackPrefab, randomPosition, Quaternion.identity);
    }
}