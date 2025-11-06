using Game.Core.Agents;
using Game.Core.Fraction;
using System.Collections.Generic;
using UnityEngine;

namespace Game.App.Fraction
{
    public class FractionController : MonoBehaviour, IFractionController
    {
        [field: SerializeField]
        public FractionType Fraction { get; private set; }

        [SerializeField]
        private Material fractionMaterial;

        public IEnumerable<IAgent> Agents => _agents;
        public int AgentsCount => _agents.Count;
        private readonly List<IAgent> _agents = new List<IAgent>();

        public void AddAgent(IAgent agent)
        {
            _agents.Add(agent);
            agent.ChangeFraction(Fraction);

            if(agent is MonoBehaviour mb && mb.TryGetComponent<MeshRenderer>(out var meshRenderer))
                meshRenderer.material = fractionMaterial;
        }
        public void RemoveAgent(IAgent agent)
        {
            _agents.Remove(agent);
            agent.ChangeFraction(null);
        }
    }
}
