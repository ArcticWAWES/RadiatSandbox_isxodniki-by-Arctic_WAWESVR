using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    public abstract class RadiationModifierBase : MonoBehaviour, IRadiationModifier
    {
        protected SimulationRunner Runner;

        protected virtual void OnEnable()
        {
            Runner = FindObjectOfType<SimulationRunner>();
            if (Runner != null && Runner.Core != null)
            {
                Runner.Core.RegisterModifier(this);
            }
        }

        protected virtual void Start()
        {
            // На случай, если OnEnable сработал раньше Awake у SimulationRunner
            if (Runner == null)
            {
                Runner = FindObjectOfType<SimulationRunner>();
                if (Runner != null && Runner.Core != null)
                {
                    Runner.Core.RegisterModifier(this);
                }
            }
        }

        protected virtual void OnDisable()
        {
            if (Runner != null && Runner.Core != null)
            {
                Runner.Core.UnregisterModifier(this);
            }
        }

        public abstract bool CheckIntersection(Vector3 from, Vector3 to, out Vector3 hitPoint, out Vector3 hitNormal);
        public abstract void AffectParticle(ref ParticleData particle, Vector3 hitPoint, Vector3 hitNormal, float deltaTime);
    }
}

