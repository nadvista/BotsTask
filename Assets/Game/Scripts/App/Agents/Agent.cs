using Game.Core.Agents;
using Game.Core.Fraction;
using Game.Utils.Pool;
using UnityEngine;

namespace Game.App.Spawn
{
    public class Agent : MonoBehaviour, IPoolElement, IAgent
    {
        public FractionType? Fraction { get; private set; }

        public void ChangeFraction(FractionType? fraction)
        {
            Fraction = fraction;
        }

        public void OnPoolRelease()
        {
            gameObject.SetActive(false);
        }

        public void OnPoolTake()
        {
            gameObject.SetActive(true);
        }
    }
}