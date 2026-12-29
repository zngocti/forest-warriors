using UnityEngine;

public class DashState : IState
{
    readonly Player _context;
    readonly DashData _data;
    float _timer;
    Vector3 _direction;

    public DashState(Player context, DashData data)
    {
        _context = context;
        _data = data;
    }

    public void Enter()
    {
        _context.VFX.TurnOnDashTrail();
        _context.VFX.TurnOffWalkingParticles();
        _context.Movement.onControllerHitNoWalkable += HandleControllerCollision;
        _timer = 0f;
        Vector3 movingDir = _context.Input.MoveDir.sqrMagnitude > 0.01 ? _context.Input.MoveDir.normalized : _context.Movement.FacingDir;
        _direction = _context.Input.GetFaceDirRelativeTo(_context.transform.position).sqrMagnitude > 0.01f ? movingDir : _context.Movement.FacingDir;
        _context.Animation.StartDash();
    }

    public void Tick(float dt)
    {
        _timer += dt;
        _context.Movement.Move(_direction * _data.Speed, SpeedMode.Ignore, SpeedMode.Add);
        _context.Movement.FaceTo(_direction);

        if (_timer >= _data.Duration)
        {
            _context.FSM.Change(_context.States.ActionIdle);
        }
    }

    public void Exit()
    {
        _context.VFX.TurnOffDashTrail();
        _context.VFX.TurnOnWalkingParticles();
        _context.Movement.onControllerHitNoWalkable -= HandleControllerCollision;
    }

    void HandleControllerCollision(ControllerColliderHit hit)
    {
        // Check if it is in front of the character 
        Vector3 flatNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
        if (Vector3.Dot(flatNormal, _direction) < -0.3f)
            _context.FSM.Change(_context.States.ActionIdle);
    }
}
