using Game.Core.Agents;
using Game.Core.Fraction;
using System;
using Zenject;

namespace Game.App.Fraction
{
    public class AgentToFractionBinder : IDisposable
    {
        private IAgentsAmountController _agentAmountController;

        private IFractionController _redController;
        private IFractionController _blueController;

        public AgentToFractionBinder(IAgentsAmountController agentAmountController, DiContainer container)
        {
            _agentAmountController = agentAmountController;
            _redController = container.ResolveId<IFractionController>(FractionType.Red);
            _blueController = container.ResolveId<IFractionController>(FractionType.Blue);

            _agentAmountController.OnActivateAgent += OnActivateNewAgent;
            _agentAmountController.OnDeactivateAgent += OnDeactivateAgent;
        }

        private void OnDeactivateAgent(IAgent agent)
        {
            switch(agent.Fraction.FractionType)
            {
                case FractionType.Red:
                    _redController.RemoveAgent(agent);
                    break;
                case FractionType.Blue:
                    _blueController.RemoveAgent(agent);
                    break;
            }
        }

        private void OnActivateNewAgent(IAgent agent)
        {
            if (_redController.AgentsCount > _blueController.AgentsCount)
                _blueController.AddAgent(agent);
            else
                _redController.AddAgent(agent);
        }

        public void Dispose()
        {
            _agentAmountController.OnActivateAgent -= OnActivateNewAgent;
            _agentAmountController.OnDeactivateAgent -= OnDeactivateAgent;
        }
    }
}
