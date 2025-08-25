using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject Pipe;

    public float spawnrate = 2;
    private float timer = 0;
    public float HightOffset = 10;



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
        if(timer < spawnrate)
        {
            timer = timer + Time.deltaTime;

        }
        else
        {
            spawnPipe();
            timer = 0;
        }
       void spawnPipe()
        {
            float lowestPoint = transform.position.y - HightOffset;
            float highestPoint = transform.position.y + HightOffset;
            Instantiate(Pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint),0), transform.rotation);
        }
    }
}
