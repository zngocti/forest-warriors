using UnityEngine;

[CreateAssetMenu(fileName = "DashData", menuName = "Scriptable Objects/DashData")]
public class DashData : ScriptableObject
{
    [Min(0f)]
    [SerializeField] float _duration = 0.75f;
    [SerializeField] float _speed = 21f;

    public float Duration { get => _duration; }
    public float Speed { get => _speed; } 
}
