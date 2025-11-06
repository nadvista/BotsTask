using Game.Core.Agents;
using Game.Core.Resources;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Fraction
{
    public interface IFractionController
    {
        public FractionType FractionType { get; }
        public IResourcesBase FractionResources { get; }
        public IEnumerable<IAgent> Agents { get; }
        public int AgentsCount { get; } 

        public void AddAgent(IAgent agent);
        public void RemoveAgent(IAgent agent);

        public Vector3 GetBasePosition();
    }
}
