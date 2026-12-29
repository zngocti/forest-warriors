using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    [SerializeField] private LayerMask _walkableLayers; // Floor, enemies, everything I can step on
    [SerializeField] private float _extraCheckDistance = 0.14f;
    [SerializeField] private float _radiusMargin = 0.05f;

    public bool IsStandingOnSurfaceNoSlope(CharacterController controller)
    {
        float sphereRadius = Mathf.Max(0.05f, controller.radius - _radiusMargin);

        Vector3 worldCenter = transform.TransformPoint(controller.center);
        float bottomSphereY = worldCenter.y - (controller.height * 0.5f) + controller.radius;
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

        if (!hitSurface)
        {
            return false;
        }

        // For walls with a slight inclination 
        float slopeAngle = Vector3.Angle(Vector3.up, hit.normal);
        if (slopeAngle > controller.slopeLimit)
        {
            return false;            
        }

        // Avoid fake positives with the sphere edge
        Vector3 footPos = new Vector3(worldCenter.x, worldCenter.y - (controller.height * 0.5f), worldCenter.z);
        Vector3 flatDelta = hit.point - footPos;
        flatDelta.y = 0f;

        if (flatDelta.magnitude > sphereRadius * 0.85f)
        {
            return false;
        }

        return true;
    }
}
