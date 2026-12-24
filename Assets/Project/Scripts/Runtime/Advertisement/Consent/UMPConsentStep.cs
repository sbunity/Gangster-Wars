using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Bootstrap;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

#if MODULE_ADMOB
using GoogleMobileAds.Ump.Api;
using SBabchuk.Runtime.Architecture;
using UnityEngine;
#endif

namespace SBabchuk.Runtime.Advertisement
{
    public sealed class UMPConsentStep : IBootstrapStep
    {
        private const int ConsentFormSortingOrder = 9999;

        private readonly UMPSettings _settings;
        private readonly IConsentData _consentData;
        private readonly IServiceLogger _logger;
        private readonly SignalBus _signalBus;

        public UMPConsentStep(UMPSettings settings, IConsentData consentData, IServiceLogger logger, SignalBus signalBus)
        {
            _settings = settings;
            _consentData = consentData;
            _logger = logger;
            _signalBus = signalBus;
        }

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            if (!_settings.IsUMPEnabled)
            {
                _logger.Log("[Loading]: UMP is disabled, skipping task.");
                return UniTask.CompletedTask;
            }

#if MODULE_ADMOB
            return RequestConsentAsync(cancellationToken);
#else
            _logger.Log("[Loading]: UMP SDK is missing, skipping task.");
            return UniTask.CompletedTask;
#endif
        }

#if MODULE_ADMOB
        private async UniTask RequestConsentAsync(CancellationToken cancellationToken)
        {
            if (ConsentInformation.CanRequestAds())
            {
                _logger.Log("[Loading]: UMP is already completed, ad can be loaded.");

                _consentData.IsConsentGiven = true;

                return;
            }

            var completion = new UniTaskCompletionSource();
            var isFormAnswered = false;
            var formTime = 0f;
            var requestParameters = GetRequestParameters();

            ConsentInformation.Update(requestParameters, (FormError updateError) =>
            {
                if (updateError != null)
                {
                    Debug.LogError("[Loading]: Failed to gather consent: " + updateError.Message);

                    completion.TrySetResult();

                    return;
                }

                var isFormRequired = ConsentInformation.ConsentStatus == ConsentStatus.Required;
                formTime = Time.realtimeSinceStartup;

                ConsentForm.LoadAndShowConsentFormIfRequired((FormError showError) =>
                {
                    if (showError != null)
                    {
                        Debug.LogError("[Loading]: Failed to show consent: " + showError.Message);

                        completion.TrySetResult();

                        return;
                    }

                    if (ConsentInformation.CanRequestAds())
                    {
                        _logger.Log("[Loading]: UMP successfully completed.");

                        _consentData.IsConsentGiven = true;
                    }

                    isFormAnswered = isFormRequired;
                    completion.TrySetResult();
                });

#if UNITY_EDITOR
                var canvasObject = GameObject.Find("ConsentForm(Clone)");
                if (canvasObject != null)
                {
                    var canvas = canvasObject.GetComponent<Canvas>();
                    if (canvas != null)
                        canvas.sortingOrder = ConsentFormSortingOrder;
                }
#endif
            });

            await completion.Task.AttachExternalCancellation(cancellationToken);
            await UniTask.SwitchToMainThread();

            if (isFormAnswered)
                _signalBus.Fire(new ConsentAnsweredSignal(ConsentType.UMP, _consentData.IsConsentGiven ? ConsentAnswer.Granted : ConsentAnswer.Denied, Time.realtimeSinceStartup - formTime));
        }

        private ConsentRequestParameters GetRequestParameters()
        {
            var requestParameters = new ConsentRequestParameters();

            if (_settings.UMPDebugMode)
            {
                requestParameters.ConsentDebugSettings = new ConsentDebugSettings()
                {
                    DebugGeography = (GoogleMobileAds.Ump.Api.DebugGeography)_settings.UMPDebugGeography,
                    TestDeviceHashedIds = _settings.TestDevices
                };
            }

            return requestParameters;
        }
#endif
    }
}
