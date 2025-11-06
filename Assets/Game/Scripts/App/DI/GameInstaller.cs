using Game.App.Agents;
using Game.App.Fraction;
using Game.App.Resources;
using Game.App.Spawn;
using Game.Core.Agents;
using Game.Core.Fraction;
using Game.Core.Resources;
using UnityEngine;
using Zenject;

namespace Game.App.DI
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField]
        private AgentsSpawner agentsSpawner;

        [SerializeField]
        private AgentsVelocityController agentsVelocityController;

        [SerializeField]
        private AgentsDrawPathController agentsDrawPathController;

        [SerializeField]
        private ResourcesSpawner resourcesSpawner;

        [SerializeField]
        private FractionController redFraction;

        [SerializeField]
        private FractionController blueFraction;

        public override void InstallBindings()
        {
            Container.Bind<IAgentsAmountController>().To<AgentsSpawner>().FromInstance(agentsSpawner).AsSingle();
            Container.Bind<IAgentVelocityController>().To<AgentsVelocityController>().FromInstance(agentsVelocityController).AsSingle();
            Container.Bind<IAgentPathDrawController>().To<AgentsDrawPathController>().FromInstance(agentsDrawPathController).AsSingle();

            Container.BindInterfacesAndSelfTo<ResourcesSpawner>().FromInstance(resourcesSpawner).AsSingle();

            Container.Bind<IResourcesBase>().WithId(FractionType.Red).To<ResourceBase>().FromNew().AsCached();
            Container.Bind<IResourcesBase>().WithId(FractionType.Blue).To<ResourceBase>().FromNew().AsCached();

            Container.Bind<IFractionController>().WithId(FractionType.Red).To<FractionController>().FromInstance(redFraction).AsCached();
            Container.Bind<IFractionController>().WithId(FractionType.Blue).To<FractionController>().FromInstance(blueFraction).AsCached();

            Container.BindInterfacesAndSelfTo<AgentToFractionBinder>().FromNew().AsSingle();
        }
    }
}
