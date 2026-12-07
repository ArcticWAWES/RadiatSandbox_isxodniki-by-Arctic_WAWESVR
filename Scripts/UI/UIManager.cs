using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using RadiationSim.Core;
using RadiationSim.Simulation;
using RadiationSim.Interaction;

namespace RadiationSim.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Ссылки на системы")]
        [SerializeField] private SimulationRunner _runner;
        [SerializeField] private PerformanceMonitor _perfMonitor;
        [SerializeField] private InteractionController _interaction;
        [SerializeField] private DosimeterGridManager _dosimeterGrid;

        [Header("Инфо-панель (Дебаг)")]
        [SerializeField] private TextMeshProUGUI _debugStatsText;

        [Header("Глобальное управление")]
        [SerializeField] private Button _pauseButton;
        [SerializeField] private TextMeshProUGUI _pauseButtonText;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Slider _simSpeedSlider;
        [SerializeField] private TMP_Dropdown _sceneDropdown;

        [Header("Настройки излучателя")]
        [SerializeField] private TMP_Dropdown _emitterModeDropdown;
        [SerializeField] private Slider _emissionRateSlider;
        [SerializeField] private Slider _particleSpeedSlider;
        [SerializeField] private Slider _coneAngleSlider;

        [Header("Настройки сетки дозиметров")]
        [SerializeField] private Slider _gridSpacingSlider;
        [SerializeField] private Slider _dosimeterScaleSlider;

        [Header("Инспектор выделенного объекта")]
        [SerializeField] private GameObject _inspectorPanel;
        [SerializeField] private TextMeshProUGUI _selectedNameText;
        [SerializeField] private Slider _propertySlider;
        [SerializeField] private TextMeshProUGUI _propertyLabelText;

        private DraggableItem _currentSelected;
        private readonly Dictionary<DraggableItem, Vector3> _baseScales = new Dictionary<DraggableItem, Vector3>();

        private void Start()
        {
            if (_runner == null) _runner = FindObjectOfType<SimulationRunner>();
            if (_perfMonitor == null) _perfMonitor = FindObjectOfType<PerformanceMonitor>();
            if (_interaction == null) _interaction = FindObjectOfType<InteractionController>();
            if (_dosimeterGrid == null) _dosimeterGrid = FindObjectOfType<DosimeterGridManager>();

            BindGlobalControls();
            BindEmitterControls();
            BindDosimeterControls();
            BindInspectorControls();
        }

        private void BindGlobalControls()
        {
            if (_pauseButton != null)
            {
                _pauseButton.onClick.RemoveAllListeners();
                _pauseButton.onClick.AddListener(TogglePause);
            }

            if (_restartButton != null)
            {
                _restartButton.onClick.RemoveAllListeners();
                _restartButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
            }

            if (_simSpeedSlider != null && _runner != null)
            {
                _simSpeedSlider.value = _runner.SimulationSpeed;
                _simSpeedSlider.onValueChanged.RemoveAllListeners();
                _simSpeedSlider.onValueChanged.AddListener(val => _runner.SimulationSpeed = val);
            }

            if (_sceneDropdown != null)
            {
                int currentIdx = SceneManager.GetActiveScene().buildIndex;
                if (currentIdx >= 0 && currentIdx < _sceneDropdown.options.Count)
                {
                    _sceneDropdown.SetValueWithoutNotify(currentIdx);
                }

                _sceneDropdown.onValueChanged.RemoveAllListeners();
                _sceneDropdown.onValueChanged.AddListener(index =>
                {
                    if (index >= 0 && index < SceneManager.sceneCountInBuildSettings)
                    {
                        SceneManager.LoadScene(index);
                    }
                });
            }
        }

        private void BindEmitterControls()
        {
            if (_runner == null || _runner.Core == null) return;

            if (_emitterModeDropdown != null)
            {
                int modeIdx = (int)_runner.Core.Mode;
                if (modeIdx >= 0 && modeIdx < _emitterModeDropdown.options.Count)
                {
                    _emitterModeDropdown.SetValueWithoutNotify(modeIdx);
                }

                _emitterModeDropdown.onValueChanged.RemoveAllListeners();
                _emitterModeDropdown.onValueChanged.AddListener(idx =>
                {
                    _runner.Core.Mode = (EmitterMode)idx;
                });
            }

            if (_emissionRateSlider != null)
            {
                _emissionRateSlider.value = _runner.Core.EmissionRate;
                _emissionRateSlider.onValueChanged.RemoveAllListeners();
                _emissionRateSlider.onValueChanged.AddListener(val => _runner.Core.EmissionRate = val);
            }

            if (_particleSpeedSlider != null)
            {
                _particleSpeedSlider.value = _runner.Core.ParticleSpeed;
                _particleSpeedSlider.onValueChanged.RemoveAllListeners();
                _particleSpeedSlider.onValueChanged.AddListener(val => _runner.Core.ParticleSpeed = val);
            }

            if (_coneAngleSlider != null)
            {
                _coneAngleSlider.value = _runner.Core.ConeAngle;
                _coneAngleSlider.onValueChanged.RemoveAllListeners();
                _coneAngleSlider.onValueChanged.AddListener(val => _runner.Core.ConeAngle = val);
            }
        }

        private void BindDosimeterControls()
        {
            if (_dosimeterGrid == null) return;

            if (_gridSpacingSlider != null)
            {
                _gridSpacingSlider.value = _dosimeterGrid.Spacing;
                _gridSpacingSlider.onValueChanged.RemoveAllListeners();
                _gridSpacingSlider.onValueChanged.AddListener(val =>
                {
                    _dosimeterGrid.Spacing = val;
                    _dosimeterGrid.RebuildGrid();
                });
            }

            if (_dosimeterScaleSlider != null)
            {
                _dosimeterScaleSlider.value = _dosimeterGrid.SphereScale;
                _dosimeterScaleSlider.onValueChanged.RemoveAllListeners();
                _dosimeterScaleSlider.onValueChanged.AddListener(val =>
                {
                    _dosimeterGrid.SphereScale = val;
                    _dosimeterGrid.RebuildGrid();
                });
            }
        }

        private void BindInspectorControls()
        {
            if (_inspectorPanel != null) _inspectorPanel.SetActive(false);

            if (_interaction != null)
            {
                _interaction.OnSelectionChanged += OnObjectSelected;
            }
        }

        private void OnObjectSelected(DraggableItem item)
        {
            _currentSelected = item;

            if (_inspectorPanel == null) return;

            if (item == null)
            {
                _inspectorPanel.SetActive(false);
                return;
            }

            _inspectorPanel.SetActive(true);
            if (_selectedNameText != null) _selectedNameText.text = item.DisplayName;

            if (_propertySlider == null) return;
            _propertySlider.onValueChanged.RemoveAllListeners();

            ConcreteObstacle concrete = item.GetComponentInChildren<ConcreteObstacle>();
            if (concrete != null)
            {
                _propertySlider.minValue = 0.5f;
                _propertySlider.maxValue = 15f;
                _propertySlider.value = concrete.Density;
                UpdatePropertyLabel("Плотность", concrete.Density);
                _propertySlider.onValueChanged.AddListener(val =>
                {
                    concrete.Density = val;
                    UpdatePropertyLabel("Плотность", val);
                });
                return;
            }

            MagneticField magnet = item.GetComponentInChildren<MagneticField>();
            if (magnet != null)
            {
                _propertySlider.minValue = -50f;
                _propertySlider.maxValue = 50f;
                _propertySlider.value = magnet.FieldStrength;
                UpdatePropertyLabel("Сила магнита", magnet.FieldStrength);
                _propertySlider.onValueChanged.AddListener(val =>
                {
                    magnet.FieldStrength = val;
                    UpdatePropertyLabel("Сила магнита", val);
                });
                return;
            }

            ModeratorZone moderator = item.GetComponentInChildren<ModeratorZone>();
            if (moderator != null)
            {
                _propertySlider.minValue = 0.2f;
                _propertySlider.maxValue = 20f;
                _propertySlider.value = moderator.SlowdownFactor;
                UpdatePropertyLabel("Замедление", moderator.SlowdownFactor);
                _propertySlider.onValueChanged.AddListener(val =>
                {
                    moderator.SlowdownFactor = val;
                    UpdatePropertyLabel("Замедление", val);
                });
                return;
            }

            // Запоминаем исходный масштаб объекта и меняем размер пропорционально от 0.4x до 2.5x
            if (!_baseScales.ContainsKey(item))
            {
                _baseScales[item] = item.transform.localScale;
            }
            Vector3 baseScale = _baseScales[item];
            float currentMult = baseScale.x != 0f ? item.transform.localScale.x / baseScale.x : 1f;

            _propertySlider.minValue = 0.4f;
            _propertySlider.maxValue = 2.5f;
            _propertySlider.SetValueWithoutNotify(currentMult);
            UpdatePropertyLabel("Размер", currentMult);
            _propertySlider.onValueChanged.AddListener(val =>
            {
                item.transform.localScale = baseScale * val;
                UpdatePropertyLabel("Размер", val);
            });
        }

        private void UpdatePropertyLabel(string title, float value)
        {
            if (_propertyLabelText != null)
                _propertyLabelText.text = $"{title}: {value:F1}";
        }

        private void TogglePause()
        {
            if (_runner == null) return;
            _runner.IsPaused = !_runner.IsPaused;
            if (_pauseButtonText != null)
                _pauseButtonText.text = _runner.IsPaused ? "Продолжить" : "Пауза";
        }

        private void Update()
        {
            if (_debugStatsText != null && _perfMonitor != null && _runner != null && _runner.Core != null)
            {
                int activeParticles = 0;
                var particles = _runner.Core.Particles;
                for (int i = 0; i != particles.Length; i++)
                {
                    if (particles[i].IsActive) activeParticles++;
                }
                int objCount = FindObjectsOfType<DraggableItem>().Length;
                _debugStatsText.text =
                    $"FPS: {_perfMonitor.CurrentFPS:F0}\n" +
                    $"CPU: {_perfMonitor.CpuFrameTimeMs:F2} ms\n" +
                    $"GPU: {_perfMonitor.GpuFrameTimeMs:F2} ms\n" +
                    $"Частиц: {activeParticles}\n" +
                    $"Объектов: {objCount}";
            }
        }
    }
}