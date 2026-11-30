using System;
using UnityEngine;

namespace Snow.SwissArmyCode.Unique
{
    [Serializable]
    public class Timer
    {
        [SerializeField]
        private float _endTime;

        private float _time = 0;
        private bool _isStop = false;

        public Timer(float endTime)
        {
            _endTime = endTime;
        }

        public void Tick()
        {
            if(!_isStop && _time < _endTime)
            {
                _time += Time.deltaTime;
            }
        }

        public bool IsFinished()
        {
            return _time >= _endTime;
        }

        public bool TickAndCheck()
        {
            Tick();
            return IsFinished();
        }

        public bool TickAndCheckLoop()
        {
            Tick();
            
            if(IsFinished())
            {
                Reset();
            }

            return IsFinished();
        }

        public void Reset()
        {
            _time = 0;
        }

        public void SetTime(float time)
        {
            _time = time;
        }

        public void Rewind(float time)
        {
            _time = Math.Max(_time - time, 0);
        }

        public void Skip(float time)
        {
            _time = Math.Min(_time + time, _endTime);
        }

        public void Stop()
        {
            _isStop = true;
        }

        public void ReStart()
        {
            _isStop = false;
        }
    }
}
