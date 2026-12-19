using Evbishop.Runtime.Inspector;
using Evbishop.Runtime.ModulesSystem;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Evbishop.Runtime.UI.Modules.Animator
{
    [Serializable]
    public abstract class AnimatorModule : UIModule, IModuleAnimator, IModuleAwakable
    {
        protected const int COLUMN_FROM = 0;
        protected const int COLUMN_TO = 1;

        [SerializeField, Column(COLUMN_FROM)] protected EStart playFrom = EStart.CustomValue;
        [SerializeField, Column(COLUMN_TO)] protected EStart playTo;

        private bool _notify = true;
        public bool Notify => _notify;

        public UnityEvent<AnimatorModule> OnPlayFinished { get; set; } = new();
        public UnityEvent<AnimatorModule> OnPlayReverseFinished { get; set; } = new();

        public virtual void HandleAwake()
        {
            OnPlayFinished = new();
            OnPlayReverseFinished = new();
        }

        [Button(PlayModeOnly = true)]
        public virtual void Play(bool notify = true)
        {
            _notify = notify;
        }

        [Button(PlayModeOnly = true)]
        public virtual void PlayReverse(bool notify = true)
        {
            _notify = notify;
        }

        public virtual void Cancel()
        {

        }

        public virtual void ReverseInstant(bool notify = true)
        {
            _notify = notify;
        }
    }
}
