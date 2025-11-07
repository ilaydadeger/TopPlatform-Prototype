using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraController : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created 
    public Transform playerTransform;
    public Vector3 offset;
    // Update is called once per frame 

    void Update()

    {
        this.transform.position = playerTransform.position + offset;
    }

}
