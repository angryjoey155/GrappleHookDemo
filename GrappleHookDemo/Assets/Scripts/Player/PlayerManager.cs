using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField]
    PlayerCameraController _cameraController;
    [SerializeField]
    BaseMovement _baseMovement;
    [SerializeField]
    GrappleShooter _grappleShooter;
    [SerializeField]
    GameObject _shotLocation;
    private void Awake()
    {
        _grappleShooter.AwakeGrappleShooter();
    }
    private void Start()
    {
        _cameraController.StartCamera();
        _baseMovement.StartBaseMovement();
    }
    private void Update()
    {
        _cameraController.UpdateCamera();
        _grappleShooter.UpdateGrappleShooter();
    }
    private void FixedUpdate()
    {
        var _cameraRotation = _cameraController.GetCameraTransform().rotation;
        _baseMovement.SetForward(_cameraRotation * Vector3.forward);
        _baseMovement.SetRight(_cameraRotation * Vector3.right);
        _baseMovement.SetUp(_cameraRotation * Vector3.up);

        _baseMovement.FixedMovementUpdate();
        _grappleShooter.FixedUpdateGrappleShooter();
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        _cameraController.LookLogic(context);
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        _baseMovement.MoveLogic(context);
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        _baseMovement.JumpLogic(context);
    }
    public void OnShootGrapple(InputAction.CallbackContext context) 
    {
        bool isPressed = context.ReadValueAsButton();

        if (isPressed)
        {
            _grappleShooter.ShootGrapple(_shotLocation.transform);

            if (_isHardened)
            {
                _grappleShooter.SetGrappleBehavior(new PendulumGrapple());
            }
            else
            {
                _grappleShooter.SetGrappleBehavior(new SpringGrapple());
            }
        }
        else 
            _grappleShooter.CancelGrapple();

    }
    public void OnPullGrapple(InputAction.CallbackContext context)
    {
        _grappleShooter.SetGrappleBehavior(new PullingGrapple());
    }

    bool _isHardened;
    public void OnHardenLine(InputAction.CallbackContext context)
    {
        _isHardened = context.ReadValueAsButton();

        if (_isHardened)
        {
            _grappleShooter.SetGrappleBehavior(new PendulumGrapple());
        }
        else
        {
            _grappleShooter.SetGrappleBehavior(new SpringGrapple());
        }
    }
}
