using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class RotateObject : MonoBehaviour
{
  
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,0, 180f * Time.deltaTime);
    }
}
