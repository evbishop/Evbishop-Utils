using DG.Tweening;
using Evbishop.Runtime.ModulesSystem;
using Evbishop.Runtime.UI.Modules.Animator;
using System;
using UnityEngine;

namespace Evbishop.Runtime.UI.Modules.DOTween_Animation
{
    public enum EPlayMode : byte
    {
        Normal = 0,
        PingPong = 1,
    }

    [Serializable]
    public abstract class ModuleDOTween : AnimatorModule, IModuleDisposable
    {
        [SerializeField] protected float duration = 1;
        [SerializeField] protected Ease easePlay = Ease.OutQuad;
        [SerializeField] protected Ease easeReversePlay = Ease.InQuad;

        protected Sequence sequence;

        public void Dispose()
        {
            sequence?.Kill();
            sequence = null;
        }

        protected void InitSequence()
        {
            sequence?.Kill();
            sequence = DOTween
                .Sequence()
                .SetAutoKill(true)
                .SetUpdate(true);
        }

        public override void Play(bool notify = true)
        {
            base.Play(notify);

            InitSequence();
        }

        public override void PlayReverse(bool notify = true)
        {
            base.PlayReverse(notify);

            InitSequence();
        }

        public override void Cancel()
        {
            base.Cancel();

            Dispose();
        }

        protected virtual void HandleTweenComplete()
        {
            OnPlayFinished?.Invoke(this);
        }

        protected virtual void HandleTweenRewind()
        {
            OnPlayReverseFinished?.Invoke(this);
        }
    }
}