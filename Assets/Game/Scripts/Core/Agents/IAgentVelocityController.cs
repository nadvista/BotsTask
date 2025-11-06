namespace Game.Core.Agents
{
    public interface IAgentVelocityController
    {
        public float CurrentVelocity { get; }
        public void ChangeAgentsVelocity(float newVelocity);
    }
}
