using UnityEngine;

namespace RadiationSim.Interaction
{
    public class DraggableItem : MonoBehaviour
    {
        public string DisplayName = "Объект";
        public bool CanMove = true;
        public bool CanRotate = true;

        private LineRenderer _outlineBox;
        private MeshFilter _mf;

        private void Awake()
        {
            _mf = GetComponentInChildren<MeshFilter>();
            CreateOutlineBox();
            SetSelected(false);
        }

        private void CreateOutlineBox()
        {
            GameObject outlineObj = new GameObject("SelectionOutline");
            outlineObj.transform.SetParent(transform, false);

            _outlineBox = outlineObj.AddComponent<LineRenderer>();
            _outlineBox.useWorldSpace = true;
            _outlineBox.loop = false;
            _outlineBox.startWidth = 0.06f;
            _outlineBox.endWidth = 0.06f;
            _outlineBox.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _outlineBox.receiveShadows = false;

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) unlit = Shader.Find("Sprites/Default");
            _outlineBox.material = new Material(unlit);
            _outlineBox.material.color = new Color(0.1f, 0.9f, 1f, 1f);
        }

        private void LateUpdate()
        {
            if (_outlineBox == null || !_outlineBox.enabled) return;

            if (_mf == null || _mf.sharedMesh == null) return;

            Bounds b = _mf.sharedMesh.bounds;
            Vector3 min = b.min;
            Vector3 max = b.max;
            Transform t = _mf.transform;

            // Переводим локальные вершины меша в мировые координаты с учетом его точного поворота и масштаба
            Vector3 p000 = t.TransformPoint(new Vector3(min.x, min.y, min.z));
            Vector3 p100 = t.TransformPoint(new Vector3(max.x, min.y, min.z));
            Vector3 p101 = t.TransformPoint(new Vector3(max.x, min.y, max.z));
            Vector3 p001 = t.TransformPoint(new Vector3(min.x, min.y, max.z));

            Vector3 p010 = t.TransformPoint(new Vector3(min.x, max.y, min.z));
            Vector3 p110 = t.TransformPoint(new Vector3(max.x, max.y, min.z));
            Vector3 p111 = t.TransformPoint(new Vector3(max.x, max.y, max.z));
            Vector3 p011 = t.TransformPoint(new Vector3(min.x, max.y, max.z));

            Vector3[] pts = new Vector3[]
            {
                p000, p100, p101, p001, p000,
                p010, p110, p100, p110,
                p111, p101, p111,
                p011, p001, p011,
                p010
            };

            _outlineBox.positionCount = pts.Length;
            _outlineBox.SetPositions(pts);
        }

        public void SetSelected(bool isSelected)
        {
            if (_outlineBox != null)
            {
                _outlineBox.enabled = isSelected;
            }
        }
    }
}
