using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    public class MagneticField : RadiationModifierBase
    {
        public float FieldStrength = 35f;
        public float Radius = 8f;

        private Renderer _rend;
        private void Awake() => _rend = GetComponentInChildren<Renderer>();

        private Vector3 GetCenter() => _rend != null ? _rend.bounds.center : transform.position;

        public override bool CheckIntersection(Vector3 from, Vector3 to, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            Vector3 center = GetCenter();
            if ((to - center).sqrMagnitude <= Radius * Radius)
            {
                hitPoint = to;
                hitNormal = Vector3.up;
                return true;
            }
            hitPoint = Vector3.zero;
            hitNormal = Vector3.zero;
            return false;
        }

        public override void AffectParticle(ref ParticleData particle, Vector3 hitPoint, Vector3 hitNormal, float deltaTime)
        {
            Vector3 B = Vector3.up * FieldStrength;
            Vector3 acceleration = particle.Charge * Vector3.Cross(particle.Velocity, B);
            particle.Velocity += acceleration * deltaTime;
        }
    }
}
