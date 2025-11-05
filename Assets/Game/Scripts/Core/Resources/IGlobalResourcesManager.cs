using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Resources
{
    public interface IGlobalResourcesManager : IResourcesBase
    {
        public IEnumerable<Vector3> Positions { get; }
        public Vector3 GetFreeResourcePosition();
    }
}
