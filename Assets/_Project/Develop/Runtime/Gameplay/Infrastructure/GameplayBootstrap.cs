using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.AI;
using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using System;
using System.Collections;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayBootstrap : SceneBootstrap
    {
        private const int DebugGoldAmount = 10;

        [SerializeField] private TestGameplay _testGameplay;

        private DIContainer _container;
        private GameplayInputArgs _inputArgs;

        private WalletService _walletService;
        private IGameplayDebugInput _debugInput;

        private EntitiesLifeContext _entitiesLifeContext;
        private AIBrainsContext _brainsContext;

        private bool _isRunning;

        public override void ProcessRegistrations(DIContainer container, IInputSceneArgs sceneArgs = null)
        {
            _container = container;

            if (sceneArgs is not GameplayInputArgs gameplayInputArgs)
                throw new ArgumentException($"{nameof(sceneArgs)} is not match with {typeof(GameplayInputArgs)} type");

            _inputArgs = gameplayInputArgs;

            GameplayContextRegistrations.Process(_container, _inputArgs);
        }

        public override IEnumerator Initialize()
        {
            Debug.Log($"Вы попали на уровень {_inputArgs.LevelNumber}");

            Debug.Log("Инициализация геймплейной сцены");

            _walletService = _container.Resolve<WalletService>();
            _debugInput = _container.Resolve<IGameplayDebugInput>();

            _entitiesLifeContext = _container.Resolve<EntitiesLifeContext>();
            _brainsContext = _container.Resolve<AIBrainsContext>();

            _testGameplay.Initialize(_container);

            yield break;
        }

        public override void Run()
        {
            Debug.Log("Старт геймплейной сцены");

            _testGameplay.Run();
            _isRunning = true;
        }

        public override void Stop()
        {
            _isRunning = false;
            _testGameplay.Stop();
        }

        private void Update()
        {
            if (_isRunning == false)
                return;

            if (_debugInput.IsMainMenuPressed)
            {
                SceneSwitcherService sceneSwitcherService = _container.Resolve<SceneSwitcherService>();
                ICoroutinesPerformer coroutinesPerformer = _container.Resolve<ICoroutinesPerformer>();
                coroutinesPerformer.StartPerform(sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));
                return;
            }

            _brainsContext.Update(Time.deltaTime);
            _entitiesLifeContext.Update(Time.deltaTime);

            if (_debugInput.IsAddGoldPressed)
            {
                _walletService.Add(CurrencyTypes.Gold, DebugGoldAmount);
                Debug.Log("Золота осталось: " + _walletService.GetCurrency(CurrencyTypes.Gold).Value);
            }

            if (_debugInput.IsSpendGoldPressed && _walletService.Enough(CurrencyTypes.Gold, DebugGoldAmount))
            {
                _walletService.Spend(CurrencyTypes.Gold, DebugGoldAmount);
                Debug.Log("Золота осталось: " + _walletService.GetCurrency(CurrencyTypes.Gold).Value);
            }
        }
    }
}
