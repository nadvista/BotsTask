using System;
using Unity.AI.Navigation;
using UnityEngine;
using Zenject;

namespace Game.Core.Spawn
{
    public abstract class UnityObjectSpawner<T> : MonoBehaviour, IFactory<T> where T : UnityEngine.Object
    {
        [SerializeField]
        protected T spawnObject;

        public event Action<T> OnSpawn;

        protected abstract T CreateInstance();

        public T Spawn()
        {
            var spawned = CreateInstance();

            OnSpawn?.Invoke(spawned);
            return spawned;
        }

        public T Create()
        {
            return Spawn();
        }
    }
}