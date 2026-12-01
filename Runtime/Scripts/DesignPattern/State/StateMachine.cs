using UnityEngine;

namespace Snow.SwissArmyCode.DesignPattern
{
    public abstract class StateMachine
    {
        public IState CurrentState { get; private set; }

        public StateMachine(IState defaultState)
        {
            CurrentState = defaultState;
            CurrentState.Enter();
        }

        public void TransitionTo(IState state)
        {
            CurrentState.Exit();
            CurrentState = state;
            CurrentState.Enter();
        }

        public void Update()
        {
            if(CurrentState != null)
            {
                CurrentState.Update();
            }
            else
            {
                Debug.Log($"{GetType()}のCurrentStateが空です。初期化されていない可能性があります。");
            }
        }
    }
}
