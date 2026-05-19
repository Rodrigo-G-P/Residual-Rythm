using UnityEngine;

public class BotSpawnerScript : MonoBehaviour
{
    // Cambiamos a un Array de GameObjects para poder poner varios
    [SerializeField] private GameObject[] enemyPrefabs;

    // Definimos los límites mínimo y máximo para el spawn rate
    [SerializeField] private float minSpawnRate = 3.0f;
    [SerializeField] private float maxSpawnRate = 12.0f;
    [SerializeField] private float lifeTime = 10.0f;
    private float nextSpawnTime;

    void Start()
    {
        // Inicializamos el primer spawn con un tiempo aleatorio
        SetNextSpawnTime();
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            SetNextSpawnTime(); // Calculamos el próximo tiempo aleatorio
        }
    }

    void SpawnEnemy()
    {
        // Si el array está vacío, evitamos errores
        if (enemyPrefabs.Length == 0) return;

        // Elegimos un número al azar entre 0 y el total de enemigos en la lista
        int randomEnemy = Random.Range(0, enemyPrefabs.Length);

        // Calculamos el offset
        Vector3 randomOffset = new Vector3(0, 0, 0);
        Vector3 spawnPosition = transform.position + randomOffset;

        // Instanciamos el enemigo elegido al azar
        GameObject newEnemy = Instantiate(enemyPrefabs[randomEnemy], spawnPosition, Quaternion.identity);

        Destroy(newEnemy, lifeTime);
    }

    void SetNextSpawnTime()
    {
        // Elige un número al azar entre 3 y 12 segundos y lo suma al tiempo actual
        nextSpawnTime = Time.time + Random.Range(minSpawnRate, maxSpawnRate);
    }
}
