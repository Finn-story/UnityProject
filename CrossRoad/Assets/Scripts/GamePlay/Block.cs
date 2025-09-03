using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        //FIXME
        CheckPosition();
    }
    private void CheckPosition()
    {
        if(Camera.main.transform.position.y - transform.position.y > 25f)
        {
            // If the camera is more than 5 units above the block, destroy it
            Destroy(this.gameObject);
        }
    }
}
