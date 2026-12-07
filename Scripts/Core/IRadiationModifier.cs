using UnityEngine;

namespace RadiationSim.Core
{
    public interface IRadiationModifier
    {
        bool CheckIntersection(Vector3 from, Vector3 to, out Vector3 hitPoint, out Vector3 hitNormal);
        void AffectParticle(ref ParticleData particle, Vector3 hitPoint, Vector3 hitNormal, float deltaTime);
    }
}

