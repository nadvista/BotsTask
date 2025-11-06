using Cysharp.Threading.Tasks;
using Game.App.Fraction;
using Game.App.Resources;
using Game.Core.Resources;
using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace Game.App.Spawn
{
    public class AgentAi
    {
        public enum AgentStage
        {
            FindResource,
            MoveToBase
        }

        public AgentStage Stage { get; private set; }

        private IResource _selectedResource;
        private Agent _agent;

        public AgentAi(Agent agent)
        {
            _agent = agent;
        }

        public void Start()
        {
            _agent.OnTrigger += OnAgentEnteredTrigger;

            StartFindStage();
        }

        public void Stop()
        {
            StopFind();
            StopAgent();

            _agent.OnTrigger -= OnAgentEnteredTrigger;
        }

        private void StopFind()
        {
            _agent.GlobalResourcesManager.OnResourceDisabled -= OnResourceDisabled;
            _agent.GlobalResourcesManager.OnResourceEnabled -= OnResourceEnabled;

            ClearResource();
        }
        private void StartFindStage()
        {
            _agent.GlobalResourcesManager.OnResourceDisabled += OnResourceDisabled;
            _agent.GlobalResourcesManager.OnResourceEnabled += OnResourceEnabled;

            Stage = AgentStage.FindResource;
            FindNearestResource();
        }

        private void FindNearestResource()
        {
            if (_agent.GlobalResourcesManager.ResourceCount > 0)
            {
                IResource nearest = null;
                float nearestDistance = float.MaxValue;
                foreach (var resource in _agent.GlobalResourcesManager.Resources)
                {
                    var distance = Vector3.Distance(_agent.transform.position, resource.Position);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearest = resource;
                    }
                }

                SetResource(nearest); // не может быть null, проверка в условии
            }
        }

        private void StopAgent() 
        {
            _agent.Navigation.SetDestination(_agent.transform.position);
        }
        private void StartMoveToBaseStage() 
        {
            Stage = AgentStage.MoveToBase;
            var dest = _agent.Fraction.GetBasePosition();
            _agent.Navigation.SetDestination(dest);
        }

        private void OnAgentEnteredTrigger(Collider other)
        {
            if(Stage == AgentStage.FindResource && 
                other.gameObject.TryGetComponent<Resource>(out var resource) && 
                resource == _selectedResource)
            {
                StopFind();
                resource.CollectResource();
                StartMoveToBaseStage();
            }

            if(Stage == AgentStage.MoveToBase &&
                other.gameObject.TryGetComponent<FractionBase>(out var fractionBase) &&
                fractionBase.FractionType == _agent.Fraction.FractionType)
            {
                StopAgent();
                _agent.Fraction.FractionResources.Add(1);
                StartFindStage();
            }
        }

        private void OnResourceEnabled(IResource resource)
        {
            if(_selectedResource == null)
                SetResource(resource);
            
            var distanceToOldResource = Vector3.Distance(_agent.transform.position, _selectedResource.Position);
            var distanceToNewResource = Vector3.Distance(_agent.transform.position, resource.Position);

            if(distanceToNewResource < distanceToOldResource)
                SetResource(resource);
        }
        private void OnResourceDisabled(IResource resource)
        {
            if (resource == _selectedResource)
            {
                ClearResource();
                FindNearestResource();
            }
        }

        private void SetResource(IResource resource)
        {
            _selectedResource = resource;
            _agent.Navigation.SetDestination(_selectedResource.Position);
        }
        private void ClearResource()
        {
            _selectedResource = null;
            StopAgent();
        }
    }
}