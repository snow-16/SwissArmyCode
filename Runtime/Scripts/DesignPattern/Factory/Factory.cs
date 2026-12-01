using System;
using Snow.SwissArmyCode.Processor;
using Snow.SwissArmyCode.Unique;
using UnityEngine;

namespace Snow.SwissArmyCode.DesignPattern
{
    public class Factory<T> where T : UnityEngine.Object
    {
        private readonly T _prefab;
        private readonly Gacha<Func<T, T>> _varietyMaker;

        public Factory(T prefab)
        {
            _prefab = prefab;
        }

        public Factory(T prefab, Gacha<Func<T, T>> varietyMaker)
        {
            _prefab = prefab;
            _varietyMaker = varietyMaker;
        }

        private T Build(Vector3 pos, Vector3 rot)
        {
            T newInst;
            newInst = ObjectGenerator.QuickInstantiate(_prefab, pos, rot);
            newInst = _varietyMaker?.NextSimple().Invoke(newInst);
            return newInst;
        }

        public T Build()
        {
            return Build(Vector3.zero, Vector3.zero);
        }

        public T BuildAt(Vector3 pos, Vector3 rot)
        {
            return Build(pos, rot);
        }

        public T BuildAtPerent(Transform perent)
        {
            return Build(perent.position, perent.eulerAngles);
        }
    }
}
