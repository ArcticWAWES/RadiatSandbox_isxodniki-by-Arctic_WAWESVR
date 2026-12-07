using System.Collections.Generic;
using UnityEngine;
using RadiationSim.Core;
using RadiationSim.Interaction;

namespace RadiationSim.Simulation
{
    public class DosimeterGridManager : MonoBehaviour
    {
        [Header("Ссылки")]
        [SerializeField] private SimulationRunner _runner;
        [SerializeField] private GameObject _dosimeterPrefab;

        [Header("Настройки сетки")]
        public Vector3Int GridSize = new Vector3Int(5, 3, 5);
        public float Spacing = 2.0f;
        public float SphereScale = 0.6f;
        public float DetectionRadius = 3.0f;
        public float MaxDisplayIntensity = 200f;

        [Header("Градиент цвета")]
        public Gradient RadiationGradient;

        private readonly List<Renderer[]> _sphereRenderers = new List<Renderer[]>();
        private readonly List<Transform> _spheres = new List<Transform>();
        private MaterialPropertyBlock _propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            _propBlock = new MaterialPropertyBlock();
            if (_runner == null) _runner = FindObjectOfType<SimulationRunner>();

            RadiationGradient = new Gradient();
            RadiationGradient.SetKeys(
                new[] {
                    new GradientColorKey(Color.green, 0.0f),
                    new GradientColorKey(Color.yellow, 0.5f),
                    new GradientColorKey(Color.red, 1.0f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
            );
        }

        private void Start()
        {
            if (_runner == null) _runner = FindObjectOfType<SimulationRunner>();
            RebuildGrid();
        }

        public void RebuildGrid()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
            _sphereRenderers.Clear();
            _spheres.Clear();

            if (_dosimeterPrefab == null) return;

            Vector3 offset = new Vector3(
                (GridSize.x - 1) * Spacing * 0.5f,
                0f,
                (GridSize.z - 1) * Spacing * 0.5f
            );

            for (int x = 0; x != GridSize.x; x++)
            {
                for (int y = 0; y != GridSize.y; y++)
                {
                    for (int z = 0; z != GridSize.z; z++)
                    {
                        Vector3 pos = transform.position + new Vector3(x * Spacing, y * Spacing, z * Spacing) - offset;
                        GameObject obj = Instantiate(_dosimeterPrefab, pos, Quaternion.identity, transform);
                        obj.transform.localScale = Vector3.one * SphereScale;

                        // Делаем каждую сферу-дозиметр интерактивной для клика и перетаскивания мышью
                        if (obj.GetComponentInChildren<Collider>() == null)
                        {
                            SphereCollider col = obj.AddComponent<SphereCollider>();
                            col.radius = 0.6f;
                        }
                        DraggableItem drag = obj.GetComponent<DraggableItem>();
                        if (drag == null) drag = obj.AddComponent<DraggableItem>();
                        drag.DisplayName = "Сфера-дозиметр";
                        drag.CanMove = true;
                        drag.CanRotate = false;

                        Renderer[] rends = obj.GetComponentsInChildren<Renderer>();
                        if (rends != null && rends.Length != 0)
                        {
                            _sphereRenderers.Add(rends);
                            _spheres.Add(obj.transform);
                        }
                    }
                }
            }
        }

        private void Update()
        {
            if (_runner == null) _runner = FindObjectOfType<SimulationRunner>();
            if (_runner == null || _runner.Core == null || _spheres.Count == 0) return;

            ParticleData[] particles = _runner.Core.Particles;
            float radSqr = DetectionRadius * DetectionRadius;

            for (int s = 0; s != _spheres.Count; s++)
            {
                Vector3 spherePos = _spheres[s].position;
                float totalIntensity = 0f;

                for (int p = 0; p != particles.Length; p++)
                {
                    if (!particles[p].IsActive) continue;

                    if ((particles[p].Position - spherePos).sqrMagnitude <= radSqr)
                    {
                        totalIntensity += particles[p].Intensity;
                    }
                }

                float t = Mathf.Clamp01(totalIntensity / MaxDisplayIntensity);
                Color targetColor = RadiationGradient.Evaluate(t);

                Renderer[] rends = _sphereRenderers[s];
                for (int r = 0; r != rends.Length; r++)
                {
                    rends[r].GetPropertyBlock(_propBlock);
                    _propBlock.SetColor(BaseColorId, targetColor);
                    _propBlock.SetColor(ColorId, targetColor);
                    _propBlock.SetColor(EmissionColorId, targetColor * 0.6f);
                    rends[r].SetPropertyBlock(_propBlock);
                }
            }
        }
    }
}
