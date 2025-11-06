using Game.Core.Agents;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.UI
{
    public class AgentsVelocityViewController : MonoBehaviour
    {
        [SerializeField]
        private Slider velocitySlider;

        private IAgentVelocityController _agentsController;

        [Inject]
        private void Construct(IAgentVelocityController agentsController)
        {
            _agentsController = agentsController;
        }

        private void OnEnable()
        {
            velocitySlider.value = _agentsController.CurrentVelocity;
            velocitySlider.onValueChanged.AddListener(OnSliderChange);
        }

        private void OnDisable()
        {
            velocitySlider.onValueChanged.RemoveListener(OnSliderChange);
        }

        private void OnSliderChange(float arg0)
        {
            var value = Mathf.Max(velocitySlider.value, 0);
            _agentsController.ChangeAgentsVelocity(value);
        }
    }
}
