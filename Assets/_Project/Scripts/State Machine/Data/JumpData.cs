using UnityEngine;

[CreateAssetMenu(fileName = "JumpData", menuName = "Scriptable Objects/JumpData")]
public class JumpData : ScriptableObject
{
    [Min(0f)]
    [SerializeField] float _upDuration = 0.75F;
    [Min(0f)]
    [SerializeField] float _peakDuration = 0.2f;
    [Min(0f)]
    [SerializeField] float _downDuration = 0.55f;
    [SerializeField] float _jumpHeight = 3.0f;
    [SerializeField] float _horizontalSpeed = 10.0f;


    public float UpDuration { get => _upDuration; }
    public float PeakDuration { get => _peakDuration; }
    public float DownDuration { get => _downDuration; }
    public float JumpHeight { get => _jumpHeight; }
    public float HorizontalSpeed { get => _horizontalSpeed; }
}
