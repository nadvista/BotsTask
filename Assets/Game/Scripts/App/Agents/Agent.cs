using Game.Core.Agents;
using Game.Core.Fraction;
using Game.Core.Resources;
using Game.Utils.Pool;
using System;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Game.App.Spawn
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Agent : MonoBehaviour, IPoolElement, IAgent
    {
        public IFractionController Fraction { get; private set; }
        public IGlobalResourcesManager GlobalResourcesManager { get; private set; }

        public NavMeshAgent Navigation { get; private set; }
        public bool DrawPath { get; private set; }

        private AgentAi _ai;

        public event Action<Collision> OnCollide;
        public event Action<Collider> OnTrigger;
        public event Action<bool> OnDrawPathStateChanged;

        [Inject]
        private void Construct(IGlobalResourcesManager globalResourcesManager)
        {
            GlobalResourcesManager = globalResourcesManager;
        }

        private void Awake()
        {
            Navigation = GetComponent<NavMeshAgent>();
            _ai = new AgentAi(this);
        }
        private void Start()
        {
            _ai.Start();
        }
        private void OnCollisionEnter(Collision collision)
        {
            OnCollide?.Invoke(collision);
        }
        private void OnTriggerEnter(Collider other)
        {
            OnTrigger?.Invoke(other);
        }

        public void ChangeFraction(IFractionController fraction)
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
            Navigation.speed = velocity;
        }
        public void SetDrawPathEnabled(bool drawPath)
        {
            DrawPath = drawPath;
            OnDrawPathStateChanged?.Invoke(drawPath);
        }
    }
}