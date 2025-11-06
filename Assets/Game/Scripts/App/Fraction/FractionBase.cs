using Game.Core.Fraction;
using UnityEngine;

namespace Game.App.Fraction
{
    public class FractionBase : MonoBehaviour
    {
        [field: SerializeField]
        public FractionType FractionType { get; private set; }

        public Vector3 Position => transform.position;

        public void SetFractionType(FractionType type)
        {
            FractionType = type;
        }
    }
}
