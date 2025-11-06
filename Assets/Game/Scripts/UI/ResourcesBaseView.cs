using Game.Core.Fraction;
using Game.Core.Resources;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game.UI
{
    public class ResourcesBaseView : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI label;

        [SerializeField]
        private FractionType fraction;

        private IResourcesBase _resourceBase;

        [Inject]
        private void Construct(DiContainer container)
        {
            _resourceBase = container.ResolveId<IResourcesBase>(fraction);
        }

        private void OnEnable()
        {
            _resourceBase.OnUpdate += OnResourceCountUpdate;
            OnResourceCountUpdate();
        }

        private void OnDisable()
        {
            _resourceBase.OnUpdate -= OnResourceCountUpdate;
        }

        private void OnResourceCountUpdate()
        {
            label.text = _resourceBase.StorageLoad.ToString();
        }
    }
}
