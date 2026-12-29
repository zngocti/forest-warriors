using UnityEngine;

public class AttackState : IState
{
    readonly Player _context;

    bool _useInput = false;

    public AttackState(Player context)
    {
        _context = context;
    }

    public void Enter()
    {
        _context.Animation.Events.onRecoverInputAfterAttack += RecoverInput;
        _context.Animation.StartRandomAttack();
        _context.VFX.TurnOnAttackTrail();
    }

    public void Tick(float dt)
    {
        if (CheckStateChangeInput())
        {
            return;
        }

        float normalizedTime;

        if (_context.Animation.GetNormalizedTimeFromTag(PlayerAnimation.TagAttack, out normalizedTime) && normalizedTime >= 1.0f)
        {
            _context.FSM.Change(_context.States.ActionIdle);
        }
    }

    public void Exit()
    {
        _context.Animation.Events.onRecoverInputAfterAttack -= RecoverInput;
        _context.Animation.SetAttack(0);
        _context.VFX.TurnOffAttackTrail();
    }

    void RecoverInput()
    {
        _useInput = true;
    }

    bool CheckStateChangeInput()
    {
        if (!_useInput)
        {
            return false;
        }

        if (_context.Input.AttackPressed)
        {
            _context.Input.ConsumeAttack();
            _context.FSM.Change(_context.States.Attack);
            return true;           
        }
        else if (_context.Input.JumpPressed && _context.CanJump)
        {
            _context.Input.ConsumeJump();
            _context.FSM.Change(_context.States.Jump);
            return true;
        }
        else if (_context.Input.DashPressed && _context.CanDash)
        {
            _context.Input.ConsumeDash();
            _context.FSM.Change(_context.States.Dash);
            return true;           
        }

        return false;
    }
}
