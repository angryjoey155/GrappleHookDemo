using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class SpringGrapple : GrappleBehaivor
{
    float _SpringConstant = 20f;
    float _RestLength = 10f;
    float _Damping = 0.9f;
    float _MaxTension = 150f;
    override public void FixedUpdateGrappleBehaivor()
    {
        ApplySpringForce();
    }

    private void ApplySpringForce()
    {
        float distance = (_objRigidbody.transform.position - _GrappleHitLoc).magnitude;
        float displacement = distance - _RestLength;

        if (displacement < 0)
            return;

        Vector3 direction = (_objRigidbody.transform.position - _GrappleHitLoc).normalized;
        float force = -_SpringConstant * displacement;
        force = Math.Clamp(force, -_MaxTension, _MaxTension);

        _objRigidbody.AddForce(force * direction - _objRigidbody.linearVelocity * _Damping, ForceMode.Force);
    }
}
