using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BaseMovement : MonoBehaviour
{
    Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void OnJump(InputValue value)
    {
        rb.AddForce(new Vector3(0f,0f,100f));
        Debug.Log("AHHHHHHHH");
    }
    

}
