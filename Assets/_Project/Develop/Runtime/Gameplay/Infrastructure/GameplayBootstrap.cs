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
        private const string InvalidSceneArgsFormat = "{0} is not match with {1} type";
        private const string LevelNumberFormat = "Вы попали на уровень {0}";
        private const string InitializationMessage = "Инициализация геймплейной сцены";
        private const string StartMessage = "Старт геймплейной сцены";

        [SerializeField] private TestGameplay _testGameplay;

        private DIContainer _container;
        private GameplayInputArgs _inputArgs;

        private GameplayDebugController _debugController;
        private EntitiesLifeContext _entitiesLifeContext;
        private AIBrainsContext _brainsContext;

        private bool _isRunning;

        public override void ProcessRegistrations(DIContainer container, IInputSceneArgs sceneArgs = null)
        {
            _container = container;

            if (sceneArgs is not GameplayInputArgs gameplayInputArgs)
            {
                string message = string.Format(
                    InvalidSceneArgsFormat,
                    nameof(sceneArgs),
                    typeof(GameplayInputArgs));

                throw new ArgumentException(message);
            }

            _inputArgs = gameplayInputArgs;

            GameplayContextRegistrations.Process(_container, _inputArgs);
        }

        public override IEnumerator Initialize()
        {
            string levelMessage = string.Format(LevelNumberFormat, _inputArgs.LevelNumber);

            Debug.Log(levelMessage);
            Debug.Log(InitializationMessage);

            _debugController = new GameplayDebugController(
                _container.Resolve<IGameplayDebugInput>(),
                _container.Resolve<WalletService>(),
                _container.Resolve<SceneSwitcherService>(),
                _container.Resolve<ICoroutinesPerformer>());

            _entitiesLifeContext = _container.Resolve<EntitiesLifeContext>();
            _brainsContext = _container.Resolve<AIBrainsContext>();

            _testGameplay.Initialize(_container);

            yield break;
        }

        public override void Run()
        {
            Debug.Log(StartMessage);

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

            if (_debugController.TryHandleMainMenuInput())
                return;

            _brainsContext.Update(Time.deltaTime);
            _entitiesLifeContext.Update(Time.deltaTime);

            _debugController.UpdateWallet();
        }
    }
}