using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    [SerializeField] private LayerMask _walkableLayers; // Floor, enemies, everything I can step on
    [SerializeField] private float _extraCheckDistance = 0.08f;
    [SerializeField] private float _radiusMargin = 0.05f;

    public bool IsStandingOnSurface(Vector3 characterCenter, float characterRadius, float characterHeight)
    {
        float sphereRadius = Mathf.Max(0.05f, characterRadius - _radiusMargin);

        Vector3 worldCenter = transform.TransformPoint(characterCenter);
        float bottomSphereY = worldCenter.y - (characterHeight * 0.5f) + characterRadius;
        Vector3 castOrigin = new Vector3(worldCenter.x, bottomSphereY + 0.02f, worldCenter.z);

        float castDistance = _extraCheckDistance + 0.02f;

        bool hitSurface = Physics.SphereCast(
            castOrigin,
            sphereRadius,
            Vector3.down,
            out RaycastHit hit,
            castDistance,
            _walkableLayers,
            QueryTriggerInteraction.Ignore
        );

        // We also check it's not a vertical wall
        bool validNormal = hitSurface && hit.normal.y > 0.3f;

        return validNormal;
    }
}
