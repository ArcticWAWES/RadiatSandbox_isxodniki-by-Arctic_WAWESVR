using UnityEngine;

namespace RadiationSim.Simulation
{
    public class AutoSceneFixer : MonoBehaviour
    {
        private void Start()
        {
            Physics.queriesHitTriggers = true;

            if (Camera.main != null)
            {
                Camera.main.transform.position = new Vector3(0f, 22f, -23f);
                Camera.main.transform.rotation = Quaternion.Euler(34f, 0f, 0f);
            }

            SimulationRunner runner = FindObjectOfType<SimulationRunner>();
            DosimeterGridManager grid = FindObjectOfType<DosimeterGridManager>();
            if (grid != null && runner != null)
            {
                var field = typeof(DosimeterGridManager).GetField("_runner", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null) field.SetValue(grid, runner);
            }

            BindModifierToMesh<LeadObstacle>("Obstacle_Lead", false);
            BindModifierToMesh<ConcreteObstacle>("Obstacle_Concrete", false);
            BindModifierToMesh<MirrorObstacle>("Mirror", false);

            var moderator = BindModifierToMesh<ModeratorZone>("Moderator", true);
            if (moderator != null) moderator.SlowdownFactor = 0.5f;


            var magnet = BindModifierToMesh<MagneticField>("Magnet", true);
            if (magnet != null)
            {
                magnet.Radius = 8f;
                magnet.FieldStrength = 30f;
            }

            var graphite = BindModifierToMesh<GraphiteRod>("GraphiteRod", false);
            if (graphite != null)
            {
                graphite.CriticalDose = 80f;
                graphite.BurstParticlesCount = 80;
                graphite.SecondarySpeed = 12f;
            }

            if (runner != null && runner.Core != null)
            {
                foreach (var item in FindObjectsOfType<RadiationModifierBase>())
                {
                    runner.Core.RegisterModifier(item);
                }
            }
        }

        private T BindModifierToMesh<T>(string objName, bool isTrigger) where T : RadiationModifierBase
        {
            GameObject root = GameObject.Find(objName);
            if (root == null) return null;

            MeshRenderer mr = root.GetComponentInChildren<MeshRenderer>();
            if (mr == null) return null;

            BoxCollider col = mr.gameObject.GetComponent<BoxCollider>();
            if (col == null) col = mr.gameObject.AddComponent<BoxCollider>();
            col.isTrigger = isTrigger;

            T oldComp = root.GetComponent<T>();
            if (oldComp != null && oldComp.gameObject != mr.gameObject)
            {
                Destroy(oldComp);
            }

            T targetComp = mr.gameObject.GetComponent<T>();
            if (targetComp == null)
            {
                targetComp = mr.gameObject.AddComponent<T>();
            }
            return targetComp;
        }
    }
}
