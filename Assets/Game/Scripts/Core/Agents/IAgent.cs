using Game.Core.Fraction;
using System.Collections;

namespace Game.Core.Agents
{
    public interface IAgent
    {
        public IFractionController Fraction { get; }

        public void ChangeFraction(IFractionController fraction);

        public void SetVelocity(float velocity);
        public void SetDrawPathEnabled(bool drawPath);
    }
}
