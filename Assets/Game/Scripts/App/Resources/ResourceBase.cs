using Game.Core.Resources;
using System;
using UnityEngine;

namespace Game.App.Resources
{
    public class ResourceBase : IResourcesBase
    {
        public int StorageLoad { get; private set; }

        public event Action OnUpdate;

        public void Add(int amount)
        {
            StorageLoad += Mathf.Max(amount, 0);
            OnUpdate?.Invoke();
        }
    }
}
