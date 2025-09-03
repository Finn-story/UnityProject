using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Spawner : MonoBehaviour
{
    public int direction;
    public List<GameObject> spawnedObjects;
    private void Start()
    {
        InvokeRepeating(nameof(Spawn), 0.2f, Random.Range(3.5f, 7f));
    }
    private void Spawn()
    {
        int index = Random.Range(0, spawnedObjects.Count);
        GameObject obj = Instantiate(spawnedObjects[index], transform.position, Quaternion.identity, transform);
        obj.GetComponent<MoveForward>().dir = direction;
    }
}
