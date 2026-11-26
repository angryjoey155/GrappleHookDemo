using System;
using UnityEngine;

public class PendulumGrapple : GrappleBehavior
{
    float _ropeLength;
    float _Damping = 0.5f;
    public override void StartGrappleBehavior()
    {

    }
    override public void OnGrappleHit()
    {
        _ropeLength = (_grappleHitLoc - _objRigidbody.position).magnitude;

    }
    override public void FixedUpdateGrappleBehaivor()
    {
        float distanceToGapple = (_objRigidbody.position - _grappleHitLoc).magnitude;

        if (distanceToGapple > _ropeLength)
        {
            ApplyPendulumForce();
            TugPlayer();
        }
        if (distanceToGapple < _ropeLength)
        {
            _ropeLength = distanceToGapple;
        }
    }
    void ApplyPendulumForce()
    {
        Vector3 direction = (_grappleHitLoc - _objRigidbody.position).normalized;
        float theta = Vector3.Angle(direction, Vector3.up) * Mathf.Deg2Rad;

        float centripetalAcceleration = _objRigidbody.linearVelocity.sqrMagnitude / _ropeLength;
        Vector3 tension = (_objRigidbody.mass * 
                          (centripetalAcceleration + Physics.gravity.magnitude * Mathf.Cos(theta)) * 
                          direction);

        _objRigidbody.AddForce(tension - _objRigidbody.linearVelocity * _Damping, ForceMode.Force);
    }
    private void TugPlayer()
    {
        Vector3 direction = (_grappleHitLoc - _objRigidbody.position).normalized;

        Vector3 tangentialVelocity = Vector3.ProjectOnPlane(_objRigidbody.linearVelocity, direction);
        _objRigidbody.linearVelocity = tangentialVelocity;

        _objRigidbody.position = _grappleHitLoc - direction * _ropeLength;
    }
}
