using System;
using Unity.AI.Navigation;
using UnityEngine;
using Zenject;

namespace Game.Core.Spawn
{
    public abstract class Spawner<T> : MonoBehaviour, IFactory<T> where T : UnityEngine.Object
    {
        [SerializeField]
        private T spawnObject;

        public event Action<T> OnSpawn;

        protected abstract Vector3 CalculateSpawnPoint();
        protected abstract Quaternion CalculateSpawnRotation();

        public T Spawn()
        {
            var position = CalculateSpawnPoint();
            var rotation = CalculateSpawnRotation();
            var spawned = Instantiate(spawnObject, position, rotation);

            OnSpawn?.Invoke(spawned);
            return spawned;
        }

        public T Create()
        {
            return Spawn();
        }
    }
}