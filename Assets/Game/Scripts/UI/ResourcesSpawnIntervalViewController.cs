using Game.Core.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.UI
{
    public class ResourcesSpawnIntervalViewController : MonoBehaviour
    {
        [SerializeField]
        private TMP_InputField inputField;

        [SerializeField]
        private Button applyButton;

        private IResourcesSpawnerInvervalController _controller;

        [Inject]
        private void Constuct(IResourcesSpawnerInvervalController controller)
        {
            _controller = controller;
        }

        private void OnEnable()
        {
            applyButton.onClick.AddListener(OnIntervalUpdated);
            inputField.text = _controller.CurrentIntervalSeconds.ToString();
        }

        private void OnDisable()
        {
            applyButton.onClick.RemoveListener(OnIntervalUpdated);
        }

        private void OnIntervalUpdated()
        {
            var value = float.Parse(inputField.text);
            _controller.ChangeIntervalSeconds(value);
        }
    }
}
