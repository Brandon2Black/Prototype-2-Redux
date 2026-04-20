using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    private float startDelay = 3.0f;
    private float spawnInterval = 1.5f;
    private float xRange = 23;
    private float zRange = 55;
    private float yRange = 20;

    
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnRandomAnimal()
    {
       // Randomly generate a number between 0 and highest index in animalPrefabs array
        int randomAnimal = Random.Range(0, animalPrefabs.Length);
        // Randomly generate a spawn position
        Vector3 spawnPos = new Vector3(Random.Range(-xRange, xRange),0,zRange);

        Vector3 spawnPos2 = new Vector3(20,0,Random.Range(-zRange, zRange));
         Vector3 spawnPos3 = new Vector3(-20,0,Random.Range(-zRange, zRange));

        //Spawn animals using the random index and randon X position    
        Instantiate(animalPrefabs[randomAnimal], spawnPos, animalPrefabs[randomAnimal].transform.rotation);
         Instantiate(animalPrefabs[randomAnimal], spawnPos3, animalPrefabs[randomAnimal].transform.rotation * Quaternion.Euler(0, -90, 0));
        Instantiate(animalPrefabs[randomAnimal], spawnPos2, animalPrefabs[randomAnimal].transform.rotation * Quaternion.Euler(0, 90, 0));
    }
}
