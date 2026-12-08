using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace SBabchuk.Runtime.UI.LevelSelect
{
    public sealed class ChapterPagerArrowsView : MonoBehaviour
    {
        [SerializeField] private Button _previousButton;
        [SerializeField] private Button _nextButton;

        private IChapterPager _pager;

        [Inject]
        public void Construct(IChapterPager pager)
        {
            _pager = pager;
        }

        private void OnEnable()
        {
            _previousButton.onClick.AddListener(_pager.ShowPrevious);
            _nextButton.onClick.AddListener(_pager.ShowNext);
            _pager.ChapterChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _previousButton.onClick.RemoveListener(_pager.ShowPrevious);
            _nextButton.onClick.RemoveListener(_pager.ShowNext);
            _pager.ChapterChanged -= Refresh;
        }

        private void Refresh()
        {
            _previousButton.gameObject.SetActive(_pager.CurrentChapterIndex > 0);
            _nextButton.gameObject.SetActive(_pager.CurrentChapterIndex < _pager.ChapterCount - 1);
        }
    }
}
