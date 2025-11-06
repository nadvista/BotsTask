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
        public IEnumerable<IResource> Resources => _notCollected;
        public int ResourceCount => _notCollected.Count;

        [field: SerializeField]
        public float CurrentIntervalSeconds { get; private set; } = 5f;

        [SerializeField]
        private uint maxElements = 10;

        private ObjectsPool<Resource> _pool;

        private List<Resource> _notCollected;

        public event Action<IResource> OnResourceEnabled;
        public event Action<IResource> OnResourceDisabled;

        private void Awake()
        {
            _pool = new ObjectsPool<Resource>(this, 0);
            _notCollected = new List<Resource>();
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
                if (ResourceCount < maxElements)
                {
                    var resource = _pool.Get();
                    var position = CalculateSpawnPoint();
                    var rotation = CalculateSpawnRotation();

                    resource.transform.position = position;
                    resource.transform.rotation = rotation;

                    _notCollected.Add(resource);

                    resource.OnCollect += OnResourceCollected;
                    OnResourceEnabled?.Invoke(resource);
                }
                yield return wait;
            }
        }

        private void OnResourceCollected(Resource resource)
        {
            resource.OnCollect -= OnResourceCollected;

            _notCollected.Remove(resource);

            OnResourceDisabled?.Invoke(resource);
            _pool.Return(resource);
        }

        protected override Resource CreateInstance()
        {
            return Instantiate(base.spawnObject);
        }

        public void ChangeIntervalSeconds(float intervalSeconds)
        {
            CurrentIntervalSeconds = intervalSeconds;
        }
    }
}
