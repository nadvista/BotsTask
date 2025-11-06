using Game.Core.Agents;
using Game.Core.Fraction;
using Game.Utils.Pool;
using System;
using UnityEngine;
using UnityEngine.AI;

namespace Game.App.Spawn
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Agent : MonoBehaviour, IPoolElement, IAgent
    {
        public FractionType? Fraction { get; private set; }

        private NavMeshAgent _agent;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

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

        public void SetVelocity(float velocity)
        {
            _agent.speed = velocity;
        }
    }
}