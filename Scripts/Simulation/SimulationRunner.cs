using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    public class SimulationRunner : MonoBehaviour
    {
        [Header("Ссылки на сцене")]
        [SerializeField] private Transform _emitterTransform;
        [SerializeField] private ParticleRenderer _particleRenderer;

        [Header("Настройки симуляции")]
        [SerializeField] private int _maxParticles = 10000;
        [Range(0f, 5f)] public float SimulationSpeed = 1f;
        public bool IsPaused = false;

        [Header("Стартовые параметры излучателя")]
        public EmitterMode InitialMode = EmitterMode.Cone;
        public float InitialEmissionRate = 500f;
        public float InitialParticleSpeed = 10f;
        public float InitialConeAngle = 30f;

        public SimulationCore Core { get; private set; }

        private void Awake()
        {
            Core = new SimulationCore(_maxParticles);
            ApplyInitialEmitterSettings();
        }

        private void Start()
        {
            ApplyInitialEmitterSettings();
        }

        private void ApplyInitialEmitterSettings()
        {
            if (Core == null) return;
            Core.Mode = InitialMode;
            Core.EmissionRate = InitialEmissionRate;
            Core.ParticleSpeed = InitialParticleSpeed;
            Core.ConeAngle = InitialConeAngle;
        }

        private void Update()
        {
            if (IsPaused) return;

            if (_emitterTransform != null)
            {
                Core.EmitterPosition = _emitterTransform.position;
                Core.EmitterDirection = _emitterTransform.forward;
            }

            Core.Step(Time.deltaTime, SimulationSpeed);

            if (_particleRenderer != null)
            {
                _particleRenderer.Render(Core.Particles);
            }
        }
    }
}
