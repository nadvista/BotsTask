using Game.App.Spawn;
using Game.Core.Resources;
using Game.Utils.Pool;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.App.Resources
{
    public class ResourcesSpawner : NavMeshSpawner<Resource>, IGlobalResourcesManager, IResourcesSpawnerInvervalController
    {
        public IEnumerable<Vector3> Positions => _notCollectedPositions;
        public int StorageLoad => _notCollected.Count;

        [field: SerializeField]
        public float CurrentIntervalSeconds { get; private set; } = 5f;

        [SerializeField]
        private uint maxElements = 10;

        public event Action OnUpdate;

        private ObjectsPool<Resource> _pool;

        private List<Resource> _notCollected;
        private List<Vector3> _notCollectedPositions;

        private void Awake()
        {
            _pool = new ObjectsPool<Resource>(this, 0);
            _notCollected = new List<Resource>();
            _notCollectedPositions = new List<Vector3>();
        }

        private void Start()
        {
            StartCoroutine(SpawnCoroutine());
        }

        private void OnDestroy()
        {
            foreach (var item in _notCollected)
                item.OnCollect -= OnResourceCollected;
        }

        private IEnumerator SpawnCoroutine()
        {
            var oldInterval = CurrentIntervalSeconds;
            var wait = new WaitForSeconds(CurrentIntervalSeconds);

            while (true)
            {
                if (CurrentIntervalSeconds != oldInterval)
                {
                    oldInterval = CurrentIntervalSeconds;
                    wait = new WaitForSeconds(CurrentIntervalSeconds);
                }
                if (StorageLoad < maxElements)
                {
                    var resource = _pool.Get();
                    var position = CalculateSpawnPoint();
                    var rotation = CalculateSpawnRotation();

                    resource.transform.position = position;
                    resource.transform.rotation = rotation;

                    _notCollected.Add(resource);
                    _notCollectedPositions.Add(position);
                    OnUpdate?.Invoke();

                    resource.OnCollect += OnResourceCollected;
                }
                yield return wait;
            }
        }

        private void OnResourceCollected(Resource resource)
        {
            resource.OnCollect -= OnResourceCollected;

            _notCollected.Remove(resource);
            _notCollectedPositions.Remove(resource.transform.position);
            OnUpdate?.Invoke();

            _pool.Return(resource);
        }

        protected override Resource CreateInstance()
        {
            return Instantiate(base.spawnObject);
        }

        public Vector3 GetFreeResourcePosition()
        {
            throw new NotImplementedException();
        }

        public void ChangeIntervalSeconds(float intervalSeconds)
        {
            CurrentIntervalSeconds = intervalSeconds;
        }
    }
}
