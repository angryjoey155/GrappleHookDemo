using UnityEngine;

public class GrappleBehaivor
{
    protected Vector3 _GrappleHitLoc;
    protected Rigidbody _objRigidbody;
    virtual public void FixedUpdateGrappleBehaivor()
    {
        Debug.LogWarning("No Logic/Null Behaivor");
    }
    virtual public void StartGrappleHehaivor()
    {

    }
    public void SetHitLocation(Vector3 hitLoc)
    {
        Debug.Log("Old Hit Loc: " + _GrappleHitLoc);
        _GrappleHitLoc = hitLoc;
        Debug.Log("New Hit Loc: " + _GrappleHitLoc);
    }
    public void SetObjRigidbody(Rigidbody rb)
    {
        _objRigidbody = rb;
    }
}
