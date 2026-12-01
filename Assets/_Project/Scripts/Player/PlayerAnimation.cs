using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    static public readonly int ParameterMoveX = Animator.StringToHash("PMoveX");
    static public readonly int ParameterMoveZ = Animator.StringToHash("PMoveZ");
    static public readonly int ParameterDash = Animator.StringToHash("PDash");
    static public readonly int ParameterJump = Animator.StringToHash("PJump");
    static public readonly int ParameterAttack = Animator.StringToHash("PAttack");
    static public readonly int ParameterHurt = Animator.StringToHash("PHurt");
    static public readonly int ParameterDie = Animator.StringToHash("PDie");
    static public readonly int ParameterIdle = Animator.StringToHash("PIdle");
    static public readonly int StateAttack = Animator.StringToHash("Attack");
    static public readonly int StateHurt = Animator.StringToHash("Hurt");

    [SerializeField] Animator _animator;
    [Min(0)]
    [SerializeField] float _damping = 0.1f; // For smoother animation transition, higher numbers will make it feel slower

    public void UpdateMoveDirection(Vector3 direction)
    {
        _animator.SetFloat(ParameterMoveX, direction.x, _damping, Time.deltaTime);
        _animator.SetFloat(ParameterMoveZ, direction.z, _damping, Time.deltaTime);
    }

    public void StartIdle()
    {
        _animator.SetTrigger(ParameterIdle);        
    }

    public void StartDash()
    {
        _animator.SetTrigger(ParameterDash);
    }

    public void JumpPhase(int phase)
    {
        _animator.SetInteger(ParameterJump, phase);
    }

    public void StartAttack()
    {
        _animator.SetTrigger(ParameterAttack);
    }

    public void StartHurt()
    {
        _animator.SetTrigger(ParameterHurt);
    }

    public void StartDie()
    {
        _animator.SetTrigger(ParameterDie);
    }

    public bool GetNormalizedTime(int stateHash, out float normalizedTime)
    {
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.shortNameHash == stateHash)
        {
            normalizedTime = stateInfo.normalizedTime;
            return true;
        }

        normalizedTime = -1;
        return false;
    }
}
