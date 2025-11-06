using Game.App.Resources;
using Game.Core.Agents;
using Game.Core.Fraction;
using Game.Core.Resources;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace Game.App.Fraction
{
    public class FractionController : MonoBehaviour, IFractionController
    {
        [field: SerializeField]
        public FractionType FractionType { get; private set; }

        [SerializeField]
        public FractionBase fractionBase;

        [SerializeField]
        private Material fractionMaterial;

        public IResourcesBase FractionResources { get; private set; }
        public IEnumerable<IAgent> Agents => _agents;
        public int AgentsCount => _agents.Count;

        private readonly List<IAgent> _agents = new List<IAgent>();

        [Inject]
        private void Construct(DiContainer container)
        {
            FractionResources = container.ResolveId<IResourcesBase>(FractionType);
        }

        private void Awake()
        {
            fractionBase.SetFractionType(FractionType);
        }

        public void AddAgent(IAgent agent)
        {
            _agents.Add(agent);
            agent.ChangeFraction(this);

            if(agent is MonoBehaviour mb && mb.TryGetComponent<MeshRenderer>(out var meshRenderer))
                meshRenderer.material = fractionMaterial;
        }
        public void RemoveAgent(IAgent agent)
        {
            _agents.Remove(agent);
            agent.ChangeFraction(null);
        }

        public Vector3 GetBasePosition()
        {
            return fractionBase.Position;
        }
    }
}
