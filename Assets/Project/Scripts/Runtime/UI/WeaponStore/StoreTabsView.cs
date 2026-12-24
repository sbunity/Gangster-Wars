using System;
using System.Collections.Generic;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI.WeaponStore
{
    public sealed class StoreTabsView : MonoBehaviour, IStoreTabs
    {
        [SerializeField] private List<StoreTabEntry> _tabs = new();

        private readonly List<(TabController Controller, Action Listener)> _listeners = new();
        private SignalBus _signalBus;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public StoreTab Current
        {
            get
            {
                var active = _tabs.Find(entry => entry.Controller != null && entry.Controller.IsActive);
                return active?.Tab ?? StoreTab.None;
            }
        }

        private void Awake()
        {
            foreach (var entry in _tabs)
            {
                if (entry.Controller == null)
                    continue;

                var tab = entry.Tab;
                Action listener = () => _signalBus.Fire(new StoreTabSelectedSignal(tab));
                entry.Controller.Selected += listener;
                _listeners.Add((entry.Controller, listener));
            }
        }

        private void OnDestroy()
        {
            foreach (var (controller, listener) in _listeners)
            {
                if (controller != null)
                    controller.Selected -= listener;
            }

            _listeners.Clear();
        }

        public void Select(StoreTab tab)
        {
            var entry = _tabs.Find(candidate => candidate.Tab == tab);
            if (entry?.Controller != null)
                entry.Controller.Focus();
        }

        [Serializable]
        private sealed class StoreTabEntry
        {
            [SerializeField] private StoreTab _tab = StoreTab.None;
            [SerializeField] private TabController _controller;

            public StoreTab Tab => _tab;
            public TabController Controller => _controller;
        }
    }
}
