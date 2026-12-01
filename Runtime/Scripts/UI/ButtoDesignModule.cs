using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Snow.SwissArmyCode.UI
{
    [RequireComponent(typeof(Animator))]
    public class ButtoneDesignModule : ButtoneModule
    {
        [SerializeField]
        private ButtonDesign _defaultDesign;
        [SerializeField]
        private ButtonDesign _focusDesign;
        [SerializeField]
        private ButtonDesign _pressedDesign;
        [SerializeField]
        private bool _isFirstSelecting;

        private bool _isMouseControlle = true;

        void Start()
        {
            _button.transition = Selectable.Transition.SpriteSwap;

            var state = _button.spriteState;
            state.highlightedSprite = _focusDesign.image;
            state.pressedSprite = _pressedDesign.image;
            state.disabledSprite = _defaultDesign.image;
            _button.spriteState = state;
        }

        void Update()
        {
            if(_isMouseControlle)
            {
                if(Keyboard.current.anyKey.wasPressedThisFrame)
                {
                    _isMouseControlle = false;
                    ChangeSelectedImage();

                    if(_isFirstSelecting)
                    {
                        _button.Select();
                    }
                }
            }
            else if(Mouse.current.delta.magnitude > 0)
            {
                _isMouseControlle = true;
                ChangeSelectedImage();
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        private void ChangeSelectedImage()
        {
            var state = _button.spriteState;
            state.selectedSprite = _isMouseControlle ? _defaultDesign.image : _focusDesign.image;
            _button.spriteState = state;
        }
    }

    [Serializable]
    public struct ButtonDesign
    {
        public Sprite image;
        public Color color;
        public AnimationClip anim;
    }
}
