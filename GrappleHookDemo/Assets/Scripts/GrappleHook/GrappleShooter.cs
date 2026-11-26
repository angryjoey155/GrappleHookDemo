using System;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
public class GrappleShooter : MonoBehaviour
{
    [SerializeField]
    Material _ropeMaterial;

    GrappleBehavior _curGrappleBehavior = new PendulumGrapple();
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
    public void ShootGrapple(Transform GunShotPoint)
    {
        _ShotPoint = GunShotPoint;

        Ray ray = new Ray(GunShotPoint.position, GunShotPoint.forward);
        _isGrappled = Physics.Raycast(ray, out RaycastHit hitInfo, 10000f);
        if (_isGrappled)
        {
            _lineRenderer.enabled = true;
            _lineRenderer.SetPosition(0, GunShotPoint.position);
            _lineRenderer.SetPosition(1, hitInfo.point);


            if (_curGrappleBehavior != null)
            {
                _curGrappleBehavior.SetObjRigidbody(_rb);
                _curGrappleBehavior.SetHitLocation(hitInfo.point);
            }

            _hitLocation = hitInfo.point;
        }
    }
    public void CancelGrapple()
    {
        _lineRenderer.enabled = false;
        _isGrappled = false;
        _curGrappleBehavior = null;
    }
    public void UpdateGrappleShooter()
    {
        if(_ShotPoint != null)
        _lineRenderer.SetPosition(0, _ShotPoint.position);
    }
    public void FixedUpdateGrappleShooter()
    {
        if (!_isGrappled) return;
        if (_curGrappleBehavior == null) return;

        _curGrappleBehavior.FixedUpdateGrappleBehaivor();
    }
    public void SetGrappleBehavior(GrappleBehavior newBehaivor)
    {
        _curGrappleBehavior = newBehaivor;
        _curGrappleBehavior.SetObjRigidbody(_rb);
        _curGrappleBehavior.SetHitLocation(_hitLocation);
        _curGrappleBehavior.SetGrappleShooter(this);
        _curGrappleBehavior.StartGrappleBehavior();
    }
}