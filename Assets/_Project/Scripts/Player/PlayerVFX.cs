using UnityEngine;

public class PlayerVFX : MonoBehaviour
{
    [SerializeField] ParticleSystem _walkingParticles;

    public void TurnOnWalkingParticles()
    {
        _walkingParticles.Play();
    }

    public void TurnOffWalkingParticles()
    {
        _walkingParticles.Stop();
    }
}
