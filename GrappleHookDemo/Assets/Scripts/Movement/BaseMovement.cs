using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    [SerializeField] float _MaxAllowedJumpAngle;
    [SerializeField] float _MovementControl = 1;
    [SerializeField] float _AirControl;

    Rigidbody _rb;
    Vector3 _forwardVector = Vector3.forward;
    Vector3 _rightVector = Vector3.right;
    Vector3 _upVector = Vector3.up;
    Vector3 _FinalForce;
    bool _isGrounded;
    float _DefaultLinearDamping;
    float _AirLinearDamping = 0f;
    public void StartBaseMovement()
    {
        _rb = GetComponent<Rigidbody>();
        _DefaultLinearDamping = _rb.linearDamping;
        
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
        float _airMultiplier = 1f;
        _isGrounded = GroundCheck();
        if (_isGrounded)
        {
            _rb.linearDamping = _DefaultLinearDamping;
        }
        else
        {
            _rb.linearDamping = _AirLinearDamping;
            _airMultiplier = _AirControl;
        }

        _FinalForce = _forwardVector * playerInput.y;
        _FinalForce += _rightVector * playerInput.x;
        _FinalForce *= _MovementControl * _airMultiplier * _MovementSpeed * Time.fixedDeltaTime;
        _rb.AddForce(_FinalForce);

        //ApplyGravity();
    }
    float _gravity = 9.81f;
    [SerializeField] float _GravityMultiplyer;
    void ApplyGravity()
    {
        _rb.AddForce(-_upVector * _gravity * _GravityMultiplyer);
    }

    float _sphereCastRadius = 0.5f;
    bool GroundCheck()
    {
        double Result = 0;

        if (Physics.SphereCast(
            transform.position,
            _sphereCastRadius,
            -_upVector,
            out RaycastHit hit,
            _GroundCheckLength))
        {
            Result = Vector3.Dot(hit.normal, _upVector);
            Result = Math.Acos(Result) * 180 / Math.PI;
            return Result <= _MaxAllowedJumpAngle;
        }
        return false;
    }


    public void JumpLogic(InputAction.CallbackContext context)
    {
        if (_isGrounded)
        {
            _rb.AddForce(_upVector * _JumpStrength, ForceMode.Impulse);
        }
    }


}
