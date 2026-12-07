using UnityEngine;
using RadiationSim.Core;

namespace RadiationSim.Simulation
{
    public class ParticleRenderer : MonoBehaviour
    {
        [SerializeField] private Mesh _particleMesh;
        [SerializeField] private Material _particleMaterial;
        [SerializeField] private float _particleScale = 10f;

        private readonly Matrix4x4[] _matrices = new Matrix4x4[1023];

        public void Render(ParticleData[] particles)
        {
            if (_particleMesh == null || _particleMaterial == null) return;

            int batchIndex = 0;
            Vector3 scale = Vector3.one * _particleScale;

            for (int i = 0; i != particles.Length; i++)
            {
                if (!particles[i].IsActive) continue;

                _matrices[batchIndex] = Matrix4x4.TRS(particles[i].Position, Quaternion.identity, scale);
                batchIndex++;

                if (batchIndex == 1023)
                {
                    Graphics.DrawMeshInstanced(_particleMesh, 0, _particleMaterial, _matrices, batchIndex);
                    batchIndex = 0;
                }
            }

            if (batchIndex != 0)
            {
                Graphics.DrawMeshInstanced(_particleMesh, 0, _particleMaterial, _matrices, batchIndex);
            }
        }
    }
}
