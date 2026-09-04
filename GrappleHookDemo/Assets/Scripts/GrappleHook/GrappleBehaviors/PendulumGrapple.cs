using System;
using UnityEngine;

public class PendulumGrapple : GrappleBehaivor
{
    float _ropeLength;
    public override void StartGrappleHehaivor()
    {
        _ropeLength = (_GrappleHitLoc - _objRigidbody.position).magnitude;
    }
    override public void FixedUpdateGrappleBehaivor()
    {
        ApplyPendulumForce();
    }
    void ApplyPendulumForce()
    {
        Vector3 direction = (_GrappleHitLoc - _objRigidbody.position).normalized;
        float theta = Vector3.Angle(direction, Vector3.up) * Mathf.Deg2Rad;

        float centripetalAcceleration = _objRigidbody.linearVelocity.sqrMagnitude / _ropeLength;
        Vector3 tension = (centripetalAcceleration + Mathf.Cos(theta)) * direction;

        _objRigidbody.AddForce(tension,ForceMode.Force);
    }
}
