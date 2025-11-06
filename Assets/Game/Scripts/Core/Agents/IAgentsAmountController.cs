using System;

namespace Game.Core.Agents
{
    public interface IAgentsAmountController
    {
        public int ActiveAgentsCount { get; }
        public int TotalAgentsCount { get; }

        public event Action<IAgent> OnActivateAgent;
        public event Action<IAgent> OnDeactivateAgent;

        public void SetTotalCount(int newCount);
    }
}
