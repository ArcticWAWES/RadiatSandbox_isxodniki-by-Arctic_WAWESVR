using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RadiationSim.Simulation;
using RadiationSim.Interaction;

namespace RadiationSim.UI
{
    public class RuntimeExtrasBuilder : MonoBehaviour
    {
        [Header("Текстуры Алины (спрайты UI)")]
        public Sprite PanelBackgroundSprite;
        public Sprite ButtonSprite;

        [Header("Префабы для спавна в игре")]
        public GameObject LeadPrefab;
        public GameObject ConcretePrefab;
        public GameObject MirrorPrefab;
        public GameObject MagnetPrefab;
        public GameObject ModeratorPrefab;
        public GameObject GraphitePrefab;

        private DosimeterGridManager _grid;
        private SimulationRunner _runner;
        private InteractionController _interaction;
        private TextMeshProUGUI _countLabel;
        private TextMeshProUGUI _sizeLabel;
        private TextMeshProUGUI _spacingLabel;

        private void Start()
        {
            Physics.queriesHitTriggers = true;
            _grid = FindObjectOfType<DosimeterGridManager>();
            _runner = FindObjectOfType<SimulationRunner>();
            _interaction = FindObjectOfType<InteractionController>();

            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null) return;

            BuildExtrasPanel(canvas.transform);
        }

        private void BuildExtrasPanel(Transform canvasParent)
        {
            GameObject panelObj = new GameObject("ExtrasAndDosimetersPanel");
            panelObj.transform.SetParent(canvasParent, false);

            RectTransform rt = panelObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -10f);
            rt.sizeDelta = new Vector2(380f, 265f);

            Image bg = panelObj.AddComponent<Image>();
            if (PanelBackgroundSprite != null)
            {
                bg.sprite = PanelBackgroundSprite;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            else
            {
                bg.color = new Color(0.12f, 0.14f, 0.18f, 0.85f);
            }

            if (_grid != null)
            {
                _countLabel = CreateLabel(panelObj.transform, $"Кол-во дозиметров: {_grid.GridSize.x}x{_grid.GridSize.y}x{_grid.GridSize.z}", new Vector2(0f, -16f));
                Slider countSlider = CreateSlider(panelObj.transform, new Vector2(0f, -38f), 2f, 8f, _grid.GridSize.x, true);
                countSlider.onValueChanged.AddListener(val =>
                {
                    int n = Mathf.RoundToInt(val);
                    int y = Mathf.Max(1, n / 2);
                    _grid.GridSize = new Vector3Int(n, y, n);
                    _grid.RebuildGrid();
                    _countLabel.text = $"Кол-во дозиметров: {n}x{y}x{n}";
                });

                _sizeLabel = CreateLabel(panelObj.transform, $"Размер дозиметров: {_grid.SphereScale:F1}", new Vector2(0f, -66f));
                Slider sizeSlider = CreateSlider(panelObj.transform, new Vector2(0f, -88f), 0.2f, 1.8f, _grid.SphereScale, false);
                sizeSlider.onValueChanged.AddListener(val =>
                {
                    _grid.SphereScale = val;
                    _grid.RebuildGrid();
                    _sizeLabel.text = $"Размер дозиметров: {val:F1}";
                });

                _spacingLabel = CreateLabel(panelObj.transform, $"Расстояние (шаг): {_grid.Spacing:F1}", new Vector2(0f, -116f));
                Slider spacingSlider = CreateSlider(panelObj.transform, new Vector2(0f, -138f), 0.8f, 4.5f, _grid.Spacing, false);
                spacingSlider.onValueChanged.AddListener(val =>
                {
                    _grid.Spacing = val;
                    _grid.RebuildGrid();
                    _spacingLabel.text = $"Расстояние (шаг): {val:F1}";
                });
            }

            CreateLabel(panelObj.transform, "Добавить объект на сцену:", new Vector2(0f, -166f));

            CreateButton(panelObj.transform, "+ Свинец", new Vector2(-122f, -194f), new Vector2(114f, 26f), () => SpawnObject<LeadObstacle>(LeadPrefab, "Свинцовый экран", "Obstacle_Lead", 100f, false));
            CreateButton(panelObj.transform, "+ Бетон", new Vector2(0f, -194f), new Vector2(114f, 26f), () => SpawnObject<ConcreteObstacle>(ConcretePrefab, "Бетонный блок", "Obstacle_Concrete", 100f, false));
            CreateButton(panelObj.transform, "+ Зеркало", new Vector2(122f, -194f), new Vector2(114f, 26f), () => SpawnObject<MirrorObstacle>(MirrorPrefab, "Зеркало", "Mirror", 1f, false));

            CreateButton(panelObj.transform, "+ Магнит", new Vector2(-122f, -226f), new Vector2(114f, 26f), () => SpawnObject<MagneticField>(MagnetPrefab, "Магнит", "Magnet", 10f, true));
            CreateButton(panelObj.transform, "+ Замедл.", new Vector2(0f, -226f), new Vector2(114f, 26f), () => SpawnObject<ModeratorZone>(ModeratorPrefab, "Замедлитель", "Moderator", 1f, true));
            CreateButton(panelObj.transform, "+ Графит", new Vector2(122f, -226f), new Vector2(114f, 26f), () => SpawnObject<GraphiteRod>(GraphitePrefab, "Графитовый стержень", "GraphiteRod", 1f, false));

            CreateButton(panelObj.transform, "Удалить выбранный объект", new Vector2(0f, -252f), new Vector2(358f, 22f), DeleteSelectedObject, new Color(0.85f, 0.3f, 0.3f, 1f));
        }

