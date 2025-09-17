using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObstacle : MonoBehaviour
{
    [SerializeField] private GameObject spawnPointObj;
    [SerializeField] private GameObject[] spawnObj;

    private readonly string spawnerTag = "spawner";

    private void Start()
    {
        Spawn(spawnObj[Random.Range(0, spawnObj.Length)], spawnPointObj);
    }
    public void Spawn(GameObject obj, GameObject spawnPoint)
    {
        Instantiate(obj, spawnPoint.transform.position, Quaternion.identity);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag(spawnerTag))
        {
            Spawn(spawnObj[Random.Range(0, spawnObj.Length)], spawnPointObj);
        }
    }
}
