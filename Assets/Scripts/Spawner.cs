using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<GameObject> platforms;
    public float xBoundary;
    public float time;
    private float timeCount;
    private Vector3 spawnPoint;
    //限制锤子
    int spikeNum = 0;
    void Update()
    {
        SpawnPlatform();
        spawnPoint = transform.position;
    }

    void SpawnPlatform()
    {
        timeCount += Time.deltaTime;
        if (timeCount>=time)
        {
            CreatPlatform();
            timeCount = 0f;
        }
    }
    public void CreatPlatform()
    {
        int index = Random.Range(0, platforms.Count);
        
        if (index==3)
        {
            spikeNum++;
        }
        if (spikeNum>1)
        {
            spikeNum = 0;
            timeCount = time;
            return;
        }
        spawnPoint.x = Random.Range(-Mathf.Abs(xBoundary), Mathf.Abs(xBoundary));
        GameObject newPlatform = Instantiate(platforms[index], spawnPoint, Quaternion.identity);
        newPlatform.transform.SetParent(this.gameObject.transform);
    }
}
