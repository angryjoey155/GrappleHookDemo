using System;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
public class GrappleShooter : MonoBehaviour
{
    [SerializeField]
    Material _ropeMaterial;

    GrappleBehaivor _curGrappleBehaivor = new PullingGrapple();
    Rigidbody _rb;
    LineRenderer _lineRenderer;
    Transform _ShotPoint;
    bool _isGrappled;
    public void AwakeGrappleShooter()
    {
        _rb = GetComponent<Rigidbody>();

        _lineRenderer = this.AddComponent<LineRenderer>();
        _lineRenderer.startWidth = 0.2f;
        _lineRenderer.material = _ropeMaterial;
        _lineRenderer.enabled = false;
    }
    public void ShootGrapple(InputAction.CallbackContext context, Transform ShotTransform)
    {
        bool isPressed = context.ReadValueAsButton();
        _ShotPoint = ShotTransform;
       
        if (isPressed)
        {
            Ray ray = new Ray(ShotTransform.position, ShotTransform.forward);
            _isGrappled = Physics.Raycast(ray, out RaycastHit hitInfo, 10000f);
            if (_isGrappled)
            {
                _lineRenderer.enabled = true;
                _lineRenderer.SetPosition(0, ShotTransform.position);
                _lineRenderer.SetPosition(1, hitInfo.point);

                _curGrappleBehaivor.SetObjRigidbody(_rb);
                _curGrappleBehaivor.SetHitLocation(hitInfo.point);
            }
        }
        else
        {
            _lineRenderer.enabled = false;
            _isGrappled = false;
        }
    }
    public void UpdateGrappleShooter()
    {
        if(_ShotPoint != null)
        _lineRenderer.SetPosition(0, _ShotPoint.position);
    }
    public void FixedUpdateGrappleShooter()
    {
        if (!_isGrappled) return;

        _curGrappleBehaivor.FixedUpdateGrappleBehaivor();
    }
}