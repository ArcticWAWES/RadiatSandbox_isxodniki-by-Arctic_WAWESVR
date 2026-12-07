using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    public class ConcreteObstacle : RadiationModifierBase
    {
        [Range(0.1f, 15f)] public float Density = 3.0f;

        private Renderer _rend;
        private void Awake() => _rend = GetComponentInChildren<Renderer>();

        public override bool CheckIntersection(Vector3 from, Vector3 to, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            if (_rend != null)
            {
                Bounds b = _rend.bounds;
                b.Expand(0.3f);
                if (b.Contains(to))
                {
                    hitPoint = to;
                    hitNormal = Vector3.up;
                    return true;
                }
            }
            hitPoint = Vector3.zero;
            hitNormal = Vector3.zero;
            return false;
        }

        public override void AffectParticle(ref ParticleData particle, Vector3 hitPoint, Vector3 hitNormal, float deltaTime)
        {
            float step = particle.Velocity.magnitude * deltaTime;
            particle.Intensity *= Mathf.Exp(-Density * step);

            // Чем выше плотность бетона, тем большая доля частиц поглощается в толще блока
            float absorbChance = Mathf.Clamp01(Density * deltaTime * 1.5f);
            if (particle.Intensity < 5f || Random.value < absorbChance)
            {
                particle.IsActive = false;
            }
        }
    }
}
