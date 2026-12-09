using Assets._Project.Develop.Runtime.Gameplay.Features.InputFeature;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagment;
using Assets._Project.Develop.Runtime.Utilities.SceneManagment;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class GameplayDebugController
    {
        private const int DebugGoldAmount = 10;
        private const string GoldBalanceFormat = "Золота осталось: {0}";

        private readonly IGameplayDebugInput _debugInput;
        private readonly WalletService _walletService;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        public GameplayDebugController(
            IGameplayDebugInput debugInput,
            WalletService walletService,
            SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer)
        {
            _debugInput = debugInput;
            _walletService = walletService;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
        }

        public bool TryHandleMainMenuInput()
        {
            if (_debugInput.IsMainMenuPressed == false)
                return false;

            _coroutinesPerformer.StartPerform(
                _sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));

            return true;
        }

        public void UpdateWallet()
        {
            if (_debugInput.IsAddGoldPressed)
            {
                _walletService.Add(CurrencyTypes.Gold, DebugGoldAmount);
                LogGoldBalance();
            }

            if (_debugInput.IsSpendGoldPressed && _walletService.Enough(CurrencyTypes.Gold, DebugGoldAmount))
            {
                _walletService.Spend(CurrencyTypes.Gold, DebugGoldAmount);
                LogGoldBalance();
            }
        }

        private void LogGoldBalance()
        {
            int goldBalance = _walletService.GetCurrency(CurrencyTypes.Gold).Value;
            string message = string.Format(GoldBalanceFormat, goldBalance);

            Debug.Log(message);
        }
    }
}