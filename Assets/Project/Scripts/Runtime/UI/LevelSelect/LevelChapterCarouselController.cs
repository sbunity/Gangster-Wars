using System;
using System.Collections;
using System.Collections.Generic;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.UI.Intro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace SBabchuk.Runtime.UI.LevelSelect
{
    public sealed class LevelChapterCarouselController : MonoBehaviour, IChapterPager, IBeginDragHandler, IEndDragHandler
    {
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private List<LevelChapterPanelView> _chapterPanels = new();
        [SerializeField] private UIIntroAnimation _introAnimation;
        [SerializeField] private float _snapDuration = 0.28f;
        [SerializeField] private float _swipeThreshold = 80f;

        private readonly CarouselSlotLayout _layout = new CarouselSlotLayout();

        private DistrictConfig _district;
        private ILevelProgressionService _progression;
        private Coroutine _snapCoroutine;
        private int _currentChapterIndex;
        private float _dragStartPosition;
        private bool _isInitialized;

        public event Action ChapterChanged;

        public int ChapterCount => _chapterPanels.Count;
        public int CurrentChapterIndex => _currentChapterIndex;
        public UIIntroAnimation IntroAnimation => _introAnimation;

        [Inject]
        public void Construct(DistrictConfig district, ILevelProgressionService progression)
        {
            _district = district;
            _progression = progression;
        }

        private IEnumerator Start()
        {
            BindChapters();

            yield return null;

            RebuildContentLayout();
            SetChapter(_progression.GetFrontierChapterIndex(_district.Chapters), true);
            _isInitialized = true;
        }

        private void OnRectTransformDimensionsChange()
        {
            if (!_isInitialized)
                return;

            RebuildContentLayout();
            SetChapter(_currentChapterIndex, true);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _dragStartPosition = eventData.position.x;

            if (_snapCoroutine == null)
                return;

            StopCoroutine(_snapCoroutine);
            _snapCoroutine = null;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _scrollRect.StopMovement();

            var delta = eventData.position.x - _dragStartPosition;
            if (Mathf.Abs(delta) < _swipeThreshold)
            {
                SetChapter(_currentChapterIndex, false);
                return;
            }

            SetChapter(delta < 0f ? _currentChapterIndex + 1 : _currentChapterIndex - 1, false);
        }

        public void ShowPrevious()
            => SetChapter(_currentChapterIndex - 1, false);

        public void ShowNext()
            => SetChapter(_currentChapterIndex + 1, false);

        private void BindChapters()
        {
            var chapters = _district.Chapters;
            var count = Mathf.Min(_chapterPanels.Count, chapters.Count);

            for (var i = 0; i < count; i++)
                _chapterPanels[i].Bind(chapters[i]);
        }

        private void RebuildContentLayout()
        {
            if (_scrollRect?.content == null || _chapterPanels.Count == 0)
                return;

            var viewportSize = _scrollRect.viewport.rect.size;
            if (viewportSize.x <= 0f || viewportSize.y <= 0f)
                return;

            _layout.Clear();
            foreach (var panel in _chapterPanels)
                panel.SetCenter(_layout.AddSlot(panel.ApplyLayout(viewportSize)));

            _scrollRect.content.sizeDelta = new Vector2(_layout.ContentWidth, viewportSize.y);
        }

        private void SetChapter(int index, bool immediate)
        {
            if (_chapterPanels.Count == 0)
                return;

            _scrollRect.StopMovement();
            _currentChapterIndex = Mathf.Clamp(index, 0, _chapterPanels.Count - 1);
            ChapterChanged?.Invoke();

            if (_snapCoroutine != null)
            {
                StopCoroutine(_snapCoroutine);
                _snapCoroutine = null;
            }

            var target = GetNormalizedPosition(_currentChapterIndex);
            if (immediate || _snapDuration <= 0f)
            {
                SetNormalizedPosition(target);
                return;
            }

            _snapCoroutine = StartCoroutine(SnapTo(target));
        }

        private IEnumerator SnapTo(float target)
        {
            var start = _scrollRect.horizontalNormalizedPosition;
            var elapsed = 0f;

            while (elapsed < _snapDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / _snapDuration);
                SetNormalizedPosition(Mathf.SmoothStep(start, target, t));
                yield return null;
            }

            SetNormalizedPosition(target);
            _snapCoroutine = null;
        }

        private float GetNormalizedPosition(int index)
            => _layout.GetNormalizedPosition(index, _scrollRect.viewport.rect.width);

        private void SetNormalizedPosition(float value)
        {
            if (_scrollRect == null)
                return;

            _scrollRect.horizontalNormalizedPosition = value;
        }
    }
}
