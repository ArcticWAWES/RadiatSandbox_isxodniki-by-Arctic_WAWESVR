using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    [RequireComponent(typeof(Collider))]
    public class MirrorObstacle : RadiationModifierBase
    {
        private Collider _collider;
        private void Awake() => _collider = GetComponent<Collider>();

        public override bool CheckIntersection(Vector3 from, Vector3 to, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            Vector3 dir = to - from;
            float dist = dir.magnitude;
            if (dist > 0.0001f && Physics.Raycast(from, dir.normalized, out RaycastHit hit, dist) && hit.collider == _collider)
            {
                hitPoint = hit.point;
                hitNormal = hit.normal;
                return true;
            }
            hitPoint = Vector3.zero;
            hitNormal = Vector3.zero;
            return false;
        }

        public override void AffectParticle(ref ParticleData particle, Vector3 hitPoint, Vector3 hitNormal, float deltaTime)
        {
            particle.Position = hitPoint + hitNormal * 0.02f;
            particle.Velocity = Vector3.Reflect(particle.Velocity, hitNormal);
        }
    }
}
