using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public struct CharacterInput
{
    public Quaternion Rotation;
}
public class BaseMovement : MonoBehaviour
{
    [SerializeField] float _MovementSpeed;
    [SerializeField] float _JumpStrength;
    [SerializeField] float _GroundCheckLength;
    Rigidbody _rb;
    Vector3 _forwardVector = Vector3.forward;
    Vector3 _rightVector = Vector3.right;
    Vector3 _upVector = Vector3.up;
    Vector3 _FinalForce;
    public void StartBaseMovement()
    {
        _rb = GetComponent<Rigidbody>();
    }
    public void SetForward(Vector3 cameraRot)
    {
        _forwardVector = Vector3.ProjectOnPlane(cameraRot, transform.up).normalized;
    }
    public void SetRight(Vector3 cameraRot)
    {
        _rightVector = cameraRot.normalized;
    }
    public void SetUp(Vector3 cameraRot)
    {
        _upVector = transform.up;
    }


    Vector2 playerInput;
    public void MoveLogic(InputAction.CallbackContext context)
    {
        playerInput = context.ReadValue<Vector2>();
    }
    public void FixedMovementUpdate()
    {
        _FinalForce = _forwardVector * playerInput.y * _MovementSpeed * Time.deltaTime;
        _FinalForce += _rightVector * playerInput.x * _MovementSpeed * Time.deltaTime;
        _rb.AddForce(_FinalForce);
    }

    public void JumpLogic(InputAction.CallbackContext context)
    {
        _rb.AddForce(_upVector * _JumpStrength, ForceMode.Impulse);
    }


}
