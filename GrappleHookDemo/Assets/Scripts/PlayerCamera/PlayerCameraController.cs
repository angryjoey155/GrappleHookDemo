using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraController : MonoBehaviour
{
    [SerializeField] private float _sensitivity;
    private Vector2 _mouseInput;
    private float _pitch;
    private float _yaw;
    void OnLook(InputValue value)
    {
        _mouseInput = value.Get<Vector2>();
    }

    private void Update()
    {
        _yaw -= _mouseInput.x * _sensitivity * Time.deltaTime;
        transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, -_yaw, 0f);

        _pitch -= _mouseInput.y * _sensitivity * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch, -90f, 90f);
        transform.localEulerAngles = new Vector3(_pitch,transform.localEulerAngles.y, 0f); //up, down
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
