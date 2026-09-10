using System;
using UnityEngine;

public class PendulumGrapple : GrappleBehaivor
{
    float _ropeLength;
    private bool _isRopeInTension;
    public override void StartGrappleHehaivor()
    {

    }
    override public void OnGrappleHit()
    {
        _ropeLength = (_GrappleHitLoc - _objRigidbody.position).magnitude;

    }
    //Vector3.Dot(_objRigidbody.linearVelocity, _GrappleHitLoc - _objRigidbody.position) <= 0
    override public void FixedUpdateGrappleBehaivor()
    {
        if ((_objRigidbody.position-_GrappleHitLoc).magnitude > _ropeLength)
        {
            ApplyPendulumForce();
            TugPlayer();
        }
        Debug.Log("mag: " + (_objRigidbody.position - _GrappleHitLoc).magnitude);
        Debug.Log("rope: " + _ropeLength);

    }
    void ApplyPendulumForce()
    {
    //    Vector3 direction = (_GrappleHitLoc - _objRigidbody.position).normalized;
    //    float theta = Vector3.Angle(direction, Vector3.up) * Mathf.Deg2Rad;


    //    float centripetalAcceleration = _objRigidbody.linearVelocity.sqrMagnitude / _ropeLength;
    //    Vector3 tension = (centripetalAcceleration + Mathf.Cos(theta)) * direction;

    //    _objRigidbody.AddForce(tension,ForceMode.Force);

        Vector3 direction = (_GrappleHitLoc - _objRigidbody.position).normalized;
        float theta = Vector3.Angle(direction, Vector3.up) * Mathf.Deg2Rad;

        float centripetalAcceleration = _objRigidbody.linearVelocity.sqrMagnitude / _ropeLength;
        Vector3 tension = _objRigidbody.mass * (centripetalAcceleration + Physics.gravity.magnitude*Mathf.Cos(theta)) * direction;


        if (_isRopeInTension)
        {
            _objRigidbody.AddForce(_objRigidbody.mass * direction);
        }
            _objRigidbody.AddForce(tension, ForceMode.Force);
    }
    private void TugPlayer()
    {
        Vector3 direction = (_GrappleHitLoc - _objRigidbody.position).normalized;

        Vector3 tangentialVelocity = Vector3.ProjectOnPlane(_objRigidbody.linearVelocity, direction);
        _objRigidbody.linearVelocity = tangentialVelocity;


        _objRigidbody.position = _GrappleHitLoc - direction * _ropeLength;
    }
}
