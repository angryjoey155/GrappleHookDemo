using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
//using UnityEngine.InputSystem;

public class PlayerCameraController : MonoBehaviour
{
    [SerializeField] private float _sensitivity;
    [SerializeField] private float _maxPitchAngle;
    [SerializeField] private float _minPitchAngle;
    private Vector2 _mouseInput;
    private float _pitch;
    private float _yaw;
    public void LookLogic(InputAction.CallbackContext context)
    {
        _mouseInput = context.ReadValue<Vector2>();
        _yaw -= _mouseInput.x * _sensitivity * Time.deltaTime;
        transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, -_yaw, 0f);

        _pitch -= _mouseInput.y * _sensitivity * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch, _minPitchAngle, _maxPitchAngle);
        transform.localEulerAngles = new Vector3(_pitch, transform.localEulerAngles.y, 0f); //up, down
    }
    public Transform GetCameraTransform()
    {
        return transform;
    }
    public void UpdateCamera()
    {

    }

    public void StartCamera()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
