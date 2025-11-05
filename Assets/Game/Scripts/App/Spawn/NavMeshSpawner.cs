using Game.Core.Spawn;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Game.App.Spawn
{
    public class NavMeshSpawner<T> : UnityObjectSpawner<T> where T : UnityEngine.Object
    {
        [SerializeField]
        private NavMeshSurface spawnSurface;

        [SerializeField]
        private Transform safePoint;

        const int maxRandomAttempts = 10;

        protected Vector3 CalculateSpawnPoint()
        {
            var bounds = spawnSurface.navMeshData.sourceBounds;
            var size = bounds.size.magnitude / 2f;

            for (int attempt = 0; attempt < maxRandomAttempts; attempt++)
            {
                var randomPoint = new Vector3(
                    Random.Range(bounds.min.x, bounds.max.x),
                    bounds.center.y,
                    Random.Range(bounds.min.z, bounds.max.z)
                );

                if(NavMesh.SamplePosition(randomPoint, out var hit, size, NavMesh.AllAreas))
                    return hit.position;
            }

            if(safePoint != null)
                return safePoint.position;

            return Vector3.zero;
        }

        protected Quaternion CalculateSpawnRotation()
        {
            return Quaternion.identity;
        }

        protected override T CreateInstance()
        {
            return Instantiate(base.spawnObject, CalculateSpawnPoint(), CalculateSpawnRotation());
        }
    }
}