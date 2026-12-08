using Assets._Project.Develop.Runtime.Infrastructure;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Utilities.LoadingScreen;
using System;
using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets._Project.Develop.Runtime.Utilities.SceneManagment
{
    public class SceneSwitcherService
    {
        private readonly SceneLoaderService _sceneLoaderService;
        private readonly ILoadingScreen _loadingScreen;
        private readonly DIContainer _projectContainer;

        private DIContainer _currentSceneContainer;
        private SceneBootstrap _currentSceneBootstrap;

        private bool _isSwitching;

        public SceneSwitcherService(
            SceneLoaderService sceneLoaderService,
            ILoadingScreen loadingScreen,
            DIContainer projectContainer)
        {
            _sceneLoaderService = sceneLoaderService;
            _loadingScreen = loadingScreen;
            _projectContainer = projectContainer;
        }

        public IEnumerator ProcessSwitchTo(string sceneName, IInputSceneArgs sceneArgs = null)
        {
            if (_isSwitching)
                yield break;

            _isSwitching = true;

            try
            {
                _currentSceneBootstrap?.Stop();
                _currentSceneBootstrap = null;

                _loadingScreen.Show();

                _currentSceneContainer?.Dispose();
                _currentSceneContainer = null;

                yield return _sceneLoaderService.LoadAsync(Scenes.Empty);
                yield return _sceneLoaderService.LoadAsync(sceneName);

                _currentSceneBootstrap = Object.FindObjectOfType<SceneBootstrap>();

                if (_currentSceneBootstrap == null)
                    throw new InvalidOperationException($"Scene bootstrap not found in {sceneName}.");

                _currentSceneContainer = new DIContainer(_projectContainer);

                _currentSceneBootstrap.ProcessRegistrations(_currentSceneContainer, sceneArgs);
                _currentSceneContainer.Initialize();

                yield return _currentSceneBootstrap.Initialize();

                _loadingScreen.Hide();

                _currentSceneBootstrap.Run();
            }
            finally
            {
                _isSwitching = false;
            }
        }
    }
}
