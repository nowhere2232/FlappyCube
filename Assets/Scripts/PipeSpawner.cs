using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 2f;
    public float minHeight = 2f;
    public float maxHeight = 2f;
    private float _spawnTimer;

    void Update()
    {
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= spawnInterval)
        {
            _spawnTimer = 0;
            float randomHeight = Random.Range(minHeight, maxHeight);
            Vector3 spawnPosition = new Vector3(transform.position.x, randomHeight, 0f);
            Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
        }
    }
}
