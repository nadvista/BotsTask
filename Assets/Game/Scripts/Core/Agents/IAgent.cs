using Game.Core.Fraction;
using System.Collections;

namespace Game.Core.Agents
{
    public interface IAgent
    {
        public FractionType? Fraction { get; }

        public void ChangeFraction(FractionType? fraction);

        public void SetVelocity(float velocity);
    }
}
