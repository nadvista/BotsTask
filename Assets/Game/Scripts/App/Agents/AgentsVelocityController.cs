using Game.Core.Agents;
using System;
using UnityEngine;
using Zenject;

namespace Game.App.Spawn
{
    public class AgentsVelocityController : MonoBehaviour, IAgentVelocityController
    {
        [field: SerializeField]
        [Min(0)]
        public float CurrentVelocity { get; private set; }
        
        private IAgentsAmountController _agentsAmountController;

        [Inject]
        private void Construct(IAgentsAmountController agentsController)
        {
            _agentsAmountController = agentsController;
        }

        private void OnEnable()
        {
            ChangeAgentsVelocity(CurrentVelocity);
            _agentsAmountController.OnActivateAgent += ChangeAgentVelocity;
        }

        private void OnDisable()
        {
            _agentsAmountController.OnActivateAgent -= ChangeAgentVelocity;
        }

        private void ChangeAgentVelocity(IAgent agent)
        {
            agent.SetVelocity(CurrentVelocity);
        }

        public void ChangeAgentsVelocity(float newVelocity)
        {
            CurrentVelocity = Mathf.Max(0, newVelocity);

            foreach(var agent in _agentsAmountController.ActiveAgents)
            {
                ChangeAgentVelocity(agent);
            }
        }
    }
}