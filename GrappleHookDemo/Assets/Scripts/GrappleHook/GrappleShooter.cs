using System;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
public class GrappleShooter : MonoBehaviour
{
    LineRenderer _lineRenderer;
    Transform _ShotPoint;
    bool _isGrappled;
    public void AwakeGrappleShooter()
    {
        _lineRenderer = this.AddComponent<LineRenderer>();
        _lineRenderer.startWidth = 0.2f;
        _lineRenderer.enabled = false;
    }
    public void ShootGrapple(InputAction.CallbackContext context, Transform ShotTransform)
    {
        _isGrappled = !_isGrappled;

        Ray ray = new Ray(ShotTransform.position, ShotTransform.forward);
        _ShotPoint = ShotTransform;
        if (Physics.Raycast(ray,
            out RaycastHit hitInfo, 10000f))
        {
            if (_isGrappled)
            {
                _lineRenderer.enabled = true;
                _lineRenderer.SetPosition(0, ShotTransform.position);
                _lineRenderer.SetPosition(1, hitInfo.point);
            }
            else 
            {
                _lineRenderer.enabled = false;
            }
            
        }
    }
    public void UpdateGrappleShooter()
    {
        if(_ShotPoint != null)
        _lineRenderer.SetPosition(0, _ShotPoint.position);
    }
}