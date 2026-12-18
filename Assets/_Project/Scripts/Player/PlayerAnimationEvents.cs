using System;
using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    public event Action onRecoverInputAfterAttack;

    public void RecoverInputAfterAttack()
    {
        onRecoverInputAfterAttack?.Invoke();
    }
}
