using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainManager : MonoBehaviour
{
    public float offsetY; // Offset for terrain instantiation
    public List<GameObject> terrainPrefabs; // List of terrain prefabs to instantiate
    int lastIndex = 2;
    private void OnEnable()
    {
        EventHandler.GetPointEvent += OnGetPointEvent;
    }


    private void OnDisable()
    {
        EventHandler.GetPointEvent -= OnGetPointEvent;
    }
    // Start is called before the first frame update
    //private void Start()
    //{
    //    CheckPosition();
    //}
    public void CheckPosition()
    {
        if(transform.position.y - Camera.main.transform.position.y < offsetY / 2)
        {
            transform.position = new Vector3(0, Camera.main.transform.position.y + offsetY, 0); 
            SpawnTerrain();
        }
    }

    // Update is called once per frame
    void SpawnTerrain()
    {
        int index = Random.Range(0, terrainPrefabs.Count);
        while(index == lastIndex)
        {
            index = Random.Range(0, terrainPrefabs.Count);
        }
        lastIndex = index;
        Instantiate(terrainPrefabs[index], transform.position, Quaternion.identity);
    }
    private void OnGetPointEvent(int obj)
    {
        CheckPosition();
    }
}
