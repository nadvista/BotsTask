using System.Collections;
using System.Collections.Generic;
using Zenject;

namespace Game.Utils.Pool
{
    public class ObjectsPool<T> where T : IPoolElement
    {
        public int FreeCount => _freeElements.Count;

        private Queue<T> _freeElements = new Queue<T>();
        private IFactory<T> _factory;

        public ObjectsPool(IFactory<T> factory, uint preInitialize = 0)
        {
            _factory = factory;

            for (int i = 0; i < preInitialize; i++)
                CreateNew(true);
        }

        public T CreateNew(bool addToFree)
        {
            var newElement = _factory.Create();

            if(addToFree)
                Return(newElement);

            return newElement;
        }

        public T Get()
        {
            var element = _freeElements.Count == 0 ? 
                CreateNew(false) : 
                _freeElements.Dequeue();
            
            element.OnPoolTake();
            return element;
        }

        public void Return(T element)
        {
            element.OnPoolRelease();
            _freeElements.Enqueue(element);
        }
    }
}
