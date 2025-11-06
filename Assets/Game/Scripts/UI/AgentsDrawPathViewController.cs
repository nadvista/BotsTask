using Game.Core.Agents;
using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.UI
{
    public class AgentsDrawPathViewController : MonoBehaviour
    {
        [SerializeField]
        private Toggle toggle;

        private IAgentPathDrawController _controller;

        [Inject]
        private void Construct(IAgentPathDrawController agentsController)
        {
            _controller = agentsController;
        }

        private void OnEnable()
        {
            toggle.onValueChanged.AddListener(OnDrawPathUpdated);
            OnDrawPathUpdated(toggle.isOn);
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener(OnDrawPathUpdated);
        }

        private void OnDrawPathUpdated(bool state)
        {
            _controller.ChangeDrawPathEnabled(state);
        }
    }
}
