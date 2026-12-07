using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    public class ModeratorZone : RadiationModifierBase
    {
        [Range(0.1f, 20f)] public float SlowdownFactor = 5.0f;

        private Renderer _rend;
        private void Awake() => _rend = GetComponentInChildren<Renderer>();

        public override bool CheckIntersection(Vector3 from, Vector3 to, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            if (_rend != null && _rend.bounds.Contains(to))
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
            // Плавное вязкое торможение без полной остановки в мертвый ноль,
            // чтобы облако медленно текло через газ и не зависало в пустоте при сдвиге куба
            float damping = Mathf.Exp(-SlowdownFactor * 0.35f * deltaTime);
            particle.Velocity *= damping;

            // Сохраняем минимальный остаточный импульс, чтобы частицы не замерзали навсегда
            if (particle.Velocity.sqrMagnitude < 0.25f)
            {
                particle.Velocity = particle.Velocity.normalized * 0.5f;
            }
        }
    }
}
