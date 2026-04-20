using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 50;
    public Vector3 Direction;
    // Start is called before the first frame update
    void Start()
    {
        transform.Rotate(Direction);
    }

    // Update is called once per frame
    void Update()
    {
        // Move object forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
        
    }
}
