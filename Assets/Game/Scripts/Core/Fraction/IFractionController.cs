using Game.Core.Agents;
using System.Collections.Generic;

namespace Game.Core.Fraction
{
    public interface IFractionController
    {
        public FractionType Fraction { get; }

        public IEnumerable<IAgent> Agents { get; }

        public int AgentsCount { get; } 

        public void AddAgent(IAgent agent);
        public void RemoveAgent(IAgent agent);
    }
}
