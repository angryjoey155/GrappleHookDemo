using System;
using UnityEngine;

public class PullingGrapple : GrappleBehavior
{
    float _pullingSpeed = 10f;
    float _ropeLength;
    public float _ropeMinLength = 10f;


    float _SpringConstant = 20f;
    float _RestLength = 0f;
    float _Damping = 0.6f;
    float _MaxTension = 150f;
    override public void OnGrappleHit()
    {
        _ropeLength = (_grappleHitLoc - _objRigidbody.position).magnitude;
    }
    override public void FixedUpdateGrappleBehaivor()
    {
        float distanceToGapple = (_objRigidbody.position - _grappleHitLoc).magnitude;

        
        if (distanceToGapple < _ropeMinLength)
        {
            //_ropeLength = distanceToGapple;
            _grappleShooter.CancelGrapple();
        }
        else
        {
        }
        

        ApplyPullingForce();
    }
    void ApplyPullingForce()
    {
        float distance = (_objRigidbody.transform.position - _grappleHitLoc).magnitude;
        float displacement = distance - _RestLength;

        if (displacement < 0)
            return;

        Vector3 direction = (_objRigidbody.transform.position - _grappleHitLoc).normalized;
        float force = -_SpringConstant * displacement;
        force = Math.Clamp(force, -_MaxTension, _MaxTension);

        _objRigidbody.AddForce(force * direction - _objRigidbody.linearVelocity * _Damping,
                                ForceMode.Force);
    }
}
