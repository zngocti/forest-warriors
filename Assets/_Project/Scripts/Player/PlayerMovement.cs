using System;
using UnityEngine;

public enum SpeedMode
{
    Replace,
    Add,
    Multiply,
    Ignore
} 

public class PlayerMovement : MonoBehaviour
{
    public event Action<ControllerColliderHit> onControllerHit;

    [SerializeField] CharacterController _controller;
    [SerializeField] GroundDetector _groundDetector;
    [SerializeField] float _moveSpeed = 6f;
    [SerializeField] float _rotationSpeed = 15f;
    [SerializeField] float _gravity = -15f;
    [Range(0f, 1f)]
    [SerializeField] float _frontAlignmentThreshold = 0.5f;
    public Vector3 FacingDir { get => transform.forward; }
    public float Gravity { get => _gravity; }
    public bool OnFloor { get => _controller.isGrounded && _groundDetector.IsStandingOnSurface(_controller.center, _controller.radius, _controller.height); }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ignore floor and walkable slopes
        float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
        if (slopeAngle <= _controller.slopeLimit) return;

        // Roof
        if (hit.normal.y < -0.1f) return;

        onControllerHit?.Invoke(hit);
    }

    public void Move(Vector3 movement, SpeedMode playerSpeedMode, SpeedMode gravityMode, bool impulse = false)
    {
        switch (gravityMode)
        {
            case SpeedMode.Replace:
                movement.y = _gravity;
                break;
            case SpeedMode.Add:
                movement.y += _gravity;
                break;
            case SpeedMode.Multiply:
                movement.y *= _gravity;
                break;
            case SpeedMode.Ignore:
                break;
            default:
                break;
        }

        switch (playerSpeedMode)
        {
            case SpeedMode.Replace:
                movement.x = _moveSpeed;
                movement.z = _moveSpeed;
                break;
            case SpeedMode.Add:
                movement.x += _moveSpeed;
                movement.z += _moveSpeed;
                break;
            case SpeedMode.Multiply:
                movement.x *= _moveSpeed;
                movement.z *= _moveSpeed;
                break;
            case SpeedMode.Ignore:
                break;
            default:
                break;
        }

        _controller.Move(movement * (impulse ? 1 : Time.deltaTime));
    }

    public void FaceTo(Vector3 direction)
    {
        if (direction == Vector3.zero)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);        
    }
}
