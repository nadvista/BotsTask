using Cysharp.Threading.Tasks;
using Game.App.Spawn;
using Game.Core.Agents;
using Game.Utils.Pool;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Game.App.Agents
{
    public class AgentsSpawner : NavMeshSpawner<Agent>, IAgentsAmountController
    {
        [field: SerializeField]
        [field: Range(2, 10)]
        public int TotalAgentsCount { get; private set; }

        public int ActiveAgentsCount { get; private set; }

        public IEnumerable<IAgent> ActiveAgents => _activeAgents;

        public event Action<IAgent> OnActivateAgent;
        public event Action<IAgent> OnDeactivateAgent;

        private ObjectsPool<Agent> _pool;
        private Queue<Agent> _activeAgents = new Queue<Agent>();

        private DiContainer _diContainer;

        private CancellationTokenSource _ctSource;

        [Inject]
        private void Construct(DiContainer container)
        {
            _diContainer = container;
        }

        private void Awake()
        {
            _pool = new ObjectsPool<Agent>(this, 0);
        }

        private void Start()
        {
            UpdateAgents();
        }

        public void SetTotalCount(int newCount)
        {
            TotalAgentsCount = Math.Max(newCount, 2);
            UpdateAgents();
        }

        protected override Agent CreateInstance()
        {
            return _diContainer.InstantiatePrefabForComponent<Agent>(spawnObject);
        }

        private void UpdateAgents()
        {
            if (TotalAgentsCount == ActiveAgentsCount)
                return;

            _ctSource?.Cancel();
            _ctSource = new CancellationTokenSource();

            if (TotalAgentsCount > ActiveAgentsCount)
            {
                ActivateAgentsAsync(TotalAgentsCount - ActiveAgentsCount, _ctSource.Token).Forget();
            }
            else
            {
                DeactivateAgents(ActiveAgentsCount - TotalAgentsCount);
            }
        }

        private void DeactivateAgents(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var agentToDeactivate = _activeAgents.Dequeue();
                _pool.Return(agentToDeactivate);
                OnDeactivateAgent?.Invoke(agentToDeactivate);

                ActiveAgentsCount--;
            }
        }

        private async UniTask ActivateAgentsAsync(int count, CancellationToken ct)
        {
            for (int i = 0; i < count && !ct.IsCancellationRequested; i++)
            {
                var newAgent = _pool.Get();
                MoveAgentToRandomPosition(newAgent);

                _activeAgents.Enqueue(newAgent);
                OnActivateAgent?.Invoke(newAgent);

                ActiveAgentsCount++;

                try
                {
                    //небольшой костыль. Ќужно дл€ обновлени€ navMesh
                    await UniTask.DelayFrame(2, cancellationToken: ct);
                }
                catch(OperationCanceledException)
                {
                    break;
                }
            }
        }

        private void MoveAgentToRandomPosition(Agent agent)
        {
            agent.transform.position = CalculateSpawnPoint();
            agent.transform.rotation = CalculateSpawnRotation();
        }
    }
}