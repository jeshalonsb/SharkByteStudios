using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> natureEnemies;
    [SerializeField] private List<GameObject> undeadEnemies;
    [SerializeField] private List<GameObject> robotEnemies;
    [SerializeField] private List<GameObject> crabEnemies;


    public GameObject spawnPoint;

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
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy = Instantiate(natureEnemies[index], spawnPoint.transform);
                if (currentEnemy.gameObject.name.Contains("plantcreature"))
                {
                    int childCount = currentEnemy.transform.childCount;
                    childCount -= 2;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    armature.localScale = new Vector3(200, 200, 200);
                }
                break;
            case "robot":
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy = Instantiate(robotEnemies[index], spawnPoint.transform);
                if (currentEnemy.gameObject.name.Contains("e_mech"))
                {
                    int childCount = currentEnemy.transform.childCount;
                    childCount -= 4;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    armature.localPosition = new Vector3(0, 0.08f, 0);
                    armature.localScale = new Vector3(200, 200, 200);
                }
                break;
            case "crab":
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy = Instantiate(crabEnemies[index], spawnPoint.transform);
                if (currentEnemy.gameObject.name.Contains("crabble"))
                {
                    int childCount = 0;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    Debug.Log(armature.name);
                    //armature.rotation = new Quaternion(-90, -150, 0, 0);
                }
                else if (currentEnemy.gameObject.name.Contains("bluecrab"))
                {
                    int childCount = currentEnemy.transform.childCount;
                    childCount -= 2;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    armature.localPosition = new Vector3(0, 0.08f, 0);
                    armature.localScale = new Vector3(200, 200, 200);
                }
                else if (currentEnemy.gameObject.name.Contains("lobster"))
                {
                    int childCount = currentEnemy.transform.childCount;
                    childCount -= 2;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    Debug.Log(armature.name);
                    armature.localPosition = new Vector3(0, 1f, 0);
                    armature.localScale = new Vector3(100, 100, 100);
                }
                break;
            case "undead":
                if (currentEnemy != null) Destroy(currentEnemy);
                currentEnemy = Instantiate(undeadEnemies[index], spawnPoint.transform);
                if (currentEnemy.gameObject.name.Contains("undeadguy"))
                {
                    int childCount = currentEnemy.transform.childCount;
                    childCount -= 3;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    Debug.Log(armature.name);
                    armature.localScale = new Vector3(200, 200, 200);
                }
                else if (currentEnemy.gameObject.name.Contains("robotbug"))
                {
                    int childCount = currentEnemy.transform.childCount;
                    childCount -= 3;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    Debug.Log(armature.name);
                    //armature.localPosition = new Vector3(0, 1.5f, 0);
                    armature.localScale = new Vector3(100, 100, 100);
                }
                else if (currentEnemy.gameObject.name.Contains("golem"))
                {
                    int childCount = currentEnemy.transform.childCount;
                    childCount -= 2;
                    Transform armature = currentEnemy.transform.GetChild(childCount);
                    Debug.Log(armature.name);
                    armature.localScale = new Vector3(200, 200, 200);
                }
                break;
        }
        if (currentEnemy.name.Contains("crabble"))
        {
            currentEnemy.transform.localRotation = Quaternion.Euler(0, 180, 0);
            currentEnemy.transform.position = spawnPoint.transform.position;
        }
        else if (currentEnemy.name.Contains("reptile"))
        {
            currentEnemy.transform.localRotation = Quaternion.Euler(0, 0, 0);
            currentEnemy.transform.position = spawnPoint.transform.position;
        }
        else if (currentEnemy.name.Contains("robotbug"))
        {
            currentEnemy.transform.position = spawnPoint.transform.localPosition;
            currentEnemy.transform.localPosition = new Vector3(0, 1f, 0);
        }
        else
        {
            currentEnemy.transform.position = spawnPoint.transform.localPosition;
            currentEnemy.transform.rotation = spawnPoint.transform.rotation;
        }


        //currentEnemy = Instantiate(enemyPrefabs[index], transform);
        //currentEnemy.transform.position = spawnPoint.transform.position;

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