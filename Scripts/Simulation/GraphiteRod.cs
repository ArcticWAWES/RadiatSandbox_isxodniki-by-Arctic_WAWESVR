using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    public class GraphiteRod : RadiationModifierBase
    {
        public float CriticalDose = 800f;
        public int BurstParticlesCount = 25;
        public float SecondaryIntensity = 8f;
        public float SecondarySpeed = 12f;

        public float CurrentDose { get; private set; }
        private Renderer _rend;

        private void Awake() => _rend = GetComponentInChildren<Renderer>();

        public override bool CheckIntersection(Vector3 from, Vector3 to, out Vector3 hitPoint, out Vector3 hitNormal)
        {
            if (_rend != null)
            {
                Bounds b = _rend.bounds;
                b.Expand(1.5f);
                // Поглощаем только частицы, летящие ВНУТРЬ стержня, а вылетающие наружу пропускаем
                Vector3 center = b.center;
                bool movingInward = Vector3.Dot((to - from), (center - from)) > 0f;
                if (movingInward && b.Contains(to))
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
            CurrentDose += particle.Intensity;
            particle.IsActive = false;

            if (CurrentDose >= CriticalDose && Runner != null && Runner.Core != null)
            {
                CurrentDose = 0f;
                Vector3 center = _rend != null ? _rend.bounds.center : transform.position;
                Runner.Core.EmitBurst(center, BurstParticlesCount, SecondaryIntensity, SecondarySpeed);
            }
        }
    }
}
