using Cysharp.Threading.Tasks;
using DG.Tweening;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;

namespace SBabchuk.Runtime.UI.Loading
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class LoadingScreenView : MonoBehaviour, ILoadingScreen
    {
        [SerializeField]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private LoadingProgressBarView _progressBar;

        [SerializeField, Min(0f)]
        private float _fadeDuration = 0.35f;

        private Tween _fadeTween;

        public bool IsVisible { get; private set; }
        public ILoadingProgress Progress => _progressBar;

        private void Reset() => _canvasGroup = GetComponent<CanvasGroup>();

        private void Awake()
        {
            if (_canvasGroup == null)
                _canvasGroup = GetComponent<CanvasGroup>();

            _canvasGroup.alpha = 0f;
            SetBlocking(false);
            gameObject.SetActive(false);
        }

        public void ShowInstantly()
        {
            _fadeTween?.Kill();
            Open();
            _canvasGroup.alpha = 1f;
        }

        public UniTask ShowAsync()
        {
            Open();
            return FadeAsync(1f);
        }

        public async UniTask HideAsync()
        {
            IsVisible = false;
            await FadeAsync(0f);

            if (IsVisible)
                return;

            SetBlocking(false);
            gameObject.SetActive(false);
        }

        private void Open()
        {
            IsVisible = true;
            gameObject.SetActive(true);
            SetBlocking(true);
        }

        private UniTask FadeAsync(float targetAlpha)
        {
            _fadeTween?.Kill();

            if (Mathf.Approximately(_canvasGroup.alpha, targetAlpha))
                return UniTask.CompletedTask;

            var completion = new UniTaskCompletionSource();
            _fadeTween = _canvasGroup
                .DOFade(targetAlpha, _fadeDuration)
                .SetUpdate(true)
                .OnKill(() => completion.TrySetResult());

            return completion.Task;
        }

        private void SetBlocking(bool value)
        {
            _canvasGroup.blocksRaycasts = value;
            _canvasGroup.interactable = value;
        }

        private void OnDestroy() => _fadeTween?.Kill();
    }
}
