using System;
using System.Collections.Generic;
using UnityEngine;

namespace RadiationSim.Core
{
    public enum EmitterMode { Omnidirectional, Cone, Beam }

    public class SimulationCore
    {
        public ParticleData[] Particles;
        public int ActiveParticlesCount { get; private set; }

        public Vector3 EmitterPosition;
        public Vector3 EmitterDirection = Vector3.forward;
        public EmitterMode Mode = EmitterMode.Cone;
        public float ConeAngle = 30f;
        public float EmissionRate = 500f;
        public float BaseIntensity = 100f;
        public float ParticleSpeed = 10f;
        public float ParticleCharge = 1f;

        private readonly List<IRadiationModifier> _modifiers = new List<IRadiationModifier>();
        private float _spawnAccumulator;

        public event Action<int> OnActiveParticlesChanged;

        public SimulationCore(int maxParticles = 10000)
        {
            Particles = new ParticleData[maxParticles];
        }

        public void RegisterModifier(IRadiationModifier mod)
        {
            if (!_modifiers.Contains(mod)) _modifiers.Add(mod);
        }

        public void UnregisterModifier(IRadiationModifier mod)
        {
            _modifiers.Remove(mod);
        }

        public void Step(float deltaTime, float simulationSpeed)
        {
            float dt = deltaTime * simulationSpeed;
            if (dt <= 0f) return;

            SpawnParticles(dt);
            UpdateParticles(dt);

            OnActiveParticlesChanged?.Invoke(ActiveParticlesCount);
        }

        public void EmitBurst(Vector3 origin, int count, float intensity, float speed)
        {
            for (int i = 0; i != Particles.Length && count > 0; i++)
            {
                if (!Particles[i].IsActive)
                {
                    ref ParticleData p = ref Particles[i];
                    p.IsActive = true;
                    p.Position = origin;
                    p.InitialIntensity = intensity;
                    p.Intensity = intensity;
                    p.Charge = ParticleCharge;
                    p.MaxLifetime = UnityEngine.Random.Range(3f, 5f);
                    p.Lifetime = p.MaxLifetime;
                    p.Velocity = UnityEngine.Random.onUnitSphere * speed;
                    count--;
                }
            }
        }

        private void SpawnParticles(float dt)
        {
            _spawnAccumulator += EmissionRate * dt;
            int toSpawn = Mathf.FloorToInt(_spawnAccumulator);
            _spawnAccumulator -= toSpawn;

            for (int i = 0; i != Particles.Length && toSpawn > 0; i++)
            {
                if (!Particles[i].IsActive)
                {
                    InitParticle(ref Particles[i]);
                    toSpawn--;
                }
            }
        }

        private void InitParticle(ref ParticleData p)
        {
            p.IsActive = true;
            p.Position = EmitterPosition;
            p.InitialIntensity = BaseIntensity;
            p.Intensity = BaseIntensity;
            p.Charge = ParticleCharge;
            p.MaxLifetime = UnityEngine.Random.Range(4f, 6f);
            p.Lifetime = p.MaxLifetime;

            Vector3 dir = EmitterDirection.normalized;
            if (Mode == EmitterMode.Omnidirectional)
                dir = UnityEngine.Random.onUnitSphere;
            else if (Mode == EmitterMode.Cone)
                dir = GetRandomConeDirection(dir, ConeAngle);

            p.Velocity = dir * ParticleSpeed;
        }

        private void UpdateParticles(float dt)
        {
            int activeCount = 0;

            for (int i = 0; i != Particles.Length; i++)
            {
                if (!Particles[i].IsActive) continue;

                ref ParticleData p = ref Particles[i];
                p.Lifetime -= dt;
                if (p.Lifetime <= 0f)
                {
                    p.IsActive = false;
                    continue;
                }

                Vector3 nextPos = p.Position + p.Velocity * dt;

                for (int m = 0; m != _modifiers.Count; m++)
                {
                    if (_modifiers[m].CheckIntersection(p.Position, nextPos, out Vector3 hitPoint, out Vector3 hitNormal))
                    {
                        _modifiers[m].AffectParticle(ref p, hitPoint, hitNormal, dt);
                    }
                }

                p.Position += p.Velocity * dt;

                float distSqr = (p.Position - EmitterPosition).sqrMagnitude;
                p.Intensity = p.InitialIntensity / (1f + distSqr * 0.1f);

                activeCount++;
            }

            ActiveParticlesCount = activeCount;
        }

        private Vector3 GetRandomConeDirection(Vector3 forward, float angle)
        {
            float rad = angle * 0.5f * Mathf.Deg2Rad;
            Vector3 randomDir = Vector3.Slerp(forward, UnityEngine.Random.onUnitSphere, UnityEngine.Random.Range(0f, rad / Mathf.PI));
            return randomDir.normalized;
        }
    }
}
