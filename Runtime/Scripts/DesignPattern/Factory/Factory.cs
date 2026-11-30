using System;
using Snow.SwissArmyCode.Processor;
using Snow.SwissArmyCode.Unique;
using UnityEngine;

namespace Snow.SwissArmyCode.DesignPattern
{
    public class Factory<T> where T : MonoBehaviour
    {
        private readonly T _prefab;
        private readonly Transform _spawnRoot;
        private readonly Gacha<Func<T, T>> _varietyMaker;

        public Factory(T prefab)
        {
            _prefab = prefab;
        }

        public Factory(T prefab, Transform spawnRoot)
        {
            _prefab = prefab;
            _spawnRoot = spawnRoot;
        }

        public Factory(T prefab, Gacha<Func<T, T>> varietyMaker)
        {
            _prefab = prefab;
            _varietyMaker = varietyMaker;
        }

        public Factory(T prefab, Transform spawnRoot, Gacha<Func<T, T>> varietyMaker)
        {
            _prefab = prefab;
            _spawnRoot = spawnRoot;
            _varietyMaker = varietyMaker;
        }

        public T Build()
        {
            T newInst;
            if(_spawnRoot != null)
            {
                newInst = ObjectGenerator.QuickInstantiate(_prefab);
            }
            else
            {
                newInst = ObjectGenerator.QuickInstantiate(_prefab, _spawnRoot);
            }
            
            newInst = _varietyMaker?.NextSimple().Invoke(newInst);
            return newInst;
        }
    }
}
