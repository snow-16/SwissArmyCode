using System;

namespace Snow.SwissArmyCode.DesignPattern
{
    public abstract class Subject
    {
        private Action _subscribeAction;

        public void Update()
        {
            if(CanFire())
            {
                _subscribeAction?.Invoke();
            }
        }

        public void Subscribe(Action action)
        {
            _subscribeAction += action;
        }

        public void UnSubscribe(Action action)
        {
            _subscribeAction -= action;
        }

        public abstract bool CanFire();
    }
}
