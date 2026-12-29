using UnityEngine;

public class JumpState : IState
{
    readonly Player _context;
    readonly JumpData _data;
    float _verticalVelocity = 1;
    float _customGravityUp = 0f;
    float _customGravityDown = 0f;
    float _timer;
    int _jumpPhase = 1;
    Vector3 _direction;
    float _stuckTimer = 0;
    float _stuckTimeout = 0.3f;
    Vector3 _lastPos;
    float _minMovePerFrame = 0.05f;

    public JumpState(Player context, JumpData data)
    {
        _context = context;
        _data = data;
    }

    public void Enter()
    {
        _context.VFX.TurnOffWalkingParticles();
        _context.VFX.PlayJumpParticles();
        _timer = 0f;
        Vector3 movingDir = _context.Input.MoveDir.sqrMagnitude > 0.01 ? _context.Input.MoveDir.normalized : _context.Movement.FacingDir;
        _direction = _context.Input.GetFaceDirRelativeTo(_context.transform.position).sqrMagnitude > 0.01f ? movingDir : _context.Movement.FacingDir;
        _direction.Normalize();      
        _verticalVelocity = (2.0f * _data.JumpHeight) / _data.UpDuration;
        _customGravityUp = (-2.0f * _data.JumpHeight) / (_data.UpDuration * _data.UpDuration);
        _customGravityDown = (-2.0f * _data.JumpHeight) / (_data.DownDuration * _data.DownDuration);
        _context.Animation.JumpPhase(_jumpPhase);
    }

    public void Tick(float dt)
    {
        Vector3 direction = _direction;
        direction.x *= _data.HorizontalSpeed;
        direction.z *= _data.HorizontalSpeed;
        direction.y = _verticalVelocity;

        Vector3 beforeMovement = _context.Movement.transform.position;

        _context.Movement.FaceTo(_direction);
        _context.Movement.Move(direction, SpeedMode.Ignore, SpeedMode.Ignore);
        _timer += dt;

        // Remove lateral movement
        Vector3 delta = _context.Movement.transform.position - beforeMovement;
        delta.y = 0f;
        Vector3 lateral = delta - _direction * Vector3.Dot(delta, _direction);

        if (lateral.sqrMagnitude > 1e-6f)
        {
            _context.Movement.Move(-lateral, SpeedMode.Ignore, SpeedMode.Ignore, true);            
        }

        Vector3 currentPos = _context.Movement.transform.position;

        if (_timer <= _data.UpDuration)
        {
            _verticalVelocity += _customGravityUp * Time.deltaTime;
        }
        else if (_timer <= _data.UpDuration + _data.PeakDuration)
        {
            if (_jumpPhase < 2)
            {
                _jumpPhase++;
                _context.Animation.JumpPhase(_jumpPhase);
            }

            _verticalVelocity = 0;
        }
        else if (_timer <= _data.UpDuration + _data.PeakDuration + _data.DownDuration)
        {
            if (_jumpPhase < 3)
            {
                _jumpPhase++;
                _context.Animation.JumpPhase(_jumpPhase);
                _lastPos = currentPos;
            }
        }
        
        if (_timer > _data.UpDuration + _data.PeakDuration)
        {
            if (_context.Movement.ControllerIsGrounded)
            {
                _context.FSM.Change(_context.States.ActionIdle);                
            }
            else
            {
                _verticalVelocity += _customGravityDown * Time.deltaTime;

                float deltaMove = Vector3.Distance(currentPos, _lastPos);
                _lastPos = currentPos;

                // Stuck timer
                if (deltaMove < _minMovePerFrame)
                {
                    _stuckTimer += Time.deltaTime;
                    if (_stuckTimer >= _stuckTimeout)
                    {
                        _context.FSM.Change(_context.States.ActionIdle); 
                        return;
                    }
                }
                else
                {
                    _stuckTimer = 0f;
                }
            }
        }
    }

    public void Exit()
    {
        _context.VFX.TurnOnWalkingParticles();
        _context.Animation.JumpPhase(0);
    }
}
