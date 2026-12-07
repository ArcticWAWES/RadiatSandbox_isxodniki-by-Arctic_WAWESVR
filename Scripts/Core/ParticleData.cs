using UnityEngine;

namespace RadiationSim.Core
{
    public struct ParticleData
    {
        public Vector3 Position;
        public Vector3 Velocity;
        public float Intensity;
        public float InitialIntensity;
        public float Charge;
        public float Lifetime;
        public float MaxLifetime;
        public bool IsActive;
    }
}
