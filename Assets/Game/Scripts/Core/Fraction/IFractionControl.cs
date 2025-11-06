using Game.Core.Agents;
using System.Collections.Generic;

namespace Game.Core.Fraction
{
    public interface IFractionControl
    {
        public FractionType Fraction { get; }
        public IEnumerable<IAgent> Agents { get; }
    }
}
