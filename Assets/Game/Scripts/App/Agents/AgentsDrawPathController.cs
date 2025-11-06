using Game.Core.Agents;
using UnityEngine;
using Zenject;

namespace Game.App.Spawn
{
    public class AgentsDrawPathController : MonoBehaviour, IAgentPathDrawController
    {
        private IAgentsAmountController _agentsAmountController;
        private bool _state;

        [Inject]
        private void Construct(IAgentsAmountController agentsController)
        {
            _agentsAmountController = agentsController;
        }

        private void OnEnable()
        {
            ChangeDrawPathEnabled(_state);
            _agentsAmountController.OnActivateAgent += OnAgentActivate;
        }

        private void OnDisable()
        {
            _agentsAmountController.OnActivateAgent -= OnAgentActivate;
        }

        private void OnAgentActivate(IAgent agent)
        {
            ChangeAgentDrawPathEnabled(agent, _state);
        }

        private void ChangeAgentDrawPathEnabled(IAgent agent, bool isEnabled)
        {
            agent.SetDrawPathEnabled(isEnabled);
        }
        public void ChangeDrawPathEnabled(bool drawPathEnabled)
        {
            _state = drawPathEnabled;
            foreach (var agent in _agentsAmountController.ActiveAgents)
            {
                ChangeAgentDrawPathEnabled(agent, drawPathEnabled);
            }
        }
    }
}