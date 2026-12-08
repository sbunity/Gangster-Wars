using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.DistrictConditions;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Installers
{
    public sealed class DistrictsInstaller : Installer<DistrictDatabase, DistrictsInstaller>
    {
        private readonly DistrictDatabase _districts;

        public DistrictsInstaller(DistrictDatabase districts)
        {
            _districts = districts;
        }

        public override void InstallBindings()
        {
            if (_districts == null)
                throw new MissingReferenceException($"{nameof(DistrictsInstaller)} needs a {nameof(DistrictDatabase)}.");

            Container.Bind<DistrictDatabase>().FromInstance(_districts).AsSingle();
            Container.Bind<IDistrictConditionEvaluator>().To<AllLevelsCompletedEvaluator>().AsSingle();
            Container.Bind<IDistrictProgressService>().To<DistrictProgressService>().AsSingle();
        }
    }
}
