using UnityEngine;
using UnityEngine.UI;

namespace Snow.SwissArmyCode.UI
{
    [RequireComponent(typeof(Button))]
    public abstract class ButtoneModule : MonoBehaviour
    {
        protected Button _button;

        void Start()
        {
            _button = GetComponent<Button>();
        }
    }
}
