using System;
using System.Collections;
using System.Collections.Generic;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;
using UnityEngine.Serialization;
using SBabchuk.Runtime.Databases.MainPlayers;
using SBabchuk.Runtime.Progress;

namespace SBabchuk.Runtime.UI.WeaponStore
{
    public class BuyPlayerController : MonoBehaviour
    {
        [SerializeField, FormerlySerializedAs("personage")]
        private PersonagesName _personage;

        [SerializeField, FormerlySerializedAs("unlockElement")]
        private GameObject _unlockElement;

        [SerializeField, FormerlySerializedAs("lockElement")]
        private GameObject _lockElement;

        [SerializeField, FormerlySerializedAs("panel")]
        private UIPanelController _panel;

        private PersonageShortInfo _personageShortInfo;
        private Personage _personageInfo;

        private Collider2D _coll;
        private IPlayerProgressService _progressService;
        private SignalBus _signalBus;
        private SignalSubscriptions _signals;
        private WorldTapDetector _tap;

        [Inject]
        public void Construct(IPlayerProgressService progressService, SignalBus signalBus)
        {
            _progressService = progressService;
            _signalBus = signalBus;
            _signals = new SignalSubscriptions(signalBus)
                .Add<ProgressUpgradedSignal>(OnProgressUpgraded)
                .Add<UIPanelReplaceSignal>(Replace);
        }

        private void Awake()
        {
            _tap = new WorldTapDetector(gameObject, OnTapped);
        }

        void OnEnable()
        {
            _tap.Enable();
            _signals?.Enable();
        }

        void OnDisable()
        {
            _tap.Disable();
            _signals?.Disable();
        }

        private void OnProgressUpgraded(ProgressUpgradedSignal signal)
        {
            CheckInteractive();
        }

        private void Start()
        {
            _coll = GetComponent<Collider2D>();
            CheckInteractive();
        }

        private void CheckInteractive()
        {
            _personageShortInfo = _progressService.GetPersonageShortInfo((int)_personage);
            ChangeLock(_personageShortInfo != null && _personageShortInfo.IsBuy == mySwitch.On);
        }

        private void ChangeLock(bool _value = false)
        {
            _unlockElement.SetActive(_value);
            _lockElement.SetActive(!_value);
        }

        private void OnTapped()
        {
            if (_coll)
                _coll.enabled = false;
            _panel.Show(_panel);
            _signalBus.Fire(new GangsterPanelOpenedSignal(_personage));
        }

        private void Replace(UIPanelReplaceSignal signal)
        {
            if (signal.Panel != _panel)
                SetColliderEnabled(true);
        }

        public void Hide()
        {
            _panel.Hide(_panel);
            SetColliderEnabled(true);
        }

        public void Buy()
        {
            _progressService.BuyPersonage((int)_personage);
        }

        private void SetColliderEnabled(bool value)
        {
            if (_coll)
                _coll.enabled = value;
        }
    }
}
