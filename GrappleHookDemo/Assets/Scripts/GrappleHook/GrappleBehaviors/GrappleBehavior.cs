using UnityEngine;

public class GrappleBehavior
{
    protected Vector3 _grappleHitLoc;
    protected Rigidbody _objRigidbody;
    protected GrappleShooter _grappleShooter;

    virtual public void FixedUpdateGrappleBehaivor()
    {
        Debug.LogWarning("No Logic/Null Behaivor");
    }
    virtual public void StartGrappleBehavior(){ }
    virtual public void OnGrappleHit() { }
    public void SetHitLocation(Vector3 hitLoc)
    {
        _grappleHitLoc = hitLoc;

        OnGrappleHit();
    }
    public void SetObjRigidbody(Rigidbody rb)
    {
        _objRigidbody = rb;
    }
    public void SetGrappleShooter(GrappleShooter shooter)
    {
        _grappleShooter = shooter;
    }
}
