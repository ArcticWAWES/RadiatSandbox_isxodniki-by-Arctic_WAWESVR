using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RadiationSim.Interaction
{
    public class InteractionController : MonoBehaviour
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float _rotateSpeed = 90f;

        public DraggableItem SelectedItem { get; private set; }
        public event Action<DraggableItem> OnSelectionChanged;

        private DraggableItem _draggedItem;
        private Plane _dragPlane;
        private Vector3 _dragOffset;

        private void Awake()
        {
            if (_mainCamera == null) _mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_mainCamera == null) _mainCamera = Camera.main;
            if (_mainCamera == null) return;

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            HandleMouseDown();
            HandleMouseDrag();
            HandleMouseUp();
            HandleRotation();
        }

        private void HandleMouseDown()
        {
            if (!Input.GetMouseButtonDown(0)) return;

            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit[] hits = Physics.RaycastAll(ray, 1000f);
            
            // Сортируем попадания от ближайшего к дальнему
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            for (int i = 0; i != hits.Length; i++)
            {
                DraggableItem item = hits[i].collider.GetComponentInParent<DraggableItem>();
                if (item != null)
                {
                    SelectItem(item);

                    if (item.CanMove)
                    {
                        _draggedItem = item;
                        Vector3 planeNormal = Input.GetKey(KeyCode.LeftShift) ? -_mainCamera.transform.forward : Vector3.up;
                        _dragPlane = new Plane(planeNormal, item.transform.position);

                        if (_dragPlane.Raycast(ray, out float enter))
                        {
                            _dragOffset = item.transform.position - ray.GetPoint(enter);
                        }
                    }
                    return;
                }
            }

            SelectItem(null);
        }

        private void HandleMouseDrag()
        {
            if (_draggedItem == null || !Input.GetMouseButton(0)) return;

            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            if (_dragPlane.Raycast(ray, out float enter))
            {
                _draggedItem.transform.position = ray.GetPoint(enter) + _dragOffset;
            }
        }

        private void HandleMouseUp()
        {
            if (Input.GetMouseButtonUp(0))
                _draggedItem = null;
        }

        private void HandleRotation()
        {
            if (SelectedItem == null || !SelectedItem.CanRotate) return;

            float rotInput = 0f;
            if (Input.GetKey(KeyCode.Q)) rotInput = -1f;
            if (Input.GetKey(KeyCode.E)) rotInput = 1f;
            rotInput += Input.mouseScrollDelta.y * 10f;

            if (Mathf.Abs(rotInput) > 0.01f)
            {
                // Вращаем вокруг вертикальной оси без искажения масштаба дочерних объектов
                SelectedItem.transform.rotation = Quaternion.Euler(0f, rotInput * _rotateSpeed * Time.deltaTime, 0f) * SelectedItem.transform.rotation;
            }
        }


        public void SelectItem(DraggableItem newItem)
        {
            if (SelectedItem == newItem) return;

            if (SelectedItem != null) SelectedItem.SetSelected(false);
            SelectedItem = newItem;
            if (SelectedItem != null) SelectedItem.SetSelected(true);

            OnSelectionChanged?.Invoke(SelectedItem);
        }
    }
}
