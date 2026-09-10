using UnityEngine;

public class GrappleBehaivor
{
    protected Vector3 _GrappleHitLoc;
    protected Rigidbody _objRigidbody;
    virtual public void FixedUpdateGrappleBehaivor()
    {
        Debug.LogWarning("No Logic/Null Behaivor");
    }
    virtual public void StartGrappleHehaivor(){ }
    virtual public void OnGrappleHit() { }
    public void SetHitLocation(Vector3 hitLoc)
    {
        _GrappleHitLoc = hitLoc;

        OnGrappleHit();
    }
    public void SetObjRigidbody(Rigidbody rb)
    {
        _objRigidbody = rb;
    }
}
