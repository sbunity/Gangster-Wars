using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UnityEngine.Serialization;

namespace SBabchuk.Runtime.UI
{
    public class BttnSelectLvlController : MonoBehaviour
    {
        [SerializeField]
        private int _levelId = -1;

        [SerializeField, FormerlySerializedAs("tittle")]
        private Text _title;

        [SerializeField, FormerlySerializedAs("lockImg")]
        private GameObject _lockImg;

        [SerializeField, FormerlySerializedAs("stars")]
        private Image _stars;

        [SerializeField, FormerlySerializedAs("starsSprite")]
        private List<Sprite> _starsSprite;

        [SerializeField]
        private UIPulseAnimation _nextLevelPulse;

        private IAssetProvider _assetProvider;
        private IPlayerProgressService _progressService;
        private ILevelProgressionService _progression;
        private ISceneTransitionService _sceneTransitionService;
        private ISceneIntro _sceneIntro;
        private SignalBus _signalBus;
        private bool _isUnlocked;

        public int LevelId => _levelId;

        [Inject]
        public void Construct(
            IAssetProvider assetProvider,
            IPlayerProgressService progressService,
            ILevelProgressionService progression,
            ISceneTransitionService sceneTransitionService,
            ISceneIntro sceneIntro,
            SignalBus signalBus)
        {
            _assetProvider = assetProvider;
            _progressService = progressService;
            _progression = progression;
            _sceneTransitionService = sceneTransitionService;
            _sceneIntro = sceneIntro;
            _signalBus = signalBus;
        }

        public void Init(int levelId)
        {
            _levelId = levelId;
            var level = _assetProvider.LevelDatabase.GetLevel(levelId);
            if (level == null)
                return;

            _title.text = level.Name;
            _isUnlocked = _progression.IsUnlocked(levelId);
            _lockImg.SetActive(!_isUnlocked);
            _stars.enabled = _isUnlocked;
            _stars.sprite = GetSpriteStar(_progressService.GetLevelShortInfo(levelId)?.Stars ?? 0);

            if (_isUnlocked && !_progression.IsCompleted(levelId))
                PulseAfterIntroAsync().Forget();
        }

        public Sprite GetSpriteStar(int value)
        {
            return _starsSprite[value];
        }

        private async UniTaskVoid PulseAfterIntroAsync()
        {
            if (_nextLevelPulse == null)
                return;

            try
            {
                await _sceneIntro.WaitForCompletionAsync(destroyCancellationToken);
                _nextLevelPulse.Play();
            }
            catch (OperationCanceledException)
            {
            }
        }

        public void StartLevel()
        {
            if (!_isUnlocked)
            {
                _signalBus.Fire(new LockedLevelSelectedSignal(LevelId));
                return;
            }

            _progressService.SetCurrentLevel(LevelId);
            _signalBus.Fire(new LevelRequestedSignal(LevelEntryPoint.LevelSelect));
            _sceneTransitionService.TransitionToAsync(Scene.GameScene).Forget();
        }
    }
}
