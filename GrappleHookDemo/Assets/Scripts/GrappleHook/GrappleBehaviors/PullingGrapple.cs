using UnityEngine;

public class PullingGrapple : GrappleBehaivor
{
    float _pullingSpeed = 100f;
    override public void FixedUpdateGrappleBehaivor()
    {
        Vector3 direction = _GrappleHitLoc - _objRigidbody.transform.position;
        direction = direction.normalized * _pullingSpeed;
        _objRigidbody.AddForce(-direction);
    }
}
