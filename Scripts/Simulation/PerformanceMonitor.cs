using UnityEngine;
using Unity.Profiling;

namespace RadiationSim.Simulation
{
    public class PerformanceMonitor : MonoBehaviour
    {
        public float CurrentFPS { get; private set; }
        public float CpuFrameTimeMs { get; private set; }
        public float GpuFrameTimeMs { get; private set; }

        private ProfilerRecorder _mainThreadRecorder;
        private ProfilerRecorder _renderThreadRecorder;
        private float _timer;
        private int _frames;

        private void OnEnable()
        {
            _mainThreadRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
            _renderThreadRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Gfx.WaitForPresentOnGfxThread", 15);
        }

        private void OnDisable()
        {
            _mainThreadRecorder.Dispose();
            _renderThreadRecorder.Dispose();
        }

        private void Update()
        {
            _frames++;
            _timer += Time.unscaledDeltaTime;

            if (_timer >= 0.5f)
            {
                CurrentFPS = _frames / _timer;
                _frames = 0;
                _timer = 0f;

                if (_mainThreadRecorder.Valid)
                    CpuFrameTimeMs = (float)(_mainThreadRecorder.LastValue * 1e-6);

                if (_renderThreadRecorder.Valid)
                    GpuFrameTimeMs = (float)(_renderThreadRecorder.LastValue * 1e-6);
            }
        }
    }
}
