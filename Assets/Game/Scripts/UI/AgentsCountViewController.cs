using Game.Core.Agents;
using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.UI
{
    public class AgentsCountViewController : MonoBehaviour
    {
        [SerializeField]
        private Slider amountSlider;

        private IAgentsAmountController _agentsController;

        [Inject]
        private void Construct(IAgentsAmountController agentsController)
        {
            _agentsController = agentsController;
        }

        private void OnEnable()
        {
            amountSlider.value = _agentsController.TotalAgentsCount;
            amountSlider.onValueChanged.AddListener(OnSliderChange);
        }

        private void OnDisable()
        {
            amountSlider.onValueChanged.RemoveListener(OnSliderChange);
        }

        private void OnSliderChange(float arg0)
        {
            var count = (int)Mathf.Max(amountSlider.value, 2f);
            _agentsController.SetTotalCount(count);
        }
    }
}
