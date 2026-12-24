using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.UI.Popups;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    public sealed class LeaveBattlePopupController : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _leaveButton;
        [SerializeField] private Button _keepFightingButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private SettingsPopupController _settingsPopup;

        private ILevelFlowService _levelFlowService;
        private ISceneTransitionService _sceneTransitionService;

        [Inject]
        public void Construct(ILevelFlowService levelFlowService, ISceneTransitionService sceneTransitionService)
        {
            _levelFlowService = levelFlowService;
            _sceneTransitionService = sceneTransitionService;
        }

        private void Awake()
        {
            _openButton.onClick.AddListener(Open);
            _leaveButton.onClick.AddListener(Leave);
            _keepFightingButton.onClick.AddListener(KeepFighting);
            _closeButton.onClick.AddListener(KeepFighting);
        }

        private void OnDestroy()
        {
            _openButton.onClick.RemoveListener(Open);
            _leaveButton.onClick.RemoveListener(Leave);
            _keepFightingButton.onClick.RemoveListener(KeepFighting);
            _closeButton.onClick.RemoveListener(KeepFighting);
        }

        private void Open()
        {
            if (_levelFlowService.IsFinished)
                return;

            _panel.ShowPopup();
        }

        private void Leave()
        {
            if (_levelFlowService.IsFinished)
                return;

            _levelFlowService.Surrender();
            _sceneTransitionService.TransitionToAsync(Scene.MainScene).Forget();
        }

        private void KeepFighting()
        {
            if (_levelFlowService.IsFinished)
                return;

            _panel.HidePopup();
            _settingsPopup.Close();
        }
    }
}
