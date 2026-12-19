using Evbishop.Runtime.Inspector;
using System;
using Evbishop.Runtime.ModulesSystem;
using Evbishop.Runtime.UI.Modules;
using Evbishop.Runtime.UI.Modules.Animator;
using Evbishop.Runtime.UI.Modules.Container;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Evbishop.Runtime.UI
{
    [RequireComponent(typeof(Canvas))]
    public class UIContainer : UIBehaviour
    {
        [field: SerializeField, ReadOnly] public EVisibility Visibility { get; private set; }

        [SerializeField, Header("On Start")] private EStartBehaviour _startBehaviour = EStartBehaviour.None;
        [SerializeField] private bool _notify = false;

        [SerializeField, Header("On Hide"), LabelText("Disable game object on hide")] private bool _isDisablingGameObjectOnHide = true;
        [SerializeField, LabelText("Disable canvas on hide")] private bool _isDisablingCanvasOnHide = true;

        [SerializeField, Header("Selection"), LabelText("Clear selected on show")] private bool _isClearingSelectedOnShow = false;
        [SerializeField, LabelText("Clear selected on hide")] private bool _isClearingSelectedOnHide = false;

        [SerializeField, FoldoutGroup(CALLBACKS)] public UnityEvent OnShow;
        [SerializeField, FoldoutGroup(CALLBACKS)] public UnityEvent OnShown;
        [SerializeField, FoldoutGroup(CALLBACKS)] public UnityEvent OnHide;
        [SerializeField, FoldoutGroup(CALLBACKS)] public UnityEvent OnHidden;

        [field: SerializeField] public UIModulesSystem Modules { get; private set; } = new();

        private int _workingAnimators;

        public Canvas Canvas { get; private set; }

        public bool IsVisible => Visibility == EVisibility.Showing || Visibility == EVisibility.Shown;
        public bool HasAnimations => Modules.HasInterface<IModuleAnimator>();

        protected UnityEvent _eventCleanup = new();

        protected override void Awake()
        {
            base.Awake();

            Canvas = GetComponent<Canvas>();
            foreach (var module in Modules.GetModulesWithInterface<IModuleAwakable>())
            {
                module.HandleAwake();
            }
            foreach (var module in Modules.GetModulesWithInterface<IModuleAwakable<UIContainer>>())
            {
                module.HandleAwake(this);
            }
            OnHide.AddListener(HandleHide);
        }

        protected override void Start()
        {
            base.Start();

            if (Modules.TryGetModule(out ContainerModuleCustomStartPosition moduleStartPosition))
                moduleStartPosition.SetPosition(transform);
            switch (_startBehaviour)
            {
                case EStartBehaviour.None:
                    Visibility = EVisibility.Shown;
                    break;
                case EStartBehaviour.InstantHide:
                    Hide(true, _notify);
                    break;
                case EStartBehaviour.InstantShow:
                    Show(true, _notify);
                    break;
                case EStartBehaviour.Hide:
                    Hide(false, _notify);
                    break;
                case EStartBehaviour.Show:
                    Show(false, _notify);
                    break;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            foreach (var module in Modules.GetModulesWithInterface<IModuleDisposable>())
            {
                module.Dispose();
            }
            OnHide.RemoveListener(HandleHide);
        }

        protected virtual void HandleHide()
        {
            _eventCleanup?.Invoke();
            _eventCleanup.RemoveAllListeners();
        }

        [Button(PlayModeOnly = true)]
        public void Show(bool instant = false)
        {
            Show(instant, true);
        }

        public void Show(bool instant, bool notify)
        {
            if (_isClearingSelectedOnShow)
                EventSystem.current.SetSelectedGameObject(null);

            _workingAnimators = 0;
            Visibility = EVisibility.Showing;
            if (notify)
                OnShow?.Invoke();

            gameObject.SetActive(true);
            if (_isDisablingCanvasOnHide)
            {
                if (Canvas == null)
                    Canvas = GetComponent<Canvas>();
                Canvas.enabled = true;
            }
            if (Modules.TryGetModule(out ContainerModuleGraphicRaycaster grModule) &&
                grModule.IsDisablingGraphicRaycasterOnHide)
                grModule.Component.enabled = true;

            if (instant)
            {
                Visibility = EVisibility.Shown;
                if (notify)
                    OnShown?.Invoke();
            }
            else
            {
                if (Modules.HasInterface<IModuleAnimator>())
                {
                    foreach (var animator in Modules.GetModulesWithInterface<IModuleAnimator>())
                    {
                        _workingAnimators++;
                        if (animator.OnPlayFinished == null)
                        {
                            animator.OnPlayFinished = new();
                        }
                        animator.OnPlayFinished.AddListener(HandleAnimatorShowFinished);
                        animator.Play(notify);
                    }
                }
                else
                {
                    Visibility = EVisibility.Shown;
                    if (notify)
                        OnShown?.Invoke();
                }
            }
        }

        [Button(PlayModeOnly = true)]
        public void Hide(bool instant = false)
        {
            Hide(instant, true);
        }

        public void Hide(bool instant, bool notify)
        {
            if (_isClearingSelectedOnHide && EventSystem.current)
                EventSystem.current.SetSelectedGameObject(null);

            _workingAnimators = 0;
            Visibility = EVisibility.Hiding;
            if (notify)
                OnHide?.Invoke();

            if (instant)
            {
                InstantHide(notify);
                if (Modules.HasInterface<IModuleAnimator>())
                {
                    foreach (var animator in Modules.GetModulesWithInterface<IModuleAnimator>())
                    {
                        animator.ReverseInstant(notify);
                    }
                }
            }
            else
            {
                if (Modules.HasInterface<IModuleAnimator>())
                {
                    foreach (var animator in Modules.GetModulesWithInterface<IModuleAnimator>())
                    {
                        _workingAnimators++;
                        if (animator.OnPlayReverseFinished == null)
                        {
                            animator.OnPlayReverseFinished = new();
                        }
                        animator.OnPlayReverseFinished.AddListener(HandleAnimatorHideFinished);
                        animator.PlayReverse(notify);
                    }
                }
                else
                {
                    InstantHide(notify);
                }
            }
        }

        private void InstantHide(bool notify = true)
        {
            if (_isDisablingCanvasOnHide)
            {
                if (Canvas == null)
                    Canvas = GetComponent<Canvas>();
                Canvas.enabled = false;
            }
            if (_isDisablingGameObjectOnHide)
                gameObject.SetActive(false);
            if (Modules.TryGetModule(out ContainerModuleGraphicRaycaster grModule) &&
                grModule.IsDisablingGraphicRaycasterOnHide)
                grModule.Component.enabled = false;

            Visibility = EVisibility.Hidden;
            if (notify)
                OnHidden?.Invoke();
        }

        public void HandleAnimatorShowFinished(AnimatorModule module)
        {
            module.OnPlayFinished.RemoveListener(HandleAnimatorShowFinished);
            _workingAnimators--;
            if (_workingAnimators < 1)
            {
                Visibility = EVisibility.Shown;
                if (module.Notify)
                    OnShown?.Invoke();
            }
        }

        public void HandleAnimatorHideFinished(AnimatorModule module)
        {
            module.OnPlayReverseFinished.RemoveListener(HandleAnimatorHideFinished);
            _workingAnimators--;
            if (_workingAnimators < 1)
            {
                InstantHide(module.Notify);
            }
        }

        protected void AddToCleanup(UnityEvent eventToRemoveFrom, UnityAction actionToRemove)
        {
            _eventCleanup.AddListener(() => eventToRemoveFrom.RemoveListener(actionToRemove));
        }

        public void AddListenerUntilHidden(UnityEvent eventToAddTo, UnityAction actionToAdd)
        {
            eventToAddTo.AddListener(actionToAdd);
            AddToCleanup(eventToAddTo, actionToAdd);
        }
    }
}
