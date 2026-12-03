using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> natureEnemies;
    [SerializeField] private List<GameObject> undeadEnemies;
    [SerializeField] private List<GameObject> robotEnemies;
    [SerializeField] private List<GameObject> crabEnemies;


    public Transform spawnPoint;

    private GameObject currentEnemy;

    private GameObject DDOL;
    private Inventory inventory;
    private string planetInfo;

    void Awake()
    {
        DDOL = GameObject.Find("DDOL");
        inventory = DDOL.GetComponent<Inventory>();
        planetInfo = inventory.planetInfo;

        int enemyToSpawn;
        switch (planetInfo)
        {
            case "Nature Planet":
                enemyToSpawn = Random.Range(0, natureEnemies.Count);
                SpawnEnemy("nature", enemyToSpawn);
                break;
            case "Robot Planet":
                enemyToSpawn = Random.Range(0, robotEnemies.Count);
                SpawnEnemy("robot", enemyToSpawn);
                break;
            case "Round Planet":
                enemyToSpawn = Random.Range(0, crabEnemies.Count);
                SpawnEnemy("crab", enemyToSpawn);
                break;
            case "Undead Planet":
                enemyToSpawn = Random.Range(0, undeadEnemies.Count);
                SpawnEnemy("undead", enemyToSpawn);
                break;
            default: //if cant find planet info
                //SpawnEnemy(Random.Range(0, enemyPrefabs.Count));
                break;
        }
    }

    public void SpawnEnemy(string planet, int index)
    {
        switch (planet)
        {
            case "nature":
                currentEnemy = natureEnemies[index];
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy.SetActive(true);
                break;
            case "robot":
                currentEnemy = robotEnemies[index];
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy.SetActive(true);
                break;
            case "crab":
                currentEnemy = crabEnemies[index];
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy.SetActive(true);
                break;
            case "undead":
                currentEnemy = undeadEnemies[index];
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy.SetActive(true);
                break;
        }
        if (currentEnemy != null) Destroy(currentEnemy);

        //currentEnemy = Instantiate(enemyPrefabs[index], transform);
        //currentEnemy.transform.position = spawnPoint.transform.position;

        currentEnemy.SetActive(true);

        //Debug.Log("Spawn Point: " + spawnPoint.position);
        //Debug.Log("Enemy Position: " + currentEnemy.transform.position);
    }

    //public void SpawnEnemy(int index)
    //{
    //    if (currentEnemy != null) Destroy(currentEnemy);

    //    enemyPrefabs[index].SetActive(true);

    //    //Debug.Log("Spawn Point: " + spawnPoint.position);
    //    //Debug.Log("Enemy Position: " + currentEnemy.transform.position);
    //}

}