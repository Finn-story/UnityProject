using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed;
    public int dir;
    private Vector2 startPos;
    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
        transform.localScale = new Vector3(dir, 1f, 1f); // Set the scale based on direction
    }

    // Update is called once per frame
    void Update()
    {
        if(Mathf.Abs(transform.position.x - startPos.x) > 20f)
        {
            Destroy(this.gameObject);
        }
        Move();
    }
    private void Move()
    {
         transform.position += transform.right * speed * dir * Time.deltaTime;
    }
}
