using UnityEngine;

public class JumpState : IState
{
    readonly Player _context;
    readonly JumpData _data;
    float _verticalVelocity = 1;
    float _customGravityUp = 0f;
    float _customGraityDown = 0f;
    float _timer;
    Vector3 _direction;

    public JumpState(Player context, JumpData data)
    {
        _context = context;
        _data = data;
    }

    public void Enter()
    {
        _timer = 0f;
        Vector3 movingDir = _context.Input.MoveDir.sqrMagnitude > 0.01 ? _context.Input.MoveDir.normalized : _context.Movement.FacingDir;
        _direction = _context.Input.GetFaceDirRelativeTo(_context.transform.position).sqrMagnitude > 0.01f ? movingDir : _context.Movement.FacingDir;
        _direction.Normalize();      
        _verticalVelocity = (2.0f * _data.JumpHeight) / _data.UpDuration;
        _customGravityUp = (-2.0f * _data.JumpHeight) / (_data.UpDuration * _data.UpDuration);
        _customGraityDown = (-2.0f * _data.JumpHeight) / (_data.DownDuration * _data.DownDuration);
        _context.Animation.JumpPhase(1);
    }

    public void Tick(float dt)
    {
        Vector3 direction = _direction;
        direction.x *= _data.HorizontalSpeed;
        direction.z *= _data.HorizontalSpeed;
        direction.y = _verticalVelocity;

        _context.Movement.FaceTo(_direction);
        _context.Movement.Move(direction, SpeedMode.Ignore, SpeedMode.Ignore);
        _timer += dt;

        if (_timer <= _data.UpDuration)
        {
            _verticalVelocity += _customGravityUp * Time.deltaTime;
        }
        else if (_timer <= _data.UpDuration + _data.PeakDuration)
        {
            _context.Animation.JumpPhase(2);
            _verticalVelocity = 0;
        }
        else if (_timer <= _data.UpDuration + _data.PeakDuration + _data.DownDuration)
        {
            _context.Animation.JumpPhase(3);
            _verticalVelocity += _customGraityDown * Time.deltaTime;
        }
        
        //just for testing
        if (_timer > _data.UpDuration + _data.PeakDuration + _data.DownDuration)
        {
            _context.FSM.Change(_context.States.ActionIdle);            
        }

        //this one is the real
        if (_timer > _data.UpDuration + _data.PeakDuration && _context.Movement.OnFloor)
        {
            _context.FSM.Change(_context.States.ActionIdle);            
        }
    }

    public void Exit()
    {
        _context.Animation.JumpPhase(0);
    }
}
