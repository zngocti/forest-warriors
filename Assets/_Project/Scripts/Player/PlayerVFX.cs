using System;
using Tiny;
using UnityEngine;

public class PlayerVFX : MonoBehaviour
{
    [SerializeField] ParticleSystem _walkingParticles;
    [SerializeField] ParticleSystem _jumpParticles;
    [Min(1)]
    [SerializeField] int _jumpParticlesAmount = 8;
    [SerializeField] Trail _attackTrail;
    [SerializeField] Trail _dashTrail;

    public void TurnOnWalkingParticles()
    {
        _walkingParticles.Play();
    }

    public void TurnOffWalkingParticles()
    {
        _walkingParticles.Stop();
    }

    public void PlayJumpParticles()
    {
        // First we use play to activate the particlesystme and then the emit
        // If we don't do this we may have situations where the particle system is not playing
        // In that case the particles are created, but they are not played resulting in a jump without effects
        _jumpParticles.Play();
        _jumpParticles.Emit(_jumpParticlesAmount);
    }

    public void TurnOnAttackTrail()
    {
        _attackTrail.enabled = true;
    }

    public void TurnOffAttackTrail()
    {
        _attackTrail.enabled = false;
    }

    public void TurnOnDashTrail()
    {
        _dashTrail.enabled = true;
    }

    public void TurnOffDashTrail()
    {
        _dashTrail.enabled = false;
    }
}
