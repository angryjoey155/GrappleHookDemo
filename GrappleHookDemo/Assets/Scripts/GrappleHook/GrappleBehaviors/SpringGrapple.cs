using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class SpringGrapple : GrappleBehavior
{
    float _SpringConstant = 30f;
    float _RestLength = 10f;
    float _Damping = 0.1f;
    float _MaxTension = 150f;

    float _displacementFromOrignialLocation = 5f;
    public override void OnGrappleHit()
    {
        _RestLength = (_grappleHitLoc - _objRigidbody.position).magnitude - _displacementFromOrignialLocation;

    }
    override public void FixedUpdateGrappleBehaivor()
    {
        ApplySpringForce();
    }

    private void ApplySpringForce()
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
