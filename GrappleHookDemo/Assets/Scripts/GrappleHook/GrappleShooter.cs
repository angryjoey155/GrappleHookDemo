using System;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
public class GrappleShooter : MonoBehaviour
{
    [SerializeField]
    Material _ropeMaterial;

    GrappleBehaivor _curGrappleBehaivor = null;
    Rigidbody _rb;
    LineRenderer _lineRenderer;
    Transform _ShotPoint;
    bool _isGrappled;
    Vector3 _hitLocation;
    public void AwakeGrappleShooter()
    {
        _rb = GetComponent<Rigidbody>();

        _lineRenderer = this.AddComponent<LineRenderer>();
        _lineRenderer.startWidth = 0.2f;
        _lineRenderer.material = _ropeMaterial;
        _lineRenderer.enabled = false;
    }
    public void ShootGrapple(Transform ShotTransform)
    {
        _ShotPoint = ShotTransform;

        Ray ray = new Ray(ShotTransform.position, ShotTransform.forward);
        _isGrappled = Physics.Raycast(ray, out RaycastHit hitInfo, 10000f);
        if (_isGrappled)
        {
            _lineRenderer.enabled = true;
            _lineRenderer.SetPosition(0, ShotTransform.position);
            _lineRenderer.SetPosition(1, hitInfo.point);

            if (_curGrappleBehaivor != null)
            {
                _curGrappleBehaivor.SetObjRigidbody(_rb);
                _curGrappleBehaivor.SetHitLocation(hitInfo.point);
                _hitLocation = hitInfo.point;
            }
            else
                Debug.LogWarning("No Grapple Behavior");
        }
    }
    public void CancelGrapple()
    {
        _lineRenderer.enabled = false;
        _isGrappled = false;
        _curGrappleBehaivor = null;
    }
    public void UpdateGrappleShooter()
    {
        if(_ShotPoint != null)
        _lineRenderer.SetPosition(0, _ShotPoint.position);
    }
    public void FixedUpdateGrappleShooter()
    {
        if (!_isGrappled) return;
        if (_curGrappleBehaivor == null) return;

        _curGrappleBehaivor.FixedUpdateGrappleBehaivor();
    }
    public void SetGrappleBehavior(GrappleBehaivor newBehaivor)
    {
        _curGrappleBehaivor = newBehaivor;
        _curGrappleBehaivor.SetHitLocation(_hitLocation);
        _curGrappleBehaivor.SetObjRigidbody(_rb);
        _curGrappleBehaivor.StartGrappleHehaivor();
    }
}