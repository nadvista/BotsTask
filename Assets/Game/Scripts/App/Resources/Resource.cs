using Cysharp.Threading.Tasks;
using Game.Utils.Pool;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Game.App.Resources
{
    public class Resource : MonoBehaviour, IPoolElement
    {
        public event Action<Resource> OnCollect;
        public void OnPoolRelease()
        {
            gameObject.SetActive(false);
        }

        public void OnPoolTake()
        {
            gameObject.SetActive(true);
        }

        public void CollectResource()
        {
            OnCollect?.Invoke(this);
        }
    }
}
