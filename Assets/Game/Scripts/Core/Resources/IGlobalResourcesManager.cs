using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Resources
{
    public interface IGlobalResourcesManager
    {
        public int ResourceCount { get; }   
        public IEnumerable<IResource> Resources { get; }

        public event Action<IResource> OnResourceEnabled;
        public event Action<IResource> OnResourceDisabled;
    }
}
