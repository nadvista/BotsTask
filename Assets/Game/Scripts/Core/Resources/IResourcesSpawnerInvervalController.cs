namespace Game.Core.Resources
{
    public interface IResourcesSpawnerInvervalController
    {
        public float CurrentIntervalSeconds { get; }
        
        public void ChangeIntervalSeconds(float intervalSeconds);
    }
}
