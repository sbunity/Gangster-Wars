using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Audio;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Bootstrap
{
    public sealed class StartupMusicStep : IBootstrapStep
    {
        private readonly IMusicService _musicService;
        private readonly MusicTrack _track;

        public StartupMusicStep(IMusicService musicService, MusicTrack track)
        {
            _musicService = musicService;
            _track = track;
        }

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            _musicService.Play(_track);
            return UniTask.CompletedTask;
        }
    }
}
