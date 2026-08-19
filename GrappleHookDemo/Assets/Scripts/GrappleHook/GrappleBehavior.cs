using UnityEngine;

public class GrappleBehaivor
{
    protected Vector3 _GrappleHitLoc;
    protected Rigidbody _objRigidbody;
    virtual public void FixedUpdateGrappleBehaivor()
    {
        Debug.LogWarning("No Logic/Null Behaivor");
    }
    public void SetHitLocation(Vector3 hitLoc)
    {
        _GrappleHitLoc = hitLoc;
    }
    public void SetObjRigidbody(Rigidbody rb)
    {
        _objRigidbody = rb;
    }
}
