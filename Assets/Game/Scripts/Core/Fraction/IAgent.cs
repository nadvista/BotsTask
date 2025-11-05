using System.Collections;

namespace Game.Core.Fraction
{
    public interface IAgent
    {
        public FractionType? Fraction { get; }

        public void ChangeFraction(FractionType? fraction);
    }
}
