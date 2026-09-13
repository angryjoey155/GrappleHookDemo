using UnityEngine;

public class PullingGrapple : GrappleBehaivor
{
    float _pullingSpeed = 10f;
    float _ropeLength;
    public float _ropeMinLength = 10f;
    override public void OnGrappleHit()
    {
        _ropeLength = (_GrappleHitLoc - _objRigidbody.position).magnitude;
    }
    override public void FixedUpdateGrappleBehaivor()
    {
        float distanceToGapple = (_objRigidbody.position - _GrappleHitLoc).magnitude;

        if (distanceToGapple > _ropeLength)
        {
        }
        else
        {
            if(distanceToGapple > _ropeMinLength)
            {
                _ropeLength = distanceToGapple;
            }
            else
            {
                _grappleShooter.CancelGrapple();
            }
        }

        ApplyPullingForce();
    }
    void ApplyPullingForce()
    {
        Vector3 direction = (_GrappleHitLoc - _objRigidbody.position).normalized;
        float theta = Vector3.Angle(direction, Vector3.up) * Mathf.Deg2Rad;

        float centripetalAcceleration = _objRigidbody.linearVelocity.sqrMagnitude / _ropeLength;
        Vector3 tension = _objRigidbody.mass * (centripetalAcceleration + Physics.gravity.magnitude * Mathf.Cos(theta)) * direction;
        
        _objRigidbody.AddForce(tension, ForceMode.Force); //for pendulum behavior


        _objRigidbody.AddForce(_objRigidbody.mass * _pullingSpeed * direction, ForceMode.Force);
    }
    private void TugPlayer()
    {
        Vector3 direction = (_GrappleHitLoc - _objRigidbody.position).normalized;

        Vector3 tangentialVelocity = Vector3.ProjectOnPlane(_objRigidbody.linearVelocity, direction);
        _objRigidbody.linearVelocity = tangentialVelocity;

        _objRigidbody.position = _GrappleHitLoc - direction * _ropeLength;
    }
}
