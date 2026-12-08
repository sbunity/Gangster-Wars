using System;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IChapterPager
    {
        event Action ChapterChanged;

        int ChapterCount { get; }
        int CurrentChapterIndex { get; }

        void ShowPrevious();
        void ShowNext();
    }
}
