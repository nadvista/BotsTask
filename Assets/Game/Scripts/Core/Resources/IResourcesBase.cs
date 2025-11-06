using System;
using System.Collections;

namespace Game.Core.Resources
{
    public interface IResourcesBase
    {
        public int StorageLoad { get; }

        public event Action OnUpdate;

        public void Add(int amount);
    }
}