        private void SpawnObject<T>(GameObject prefab, string itemName, string sceneTemplateName, float fallbackScale, bool isTrigger) where T : RadiationModifierBase
        {
            if (prefab == null) return;

            Vector3 spawnPos = new Vector3(Random.Range(-2f, 2f), 1.5f, Random.Range(-2f, 2f));
            GameObject instance = Instantiate(prefab, spawnPos, Quaternion.identity);

            // Подбираем правильный масштаб: копируем с эталонного объекта на сцене или ставим заданный
            GameObject existing = GameObject.Find(sceneTemplateName);
            if (existing != null)
            {
                instance.transform.localScale = existing.transform.localScale;
            }
            else if (instance.transform.localScale == Vector3.one && fallbackScale > 1f)
            {
                instance.transform.localScale = Vector3.one * fallbackScale;
            }

            // Привязываем коллайдер, выделение и скрипт физики прямо к мешу, чтобы луч сразу видел объект
            MeshRenderer mr = instance.GetComponentInChildren<MeshRenderer>();
            GameObject targetObj = mr != null ? mr.gameObject : instance;

            BoxCollider col = targetObj.GetComponent<BoxCollider>();
            if (col == null) col = targetObj.AddComponent<BoxCollider>();
            col.isTrigger = isTrigger;

            DraggableItem drag = targetObj.GetComponent<DraggableItem>();
            if (drag == null) drag = targetObj.AddComponent<DraggableItem>();
            drag.DisplayName = itemName;

            T oldMod = instance.GetComponent<T>();
            if (oldMod != null && oldMod.gameObject != targetObj)
            {
                Destroy(oldMod);
            }

            T activeMod = targetObj.GetComponent<T>();
            if (activeMod == null)
            {
                activeMod = targetObj.AddComponent<T>();
            }

            if (activeMod is MagneticField mag)
            {
                mag.Radius = 8f;
                mag.FieldStrength = 30f;
            }
            else if (activeMod is ModeratorZone modZone)
            {
                modZone.SlowdownFactor = 1.5f;
            }
            else if (activeMod is GraphiteRod rod)
            {
                rod.CriticalDose = 800f;
                rod.BurstParticlesCount = 25;
                rod.SecondarySpeed = 8f;
            }

            if (_runner != null && _runner.Core != null)
            {
                _runner.Core.RegisterModifier(activeMod);
            }
        }

        private void DeleteSelectedObject()
        {
            if (_interaction != null && _interaction.SelectedItem != null)
            {
                GameObject toDestroy = _interaction.SelectedItem.gameObject;
                Destroy(toDestroy);
            }
        }

        private TextMeshProUGUI CreateLabel(Transform parent, string text, Vector2 pos)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(355f, 22f);

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 15f;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.color = Color.white;
            return tmp;
        }

        private void CreateButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick, Color? tintColor = null)
        {
            GameObject btnGo = new GameObject("Btn_" + label);
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Image img = btnGo.AddComponent<Image>();
            if (ButtonSprite != null)
            {
                img.sprite = ButtonSprite;
                img.type = Image.Type.Sliced;
                img.color = tintColor ?? Color.white;
            }
            else
            {
                img.color = tintColor ?? new Color(0.22f, 0.45f, 0.65f, 1f);
            }

            Button btn = btnGo.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            GameObject txtGo = new GameObject("Text");
            txtGo.transform.SetParent(btnGo.transform, false);
            RectTransform txtRt = txtGo.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 13f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
        }

        private Slider CreateSlider(Transform parent, Vector2 pos, float min, float max, float current, bool wholeNumbers)
        {
            GameObject sliderGo = new GameObject("Slider");
            sliderGo.transform.SetParent(parent, false);
            RectTransform rt = sliderGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(355f, 16f);

            Image bg = sliderGo.AddComponent<Image>();
            bg.color = new Color(0.3f, 0.35f, 0.4f, 1f);

            GameObject fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(sliderGo.transform, false);
            RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
            fillAreaRt.anchorMin = Vector2.zero;
            fillAreaRt.anchorMax = Vector2.one;
            fillAreaRt.sizeDelta = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRt = fill.AddComponent<RectTransform>();
            fillRt.sizeDelta = Vector2.zero;
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.1f, 0.8f, 1f, 1f);

            GameObject handleArea = new GameObject("HandleArea");
            handleArea.transform.SetParent(sliderGo.transform, false);
            RectTransform handleAreaRt = handleArea.AddComponent<RectTransform>();
            handleAreaRt.anchorMin = Vector2.zero;
            handleAreaRt.anchorMax = Vector2.one;
            handleAreaRt.sizeDelta = Vector2.zero;

            GameObject handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform handleRt = handle.AddComponent<RectTransform>();
            handleRt.sizeDelta = new Vector2(14f, 20f);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.color = Color.white;
            Slider slider = sliderGo.AddComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = handleRt;
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = wholeNumbers;
            slider.value = current;
            return slider;
        }
    }
}